using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using MosquitoNetCalculator.Models;

namespace MosquitoNetCalculator.Services
{
    /// <summary>
    /// Builds an A4 FlowDocument for in-app preview and physical printing.
    /// </summary>
    public class FlowDocumentBuilder
    {
        private const double MmToDip = 96.0 / 25.4;
        private const double TableContentWidthDip = 670.0;
        private const double CellOverheadDip = 14.0;
        // Правый отступ блока «ИТОГО»: выравнивает сумму с колонкой «Сумма»
        // (12-я — «Чертёж», поэтому отступаем на 0.09 ширины таблицы).
        private const double DrawingColumnWidthDip = 0.09 * TableContentWidthDip;

        /// <summary>
        /// Builds an A4 FlowDocument for in-app preview and physical printing.
        /// Returns <c>null</c> if there are no valid (non-empty, Total &gt; 0) items.
        /// </summary>
        public FlowDocument? Build(
            List<OrderItem> items,
            ClientInfo clientInfo,
            double totalAmount,
            string amountInWords,
            PrintSettings? settings = null)
        {
            var valid = (items ?? new List<OrderItem>())
                .Where(i => !string.IsNullOrEmpty(i.Name) && i.Total > 0)
                .ToList();
            if (valid.Count == 0) return null;

            clientInfo ??= new ClientInfo();

            double installationTotal = valid.Sum(i => i.InstallationLaborTotal);
            bool showInstallation = settings != null
                ? settings.ShowInstallationInTotal
                : AppSettingsService.LoadShowInstallationInTotal();

            var doc = new FlowDocument
            {
                PageWidth = 210 * MmToDip,
                PageHeight = 297 * MmToDip,
                PagePadding = new Thickness(
                    16 * MmToDip,
                    30 * MmToDip,
                    16 * MmToDip,
                    14 * MmToDip),
                FontFamily = new FontFamily("Segoe UI"),
                FontSize = 9 * 96.0 / 72.0,
                ColumnWidth = TableContentWidthDip,
                IsColumnWidthFlexible = false,
                IsOptimalParagraphEnabled = false,
                IsHyphenationEnabled = false,
                Foreground = new SolidColorBrush(Color.FromRgb(0x11, 0x11, 0x11)),
                Background = Brushes.White,
                TextAlignment = TextAlignment.Left
            };

            doc.Blocks.Add(BuildDocumentHeader(clientInfo));
            doc.Blocks.Add(BuildContractLine(clientInfo));
            doc.Blocks.Add(BuildClientBlock(clientInfo));
            doc.Blocks.Add(BuildItemsTable(valid));
            doc.Blocks.Add(BuildTotalSection(totalAmount, amountInWords, clientInfo, showInstallation, installationTotal));
            BuildAdditionalKpSection(doc, clientInfo, totalAmount);
            BuildNotesSection(doc, clientInfo);
            doc.Blocks.Add(BuildTermsAndSignatureFigure());

            return doc;
        }

        private static Paragraph BuildDocumentHeader(ClientInfo _)
        {
            var p = new Paragraph
            {
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6),
                FontSize = 13.5 * 96.0 / 72.0,
                FontWeight = FontWeights.Bold
            };
            p.Inlines.Add(new Run("КОММЕРЧЕСКОЕ ПРЕДЛОЖЕНИЕ"));
            return p;
        }

