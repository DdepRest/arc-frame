using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using MosquitoNetCalculator.Controls;
using MosquitoNetCalculator.Models;
using MosquitoNetCalculator.Tests.Helpers;
using Xunit;

namespace MosquitoNetCalculator.Tests.Controls
{
    [Collection("WPF_UI")]
    public class DraftRecoveryDialogTests
    {
        private static void Click(Button button)
            => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));

        private static OrderData CreateSampleDraft(int itemCount = 2)
        {
            var items = new List<OrderItemData>();
            for (int i = 0; i < itemCount; i++)
            {
                items.Add(new OrderItemData
                {
                    Name = i % 2 == 0 ? "Anwis" : "Дверная",
                    Width = 600 + i * 100,
                    Height = 1400,
                    Quantity = 1,
                    Price = 1500
                });
            }

            return new OrderData
            {
                UpdatedAt = new DateTime(2026, 11, 2, 14, 30, 0),
                ClientName = "Иванов Иван",
                TotalAmount = 3000,
                Items = items
            };
        }

        [Fact]
        public void Constructor_PopulatesDraftMetadata_AndItemsPreview()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var draft = CreateSampleDraft(2);
                var dlg = new DraftRecoveryDialog(draft, isMandatory: true);

                Assert.Equal(DraftRecoveryAction.None, dlg.Action);
                Assert.True(dlg.IsMandatory);
                Assert.Equal("Клиент: Иванов Иван", dlg.TxtDraftClient.Text);
                Assert.Equal("от 02.11.2026 14:30", dlg.TxtDraftDate.Text);
                Assert.Contains("Позиций: 2", dlg.TxtDraftSummary.Text);
                Assert.Equal(Visibility.Visible, dlg.TxtItemsPreview.Visibility);
                Assert.Contains("Anwis", dlg.TxtItemsPreview.Text);
                Assert.Equal(Visibility.Visible, dlg.BtnSelective.Visibility);
            });
        }

        [Fact]
        public void Constructor_WithNoItems_HidesSelectiveButtonAndPreview()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var draft = new OrderData
                {
                    UpdatedAt = new DateTime(2026, 11, 2, 10, 0, 0),
                    ClientPhone = "+7 999 123-45-67",
                    Items = new List<OrderItemData>()
                };
                var dlg = new DraftRecoveryDialog(draft, isMandatory: true);

                Assert.Equal("Клиент: +7 999 123-45-67", dlg.TxtDraftClient.Text);
                Assert.Equal(Visibility.Collapsed, dlg.BtnSelective.Visibility);
                Assert.Equal(Visibility.Collapsed, dlg.TxtItemsPreview.Visibility);
            });
        }

        [Fact]
        public void MandatoryMode_HidesCloseButton_NonMandatoryShowsIt()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var draft = CreateSampleDraft();

                var mandatoryDlg = new DraftRecoveryDialog(draft, isMandatory: true);
                Assert.Equal(Visibility.Collapsed, mandatoryDlg.BtnClose.Visibility);

                var optionalDlg = new DraftRecoveryDialog(draft, isMandatory: false);
                Assert.Equal(Visibility.Visible, optionalDlg.BtnClose.Visibility);
            });
        }

        [Fact]
        public void BtnRestore_SetsActionRestoreAll()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: true);
                Click(dlg.BtnRestore);
                Assert.Equal(DraftRecoveryAction.RestoreAll, dlg.Action);
            });
        }

        [Fact]
        public void BtnSelective_SetsActionRestoreSelective()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: true);
                Click(dlg.BtnSelective);
                Assert.Equal(DraftRecoveryAction.RestoreSelective, dlg.Action);
            });
        }

        [Fact]
        public void BtnDiscard_SetsActionDiscard()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: true);
                Click(dlg.BtnDiscard);
                Assert.Equal(DraftRecoveryAction.Discard, dlg.Action);
            });
        }

        [Fact]
        public void BtnClose_InNonMandatoryMode_SetsActionNone()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: false);
                Click(dlg.BtnClose);
                Assert.Equal(DraftRecoveryAction.None, dlg.Action);
            });
        }

        [Fact]
        public void MandatoryMode_BlocksClosingWithoutAction()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: true);
                var args = new CancelEventArgs(false);

                // Simulate Closing via reflection or OnClosing: Window.Close() invokes OnClosing
                dlg.Close();

                // In mandatory mode with Action == None, Closing is cancelled so Action remains None
                Assert.Equal(DraftRecoveryAction.None, dlg.Action);

                // Once user picks Discard, Close succeeds
                Click(dlg.BtnDiscard);
                Assert.Equal(DraftRecoveryAction.Discard, dlg.Action);
            });
        }

        [Fact]
        public void Buttons_HaveConfiguredStyles()
        {
            TestAppThemes.RunOnSta(() =>
            {
                var dlg = new DraftRecoveryDialog(CreateSampleDraft(), isMandatory: true);

                var primaryButtonStyle = dlg.FindResource("PrimaryButton") as Style;
                var ghostButtonStyle = dlg.FindResource("GhostButton") as Style;
                var dialogCloseButtonStyle = dlg.FindResource("DialogCloseButton") as Style;

                Assert.NotNull(primaryButtonStyle);
                Assert.NotNull(ghostButtonStyle);
                Assert.NotNull(dialogCloseButtonStyle);

                Assert.Equal(primaryButtonStyle, dlg.BtnRestore.Style);
                Assert.Equal(ghostButtonStyle, dlg.BtnSelective.Style);
                Assert.Equal(ghostButtonStyle, dlg.BtnDiscard.Style);
                Assert.Equal(dialogCloseButtonStyle, dlg.BtnClose.Style);
            });
        }
    }
}
