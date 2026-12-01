using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using MosquitoNetCalculator.Models;
using MosquitoNetCalculator.Services;

namespace MosquitoNetCalculator.Controls
{
    public enum DraftRecoveryAction
    {
        None,
        RestoreAll,
        RestoreSelective,
        Discard
    }

    /// <summary>
    /// Excel-style modal dialog for resolving an unsaved pending draft.
    /// When <see cref="IsMandatory"/> is true (on startup), the user must explicitly
    /// restore or delete the draft before continuing or creating a new order.
    /// </summary>
    public partial class DraftRecoveryDialog : Window
    {
        private bool _allowClose;

        public OrderData Draft { get; }
        public bool IsMandatory { get; }
        public DraftRecoveryAction Action { get; private set; } = DraftRecoveryAction.None;

        public DraftRecoveryDialog(OrderData draft, bool isMandatory = true)
        {
            InitializeComponent();
            Draft = draft ?? throw new ArgumentNullException(nameof(draft));
            IsMandatory = isMandatory;

            PopulateDraftInfo(draft);
            ConfigureMode(isMandatory);
        }

        private void PopulateDraftInfo(OrderData draft)
        {
            string client = !string.IsNullOrWhiteSpace(draft.ClientName)
                ? draft.ClientName.Trim()
                : (!string.IsNullOrWhiteSpace(draft.ClientPhone)
                    ? draft.ClientPhone.Trim()
                    : "Новый заказ");

            if (!string.IsNullOrWhiteSpace(draft.ClientAddress))
            {
                client = $"{client} · {draft.ClientAddress.Trim()}";
            }

            TxtDraftClient.Text = $"Клиент: {client}";
            TxtDraftDate.Text = $"от {draft.UpdatedAt:dd.MM.yyyy HH:mm}";

            int itemCount = draft.Items?.Count ?? 0;
            TxtDraftSummary.Text = $"Позиций: {itemCount} · Сумма: {MoneyFormatService.Format(draft.TotalAmount)} ₽";

            BtnSelective.Visibility = itemCount > 0 ? Visibility.Visible : Visibility.Collapsed;

            if (draft.Items != null && draft.Items.Count > 0)
            {
                var lines = new List<string>();
                const int maxPreview = 4;
                foreach (var item in draft.Items.Take(maxPreview))
                {
                    string dim = (item.Width > 0 && item.Height > 0)
                        ? $" ({item.Width}×{item.Height} мм)"
                        : "";
                    string unit = item.Name == "Уплотнение" && item.Width == 0 ? "м.п." : "шт.";
                    lines.Add($"• {item.Name}{dim} × {item.Quantity} {unit}");
                }
                if (draft.Items.Count > maxPreview)
                {
                    lines.Add($"… и ещё {draft.Items.Count - maxPreview}");
                }
                TxtItemsPreview.Text = string.Join("\n", lines);
                TxtItemsPreview.Visibility = Visibility.Visible;
            }
            else
            {
                TxtItemsPreview.Visibility = Visibility.Collapsed;
            }
        }

        private void ConfigureMode(bool isMandatory)
        {
            if (isMandatory)
            {
                BtnClose.Visibility = Visibility.Collapsed;
                TxtPrompt.Text = "Обнаружен несохранённый черновик заказа. Восстановите его или удалите, чтобы продолжить работу:";
            }
            else
            {
                BtnClose.Visibility = Visibility.Visible;
                TxtPrompt.Text = "Вы можете восстановить сохранённый черновик целиком, выбрать отдельные позиции или удалить его:";
            }
        }

        private void CompleteWithAction(DraftRecoveryAction action, bool? dialogResult)
        {
            Action = action;
            _allowClose = true;
            try { DialogResult = dialogResult; } catch (InvalidOperationException) { }
            Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
                DragMove();
        }

        private void BtnRestore_Click(object sender, RoutedEventArgs e)
        {
            CompleteWithAction(DraftRecoveryAction.RestoreAll, true);
        }

        private void BtnSelective_Click(object sender, RoutedEventArgs e)
        {
            CompleteWithAction(DraftRecoveryAction.RestoreSelective, true);
        }

        private void BtnDiscard_Click(object sender, RoutedEventArgs e)
        {
            CompleteWithAction(DraftRecoveryAction.Discard, false);
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            if (IsMandatory) return;
            CompleteWithAction(DraftRecoveryAction.None, null);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                if (IsMandatory)
                {
                    e.Handled = true;
                }
                else
                {
                    e.Handled = true;
                    CompleteWithAction(DraftRecoveryAction.None, null);
                }
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            if (IsMandatory && !_allowClose && Action == DraftRecoveryAction.None)
            {
                if (Application.Current == null || !Application.Current.Dispatcher.HasShutdownStarted)
                {
                    e.Cancel = true;
                    return;
                }
            }
            base.OnClosing(e);
        }
    }
}