        private static Paragraph BuildContractLine(ClientInfo clientInfo)
        {
            var p = new Paragraph
            {
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 12),
                FontSize = 11 * 96.0 / 72.0,
                FontWeight = FontWeights.SemiBold
            };
            string num = string.IsNullOrWhiteSpace(clientInfo.ContractNumber) ? "б/н" : clientInfo.ContractNumber.Trim();
            string date = clientInfo.ContractDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
            p.Inlines.Add(new Run($"№ {num} от {date}"));
            return p;
        }

        private static Block BuildClientBlock(ClientInfo clientInfo)
        {
            // Grid-in-BlockUIContainer avoids WPF FlowDocument Table column-
            // measurement bugs. Auto column fits the longest label; Star column
            // takes remaining space — value text starts right after the label.
            var grid = new Grid
            {
                Margin = new Thickness(0, 0, 0, 12),
            };
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = GridLength.Auto,
                MinWidth = 0
            });
            grid.ColumnDefinitions.Add(new ColumnDefinition
            {
                Width = new GridLength(1, GridUnitType.Star)
            });

            var rowDefs = new List<RowDefinition>();

            var borderBrush = new SolidColorBrush(Color.FromRgb(0x99, 0x99, 0x99));
            borderBrush.Freeze();
            var clientFontSize = 10 * 96.0 / 72.0;

            AddClientGridRow(grid, rowDefs, "Телефон:",   clientInfo.ClientPhone,
                clientFontSize, borderBrush);
            AddClientGridRow(grid, rowDefs, "Адрес:",     clientInfo.ClientAddress,
                clientFontSize, borderBrush);

            foreach (var rd in rowDefs)
                grid.RowDefinitions.Add(rd);

            // Fallback: if no rows were added (all fields empty), return
            // an empty Section to avoid layout issues.
            if (grid.RowDefinitions.Count == 0)
                return new Section();

            return new BlockUIContainer(grid);
        }

        private static void AddClientGridRow(
            Grid grid, List<RowDefinition> rowDefs,
            string label, string? value,
            double fontSize, Brush borderBrush)
        {
            if (string.IsNullOrWhiteSpace(value)) return;
            var cleanValue = value.Replace("\r\n", " ").Replace('\n', ' ').Replace('\r', ' ').Trim();
            if (cleanValue.Length == 0) return;

            int rowIdx = rowDefs.Count;
            rowDefs.Add(new RowDefinition { Height = GridLength.Auto });

            var labelTb = new TextBlock
            {
                Text = label,
                FontSize = fontSize,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 4, 6, 4),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(labelTb, rowIdx);
            Grid.SetColumn(labelTb, 0);
            grid.Children.Add(labelTb);

            var valueTb = new TextBlock
            {
                Text = cleanValue,
                FontSize = fontSize,
                FontWeight = FontWeights.SemiBold,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 4),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetRow(valueTb, rowIdx);
            Grid.SetColumn(valueTb, 1);
            grid.Children.Add(valueTb);

            // Simulate bottom border via a 1px-thick Border at the bottom
            var line = new System.Windows.Shapes.Rectangle
            {
                Height = 1,
                Fill = borderBrush,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Bottom
            };
            Grid.SetRow(line, rowIdx);
            Grid.SetColumn(line, 0);
            Grid.SetColumnSpan(line, 2);
            grid.Children.Add(line);
        }

        private static Table BuildItemsTable(List<OrderItem> validItems)
        {
            var t = new Table
            {
                CellSpacing = 0,
                TextAlignment = TextAlignment.Left
            };

            var widths = KpTableLayout.ComputeColumnWidths(validItems, TableContentWidthDip);

            var usableWidths = new double[widths.Length];
            for (int i = 0; i < widths.Length; i++)
                usableWidths[i] = widths[i] - CellOverheadDip;
            foreach (double w in widths)
                t.Columns.Add(new TableColumn { Width = new GridLength(w, GridUnitType.Pixel) });

            var bodyFontSize = 9 * 96.0 / 72.0;
            var headerPt = 8.0;
            var headerFg = new SolidColorBrush(Color.FromRgb(0x37, 0x41, 0x51));
            headerFg.Freeze();
            var headerBottomBrush = new SolidColorBrush(Color.FromRgb(0x9C, 0xA3, 0xAF));
            headerBottomBrush.Freeze();
            var gridBorderBrush = new SolidColorBrush(Color.FromRgb(0xD1, 0xD5, 0xDB));
            gridBorderBrush.Freeze();

            var header = new TableRowGroup();
            var hrow = new TableRow
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xF4, 0xF6)),
                FontSize = headerPt * 96.0 / 72.0,
                FontWeight = FontWeights.SemiBold,
                Foreground = headerFg
            };
            for (int i = 0; i < KpTableLayout.Headers.Length; i++)
            {
                var align = AlignByIndex(i);
                var hAlign = align == TextAlignment.Right
                    ? HorizontalAlignment.Right
                    : (align == TextAlignment.Left ? HorizontalAlignment.Left : HorizontalAlignment.Center);
                var cell = MakeWrappingCell(
                    KpTableLayout.Headers[i],
                    headerPt * 96.0 / 72.0,
                    align,
                    hAlign,
                    usableWidths[i],
                    isBold: true,
                    allowShrink: false);
                cell.BorderBrush = gridBorderBrush;
                cell.BorderThickness = new Thickness(0.75, 0.75, 0.75, 1.5);
                hrow.Cells.Add(cell);
            }
            header.Rows.Add(hrow);
            t.RowGroups.Add(header);

            var body = new TableRowGroup();
            bool alt = false;
            int idx = 1;

            // «С экономией» имеет смысл только когда в заказе БОЛЬШЕ ОДНОГО откоса —
            // иначе оптимизировать нечего, и приписка вводит в заблуждение.
            int totalSlopeWindows = validItems
                .Where(i => i.IsSlope && i.SlopeData != null)
                .Sum(i => i.SlopeData?.WindowCount ?? 0);

            foreach (var item in validItems)
            {
                var row = new TableRow
                {
                    Background = alt ? new SolidColorBrush(Color.FromRgb(0xF9, 0xFA, 0xFB)) : Brushes.Transparent,
                    FontSize = bodyFontSize
                };

                row.Cells.Add(MakeCenteredCell(idx.ToString(), bodyFontSize, usableWidths[0]));
                if (item.IsSlope && item.SlopeData != null)
                {
                    var slopeNamePara = new Paragraph
                    {
                        LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                        LineHeight = bodyFontSize * 1.4,
                        Margin = new Thickness(3, 4, 3, 4)
                    };
                    slopeNamePara.Inlines.Add(new Run(item.PrintDisplayName ?? ""));
                    slopeNamePara.Inlines.Add(new LineBreak());
                    int depthMm = (int)(item.SlopeData.DepthM * 1000);
                    bool showEconomy = totalSlopeWindows > 1 && item.SlopeData.IsProfileEconomyApplied;
                    string economyNote = showEconomy ? " (с экономией)" : "";
                    var dimsRun = new Run($"В: {item.Height} Ш: {item.Width} Г: {depthMm}{economyNote}")
                    {
                        FontSize = bodyFontSize * 0.8,
                        Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88))
                    };
                    slopeNamePara.Inlines.Add(dimsRun);
                    row.Cells.Add(MakeCell(slopeNamePara));
                }
                else
                {
                    row.Cells.Add(MakeCell(BuildNameParagraph(item.PrintDisplayName ?? "", bodyFontSize)));
                }
                row.Cells.Add(MakeCenteredCell(item.Color ?? "", bodyFontSize, usableWidths[2]));
                row.Cells.Add(MakeCenteredCell(FormatIntWithNbsp(item.Width), bodyFontSize, usableWidths[3]));
                row.Cells.Add(MakeCenteredCell(FormatIntWithNbsp(item.Height), bodyFontSize, usableWidths[4]));
                row.Cells.Add(MakeCenteredCell(item.QuantityDisplay, bodyFontSize, usableWidths[5]));
                row.Cells.Add(MakeCenteredCell(item.KpInstallationCellText ?? "", bodyFontSize, usableWidths[6])); // v3.48.3
                if (item.IsAmountOnly || (item.IsQuantityOptional && item.Quantity <= 1))
                    row.Cells.Add(MakeCenteredCell("", bodyFontSize, usableWidths[7]));
                else
                    row.Cells.Add(MakeCenteredCell(item.CalculatedValue.ToString("F3", CultureInfo.InvariantCulture), bodyFontSize, usableWidths[7]));
                row.Cells.Add(MakeCenteredCell(item.Unit ?? "", bodyFontSize, usableWidths[8]));
                row.Cells.Add(MakeRightAlignedCell(MoneyFormatService.Format(item.Price), usableWidths[9]));
                row.Cells.Add(MakeRightAlignedCell(MoneyFormatService.Format(item.TotalWithDeduction), usableWidths[10]));

                var imageCell = new TableCell
                {
                    BorderBrush = gridBorderBrush,
                    BorderThickness = new Thickness(0.75),
                    Padding = new Thickness(5, 6, 5, 6)
                };
                int estLines = item.IsSlope ? 2 : (item.PrintDisplayName?.Length ?? 0) > 28 ? 2 : 1;
                double textRowHeight = estLines * bodyFontSize * 1.35 + 10;
                double drawingImageHeight = 54.0 / 100.0 * 48.0;
                double minGridHeight = Math.Max(drawingImageHeight, textRowHeight);
                var drawingImage = DrawingService.CreateDrawingImageElement(item.Name, item.Width, item.Height, displayWidth: 48);
                var centeredContent = DrawingService.WrapForCentering(drawingImage, minGridHeight);
                imageCell.Blocks.Add(new BlockUIContainer(centeredContent) { Margin = new Thickness(0) });
                row.Cells.Add(imageCell);

                body.Rows.Add(row);
                alt = !alt;
                idx++;
            }

            double grand = validItems.Sum(i => i.TotalWithDeduction);
            var totalTopBrush = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));
            totalTopBrush.Freeze();
            var totalRow = new TableRow
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF3, 0xF4, 0xF6)),
                FontWeight = FontWeights.Bold,
                FontSize = 9 * 96.0 / 72.0
            };
            var totalLabelCell = new TableCell(new Paragraph(new Run("ИТОГО:"))
            {
                TextAlignment = TextAlignment.Right,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(4, 6, 6, 6),
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                LineHeight = 9 * 96.0 / 72.0 * 1.35
            })
            {
                ColumnSpan = 10,
                BorderBrush = totalTopBrush,
                BorderThickness = new Thickness(0.75, 1.5, 0, 0.75)
            };
            var totalSumCell = new TableCell(new Paragraph(new Run(MoneyFormatService.Format(grand) + " ₽"))
            {
                TextAlignment = TextAlignment.Right,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(4, 6, 6, 6),
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                LineHeight = 9 * 96.0 / 72.0 * 1.35
            })
            {
                ColumnSpan = 2,
                BorderBrush = totalTopBrush,
                BorderThickness = new Thickness(0, 1.5, 0.75, 0.75)
            };
            totalRow.Cells.Add(totalLabelCell);
            totalRow.Cells.Add(totalSumCell);
            body.Rows.Add(totalRow);
            t.RowGroups.Add(body);
            return t;
        }

        private static TextAlignment AlignByIndex(int i)
        {
            if (i == 1) return TextAlignment.Left;
            if (i is 9 or 10) return TextAlignment.Right;
            return TextAlignment.Center;
        }

        private static readonly NumberFormatInfo IntWithNbsp = CreateIntWithNbspFormat();

        private static NumberFormatInfo CreateIntWithNbspFormat()
        {
            var nf = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
            nf.NumberGroupSeparator = "\u00A0";
            nf.NumberDecimalDigits = 0;
            return nf;
        }

        private static string FormatIntWithNbsp(double value)
        {
            // «Свой товар» with empty dimensions (0) must print as an empty
            // cell — never "0". Same treatment as the on-screen converter.
            if (value <= 0) return "";
            long v = (long)value;
            return v >= 10_000
                ? v.ToString("N0", IntWithNbsp)
                : v.ToString(CultureInfo.InvariantCulture);
        }

        private static Paragraph BuildNameParagraph(string displayName, double bodyFontSize)
        {
            var para = new Paragraph
            {
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                LineHeight = bodyFontSize * 1.4,
                Margin = new Thickness(3, 4, 3, 4)
            };

            int parenIdx = displayName.IndexOf('(');
            if (parenIdx > 0 && displayName.EndsWith(")", StringComparison.Ordinal))
            {
                string mainPart = displayName.Substring(0, parenIdx).TrimEnd();
                string notePart = displayName.Substring(parenIdx);
                para.Inlines.Add(new Run(mainPart));
                para.Inlines.Add(new LineBreak());
                var mutedBrush = new SolidColorBrush(Color.FromRgb(0x6B, 0x72, 0x80));
                mutedBrush.Freeze();
                para.Inlines.Add(new Run(notePart)
                {
                    FontSize = bodyFontSize * 0.88,
                    Foreground = mutedBrush
                });
            }
            else
            {
                para.Inlines.Add(new Run(displayName));
            }

            return para;
        }

        private static TableCell MakeCell(Block content)
        {
            var cellBorder = new SolidColorBrush(Color.FromRgb(0xD1, 0xD5, 0xDB));
            cellBorder.Freeze();
            return new TableCell(content)
            {
                BorderBrush = cellBorder,
                BorderThickness = new Thickness(0.75),
                Padding = new Thickness(3, 5, 3, 5)
            };
        }

        private static TableCell MakeWrappingCell(
            string text,
            double fontSize,
            TextAlignment textAlignment,
            HorizontalAlignment horizontalAlignment,
            double availableWidthDip,
            bool isBold = false,
            bool allowShrink = true)
        {
            text ??= "";

            double effectiveSize = fontSize;
            if (allowShrink && availableWidthDip > 0 && !string.IsNullOrEmpty(text))
            {
                var typeface = new Typeface(
                    new FontFamily("Segoe UI"),
                    FontStyles.Normal,
                    isBold ? FontWeights.SemiBold : FontWeights.Normal,
                    FontStretches.Normal);

                double Measure(double size) => new FormattedText(
                    text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                    typeface, size, Brushes.Black, 1.0).WidthIncludingTrailingWhitespace;

                // Шаг 0.5 не должен «перешагнуть» пол: без Math.Max цикл
                // останавливался на 0.833 вместо 0.85 (10.0 вместо 10.2 DIP).
                while (Measure(effectiveSize) > availableWidthDip
                       && effectiveSize > fontSize * 0.85)
                {
                    effectiveSize = Math.Max(fontSize * 0.85, effectiveSize - 0.5);
                }
            }

            var tb = new TextBlock
            {
                Text = text,
                TextAlignment = textAlignment,
                FontSize = effectiveSize,
                FontWeight = isBold ? FontWeights.SemiBold : FontWeights.Normal,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.None,
                HorizontalAlignment = horizontalAlignment,
                VerticalAlignment = VerticalAlignment.Center,
                LineHeight = effectiveSize * 1.35,
                LineStackingStrategy = LineStackingStrategy.BlockLineHeight
            };
            var container = new BlockUIContainer(tb)
            {
                Margin = new Thickness(0, 3, 0, 3)
            };
            return MakeCell(container);
        }

        private static TableCell MakeCenteredCell(string text, double fontSize, double availableWidthDip)
            => MakeWrappingCell(text, fontSize, TextAlignment.Center, HorizontalAlignment.Center, availableWidthDip);

        private static TableCell MakeRightAlignedCell(string text, double availableWidthDip)
            => MakeWrappingCell(
                text,
                9 * 96.0 / 72.0,
                TextAlignment.Right,
                HorizontalAlignment.Right,
                availableWidthDip);

        private static Section BuildTotalSection(
            double totalAmount,
            string amountInWords,
            ClientInfo clientInfo,
            bool showInstallation = true,
            double installationTotal = 0)
        {
            bool isSubtotal = clientInfo != null &&
                              clientInfo.HasAdditionalKp &&
                              clientInfo.AdditionalKps != null &&
                              clientInfo.AdditionalKps.Any(k => k.IsActive && k.Amount > 0);

            double labelPt = isSubtotal ? 9.0 : 10.0;
            double amountPt = isSubtotal ? 11.0 : 13.0;

            var sec = new Section
            {
                Margin = new Thickness(0, 14, 0, 0),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A)),
                BorderThickness = new Thickness(0, 2, 0, 0)
            };
            var p = new Paragraph
            {
                TextAlignment = TextAlignment.Right,
                Margin = new Thickness(0, 8, DrawingColumnWidthDip, 0)
            };
            p.Inlines.Add(new Run("ИТОГО: ") { FontSize = labelPt * 96.0 / 72.0, FontWeight = FontWeights.Bold });
            p.Inlines.Add(new Run(MoneyFormatService.Format(totalAmount) + " руб.")
            {
                FontSize = amountPt * 96.0 / 72.0,
                FontWeight = FontWeights.Bold
            });
            sec.Blocks.Add(p);

            var pw = new Paragraph
            {
                TextAlignment = TextAlignment.Right,
                Margin = new Thickness(0, 4, DrawingColumnWidthDip, 0),
                FontStyle = FontStyles.Italic,
                FontSize = 8.5 * 96.0 / 72.0,
                Foreground = new SolidColorBrush(Color.FromRgb(0x44, 0x44, 0x44))
            };
            pw.Inlines.Add(new Run(amountInWords ?? ""));
            sec.Blocks.Add(pw);

            if (showInstallation && installationTotal > 0)
            {
                var pi = new Paragraph
                {
                    TextAlignment = TextAlignment.Right,
                    Margin = new Thickness(0, 3, DrawingColumnWidthDip, 0),
                    FontSize = 9.0 * 96.0 / 72.0,
                    Foreground = new SolidColorBrush(Color.FromRgb(0x33, 0x33, 0x33))
                };
                pi.Inlines.Add(new Run($"В том числе монтаж: {MoneyFormatService.Format(installationTotal)} руб.")
                {
                    FontWeight = FontWeights.SemiBold
                });
                sec.Blocks.Add(pi);
            }

            return sec;
        }

        private static void BuildAdditionalKpSection(FlowDocument doc, ClientInfo clientInfo, double mainTotal)
        {
            if (!clientInfo.HasAdditionalKp) return;
            var kps = clientInfo.AdditionalKps.Where(k => k.IsActive).ToList();
            if (kps.Count == 0) return;

            double kpSum = kps.Sum(k => k.Amount);

            var titlePara = new Paragraph(new Run(kps.Count == 1 ? "Дополнительное КП" : "Дополнительные КП"))
            {
                FontWeight = FontWeights.Bold,
                FontSize = 9 * 96.0 / 72.0,
                Margin = new Thickness(0, 12, 0, 4)
            };
            doc.Blocks.Add(titlePara);

            if (kpSum <= 0)
            {
                foreach (var kp in kps)
                {
                    if (string.IsNullOrWhiteSpace(kp.Number)) continue;
                    doc.Blocks.Add(new Paragraph(new Run($"К данному заказу прилагается КП № {kp.Number.Trim()}")));
                }
                return;
            }

            double bodyFont = 9 * 96.0 / 72.0;
            double grandFont = 10.5 * 96.0 / 72.0;
            double grandAmountFont = 12 * 96.0 / 72.0;
            double italicFont = 8.5 * 96.0 / 72.0;

            double labelStarWidth = 0.72;
            double amountStarWidth = 0.28;

            Section box = new()
            {
                Background = new SolidColorBrush(Color.FromRgb(0xF5, 0xF5, 0xF5)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(14, 10, 14, 10),
                Margin = new Thickness(0, 6, 0, 6)
            };

            var table = new Table { CellSpacing = 0, Margin = new Thickness(0) };
            table.Columns.Add(new TableColumn { Width = new GridLength(labelStarWidth, GridUnitType.Star) });
            table.Columns.Add(new TableColumn { Width = new GridLength(amountStarWidth, GridUnitType.Star) });
            var group = new TableRowGroup();

            void AddRow(string label, string amount, double fontSize,
                FontWeight labelWeight, FontWeight amountWeight,
                Thickness? topBorder = null, double? amountFontSize = null)
            {
                var row = new TableRow();
                var labelPara = new Paragraph(new Run(label))
                {
                    FontWeight = labelWeight,
                    FontSize = fontSize,
                    Margin = new Thickness(0, 2, 0, 2)
                };
                var amountPara = new Paragraph(new Run(amount))
                {
                    FontWeight = amountWeight,
                    FontSize = amountFontSize ?? fontSize,
                    TextAlignment = TextAlignment.Right,
                    Margin = new Thickness(0, 2, 0, 2)
                };
                var labelCell = new TableCell(labelPara) { Padding = new Thickness(0) };
                var amountCell = new TableCell(amountPara) { Padding = new Thickness(0) };
                if (topBorder.HasValue)
                {
                    var border = topBorder.Value;
                    labelCell.BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x2A, 0x2A));
                    labelCell.BorderThickness = border;
                    labelCell.Padding = new Thickness(0, 5, 0, 0);
                    amountCell.BorderBrush = new SolidColorBrush(Color.FromRgb(0x2A, 0x2A, 0x2A));
                    amountCell.BorderThickness = border;
                    amountCell.Padding = new Thickness(0, 5, 0, 0);
                }
                row.Cells.Add(labelCell);
                row.Cells.Add(amountCell);
                group.Rows.Add(row);
            }

            foreach (var kp in kps)
            {
                string left = string.IsNullOrWhiteSpace(kp.Number)
                    ? "Дополнительное КП"
                    : $"К данному заказу прилагается КП № {kp.Number.Trim()}";
                AddRow(left, MoneyFormatService.Format(kp.Amount) + " руб.", bodyFont,
                    FontWeights.Normal, FontWeights.SemiBold);
            }

            AddRow("Сумма основного КП:", MoneyFormatService.Format(mainTotal) + " руб.", bodyFont,
                FontWeights.Medium, FontWeights.SemiBold);
            foreach (var kp in kps.Where(k => k.Amount > 0))
            {
                string lbl = string.IsNullOrWhiteSpace(kp.Number)
                    ? "Сумма доп. КП"
                    : $"Сумма доп. КП № {kp.Number.Trim()}";
                AddRow(lbl, MoneyFormatService.Format(kp.Amount) + " руб.", bodyFont,
                    FontWeights.Medium, FontWeights.SemiBold);
            }

            double grand = mainTotal + kpSum;
            AddRow("ОБЩИЙ ИТОГ К ОПЛАТЕ:", MoneyFormatService.Format(grand) + " руб.", grandFont,
                FontWeights.Bold, FontWeights.Bold,
                topBorder: new Thickness(0, 1.5, 0, 0),
                amountFontSize: grandAmountFont);

            table.RowGroups.Add(group);
            box.Blocks.Add(table);

            box.Blocks.Add(new Paragraph(new Run(AmountInWordsService.Convert(grand)))
            {
                FontStyle = FontStyles.Italic,
                Margin = new Thickness(0, 4, 0, 0),
                FontSize = italicFont,
                Foreground = new SolidColorBrush(Color.FromRgb(0x44, 0x44, 0x44))
            });
            doc.Blocks.Add(box);
        }

        private static void BuildNotesSection(FlowDocument doc, ClientInfo clientInfo)
        {
            if (string.IsNullOrWhiteSpace(clientInfo.Notes)) return;
            var sec = new Section
            {
                Margin = new Thickness(0, 12, 0, 0),
                Padding = new Thickness(12, 8, 12, 8),
                Background = new SolidColorBrush(Color.FromRgb(0xF9, 0xF9, 0xF9)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88)),
                BorderThickness = new Thickness(3, 0, 0, 0)
            };
            sec.Blocks.Add(new Paragraph(new Run("ПРИМЕЧАНИЯ")
            {
                FontWeight = FontWeights.Bold,
                FontSize = 8.5 * 96.0 / 72.0
            }));

            var noteFontSize = 8.5 * 96.0 / 72.0;
            foreach (var line in NotesFormatter.Parse(clientInfo.Notes))
            {
                var p = new Paragraph
                {
                    FontSize = noteFontSize,
                    Margin = new Thickness(line.IsListItem ? 12 : 0, 3, 0, 0)
                };

                foreach (var inline in NotesRenderer.ToInlines(line))
                    p.Inlines.Add(inline);

                sec.Blocks.Add(p);
            }

            doc.Blocks.Add(sec);
        }

        private static Section BuildTermsAndSignatureFigure()
        {
            var container = new Section
            {
                Margin = new Thickness(0, 40, 0, 0)
            };

            var termsSec = new Section
            {
                BorderBrush = new SolidColorBrush(Color.FromRgb(0xAA, 0xAA, 0xAA)),
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(0, 8, 0, 0),
                Margin = new Thickness(0, 0, 0, 20)
            };
            termsSec.Blocks.Add(new Paragraph(new Run("УСЛОВИЯ"))
            {
                FontWeight = FontWeights.Bold,
                FontSize = 8 * 96.0 / 72.0
            });
            string[] items = {
                "— Срок действия коммерческого предложения — 5 рабочих дней.",
                "— Оплата производится на основании счёта.",
                "— Цены указаны с учётом стоимости материалов."
            };
            foreach (var line in items)
                termsSec.Blocks.Add(new Paragraph(new Run(line))
                {
                    FontSize = 7.5 * 96.0 / 72.0,
                    Margin = new Thickness(0, 1, 0, 1)
                });
            container.Blocks.Add(termsSec);

            var sigTable = new Table { CellSpacing = 0 };
            sigTable.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) });
            sigTable.Columns.Add(new TableColumn { Width = new GridLength(1, GridUnitType.Star) });
            var rowGroup = new TableRowGroup();
            var row = new TableRow();

            var left = new TableCell(new Paragraph(new Run("Исполнитель _____________"))
            {
                FontSize = 9 * 96.0 / 72.0,
                FontWeight = FontWeights.SemiBold
            });
            left.Blocks.Add(new Paragraph(new Run("(подпись, печать)")
            {
                FontSize = 7.5 * 96.0 / 72.0,
                FontStyle = FontStyles.Italic,
                Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88))
            }));

            var right = new TableCell(new Paragraph(new Run("Заказчик _____________"))
            {
                FontSize = 9 * 96.0 / 72.0,
                FontWeight = FontWeights.SemiBold
            });
            right.Blocks.Add(new Paragraph(new Run("(подпись)")
            {
                FontSize = 7.5 * 96.0 / 72.0,
                FontStyle = FontStyles.Italic,
                Foreground = new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88))
            }));

            var sigLine = new SolidColorBrush(Color.FromRgb(0x1A, 0x1A, 0x1A));
            left.BorderBrush = sigLine;
            left.BorderThickness = new Thickness(0, 0, 0, 1);
            right.BorderBrush = sigLine;
            right.BorderThickness = new Thickness(0, 0, 0, 1);

            row.Cells.Add(left);
            row.Cells.Add(right);
            rowGroup.Rows.Add(row);
            sigTable.RowGroups.Add(rowGroup);
            container.Blocks.Add(sigTable);

            return container;
        }
    }
}
