using System.Collections.Generic;
using System.Linq;
using MosquitoNetCalculator.Models;
using MosquitoNetCalculator.Services;
using MosquitoNetCalculator.Tests.Helpers;
using Xunit;

namespace MosquitoNetCalculator.Tests.Services
{
    public class KpTableLayoutTests
    {
        [Fact]
        public void ComputeColumnWidths_SumsToTotalWidth_AndPreservesMinNameWidth()
        {
            WpfTestHelper.RunOnSta(() =>
            {
                var items = new List<OrderItem>
                {
                    new()
                    {
                        Name = "Anwis",
                        Color = "Тёмно-коричневый RAL 8017",
                        Width = 1110,
                        Height = 2333,
                        Quantity = 3,
                        Price = 18000,
                        Total = 54000
                    }
                };

                var widths = KpTableLayout.ComputeColumnWidths(items, 670.0);

                Assert.Equal(KpTableLayout.ColumnCount, widths.Length);
                Assert.Equal(670.0, widths.Sum(), 1);
                Assert.True(widths[KpTableLayout.NameColumnIndex] >= KpTableLayout.MinNameWidthDip);
                // «Кол-во» (5) и «Пл./Дл.» (7) не сжимаются ниже 46 / 48 DIP
                Assert.True(widths[5] >= 46.0);
                Assert.True(widths[7] >= 48.0);
                return true;
            });
        }

        [Fact]
        public void ComputeColumnWidths_ExpandsPriceAndSumForLargeAmounts()
        {
            WpfTestHelper.RunOnSta(() =>
            {
                var small = new List<OrderItem>
                {
                    new() { Name = "Anwis", Width = 500, Height = 500, Quantity = 1, Price = 100, Total = 100 }
                };
                var large = new List<OrderItem>
                {
                    new() { Name = "Anwis", Width = 500, Height = 500, Quantity = 1, Price = 999999, Total = 999999 }
                };

                var wSmall = KpTableLayout.ComputeColumnWidths(small, 670.0);
                var wLarge = KpTableLayout.ComputeColumnWidths(large, 670.0);

                Assert.True(wLarge[9] >= wSmall[9]);
                Assert.True(wLarge[10] >= wSmall[10]);
                return true;
            });
        }

        [Fact]
        public void FlowDocumentBuilder_SingleItem_FitsOnOnePage_WithExactPixelColumns()
        {
            WpfTestHelper.RunOnSta(() =>
            {
                var builder = new FlowDocumentBuilder();
                var items = new List<OrderItem>
                {
                    new()
                    {
                        Name = "Anwis",
                        Color = "Белый",
                        Width = 1000,
                        Height = 1400,
                        Quantity = 1,
                        Price = 1800,
                        Total = 2232
                    }
                };
                var doc = builder.Build(items, new ClientInfo { ContractNumber = "2-74" }, 2232, "Две тысячи двести тридцать два рубля 00 копеек");
                Assert.NotNull(doc);

                var paginator = ((System.Windows.Documents.IDocumentPaginatorSource)doc!).DocumentPaginator;
                paginator.ComputePageCount();
                Assert.Equal(1, paginator.PageCount);

                var table = doc.Blocks.OfType<System.Windows.Documents.Table>().First();
                Assert.Equal(12, table.Columns.Count);
                Assert.All(table.Columns, col => Assert.Equal(System.Windows.GridUnitType.Pixel, col.Width.GridUnitType));
                Assert.Equal(670.0, table.Columns.Sum(c => c.Width.Value), 1);
                return true;
            });
        }
    }
}
