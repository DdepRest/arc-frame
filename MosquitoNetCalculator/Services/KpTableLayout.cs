using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using MosquitoNetCalculator.Models;

namespace MosquitoNetCalculator.Services
{
    /// <summary>
    /// Единый расчёт автоширины 12 колонок таблицы КП для FlowDocument и PDF.
    /// Гарантирует, что заголовки («Кол-во», «Пл./Дл.») и числа не сжимаются,
    /// а «Наименование» получает весь оставшийся простор (минимум 115 DIP).
    /// </summary>
    public static class KpTableLayout
    {
        public const int ColumnCount = 12;
        public const int NameColumnIndex = 1;
        public const double MinNameWidthDip = 115.0;

        public static readonly string[] Headers =
        {
            "№", "Наименование", "Цвет", "Ш,\u00A0мм", "В,\u00A0мм", "Кол-во",
            "Монтаж", "Пл./Дл.", "Ед.", "Цена", "Сумма", "Чертёж"
        };

        private static readonly double[] MinWidths =
        {
            24, MinNameWidthDip, 48, 42, 42, 46,
            50, 48, 28, 56, 62, 56
        };

        private static readonly double[] MaxWidths =
        {
            32, 400, 100, 66, 66, 64,
            86, 66, 40, 92, 104, 66
        };

        /// <summary>
        /// Вычисляет ширины всех 12 колонок в DIP так, чтобы их сумма равнялась
        /// <paramref name="totalWidthDip"/>.
        /// </summary>
        public static double[] ComputeColumnWidths(
            IReadOnlyList<OrderItem> items,
            double totalWidthDip = 670.0,
            double cellHorizontalPaddingDip = 12.0)
        {
            var widths = new double[ColumnCount];
            var headerTypeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
            var bodyTypeface = new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);

            double headerFontSize = 8.0 * 96.0 / 72.0;
            double bodyFontSize = 9.0 * 96.0 / 72.0;

            for (int col = 0; col < ColumnCount; col++)
            {
                if (col == NameColumnIndex) continue;

                double needed = MeasureText(Headers[col], headerTypeface, headerFontSize) + cellHorizontalPaddingDip;

                if (items != null)
                {
                    for (int r = 0; r < items.Count; r++)
                    {
                        string val = GetCellText(items[r], r + 1, col);
                        if (!string.IsNullOrEmpty(val))
                        {
                            double w = MeasureText(val, bodyTypeface, bodyFontSize) + cellHorizontalPaddingDip;
                            if (w > needed) needed = w;
                        }
                    }
                }

                widths[col] = Math.Clamp(needed, MinWidths[col], MaxWidths[col]);
            }

            double fixedSum = 0;
            for (int col = 0; col < ColumnCount; col++)
            {
                if (col != NameColumnIndex) fixedSum += widths[col];
            }

            double remaining = totalWidthDip - fixedSum;
            if (remaining < MinNameWidthDip)
            {
                // Пропорционально ужимаем широкие текстовые колонки (Цвет, Монтаж),
                // не трогая числовые минимумы, чтобы Наименование сохранило >= 115 DIP.
                double deficit = MinNameWidthDip - remaining;
                int[] shrinkable = { 2, 6, 9, 10 };
                double availableShrink = 0;
                foreach (int c in shrinkable)
                    availableShrink += Math.Max(0, widths[c] - MinWidths[c]);

                if (availableShrink > 0)
                {
                    double ratio = Math.Min(1.0, deficit / availableShrink);
                    foreach (int c in shrinkable)
                        widths[c] -= Math.Max(0, widths[c] - MinWidths[c]) * ratio;
                }

                fixedSum = 0;
                for (int col = 0; col < ColumnCount; col++)
                {
                    if (col != NameColumnIndex) fixedSum += widths[col];
                }
                remaining = totalWidthDip - fixedSum;
            }

            widths[NameColumnIndex] = remaining;
            return widths;
        }

        private static string GetCellText(OrderItem item, int rowNumber, int col)
        {
            return col switch
            {
                0 => rowNumber.ToString(CultureInfo.InvariantCulture),
                2 => item.Color ?? "",
                3 => item.Width > 0 ? ((long)item.Width).ToString("N0", CultureInfo.InvariantCulture) : "",
                4 => item.Height > 0 ? ((long)item.Height).ToString("N0", CultureInfo.InvariantCulture) : "",
                5 => item.QuantityDisplay ?? "",
                6 => item.KpInstallationCellText ?? "",
                7 => (item.IsAmountOnly || (item.IsQuantityOptional && item.Quantity <= 1))
                        ? ""
                        : item.CalculatedValue.ToString("F3", CultureInfo.InvariantCulture),
                8 => item.Unit ?? "",
                9 => MoneyFormatService.Format(item.Price),
                10 => MoneyFormatService.Format(item.TotalWithDeduction),
                _ => ""
            };
        }

        private static double MeasureText(string text, Typeface typeface, double fontSize)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            var ft = new FormattedText(
                text,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                typeface,
                fontSize,
                Brushes.Black,
                1.0);
            return ft.WidthIncludingTrailingWhitespace;
        }
    }
}
