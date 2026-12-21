using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MaisSabor.Wpf.Controls;

public class MoneyTextBox : TextBox
{
    private const long MAX_CENTS = 999_999;
    private static readonly CultureInfo PtBr = new("pt-BR");

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(decimal?),
        typeof(MoneyTextBox),
        new FrameworkPropertyMetadata(
            null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnValueChanged));

    public decimal? Value
    {
        get => (decimal?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public MoneyTextBox()
    {
        IsUndoEnabled = false;
        AllowDrop = false;

        DataObject.AddPastingHandler(this, OnPasting);
        CommandManager.AddPreviewExecutedHandler(this, OnPreviewCommandExecuted);
    }

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        e.Handled = true;
        AddDigits(e.Text);
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (e.Key is Key.Back or Key.Delete)
        {
            e.Handled = true;
            RemoveDigit();
        }
        else if (e.Key == Key.Space)
        {
            e.Handled = true;
        }

        base.OnPreviewKeyDown(e);
    }

    private static void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        var moneyTextBox = (MoneyTextBox)sender;

        moneyTextBox.Text = moneyTextBox.Value?.ToString("N2", PtBr) ?? string.Empty;
        moneyTextBox.CaretIndex = moneyTextBox.Text.Length;
    }

    private void OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is string text)
            AddDigits(text);

        e.CancelCommand();
    }

    private void OnPreviewCommandExecuted(object sender, ExecutedRoutedEventArgs e)
    {
        if (e.Command == ApplicationCommands.Cut)
            e.Handled = true;
    }

    private void AddDigits(string text)
    {
        var digits = text.Where(char.IsAsciiDigit).ToList();

        if (digits.Count == 0)
            return;

        var cents = ToCents(Value);

        foreach (var digit in digits)
        {
            var newCents = (cents * 10) + (digit - '0');

            if (newCents > MAX_CENTS)
                break;

            cents = newCents;
        }

        Value = cents / 100m;
    }

    private void RemoveDigit()
    {
        if (Value is null)
            return;

        var cents = SelectionLength > 0 ? 0 : ToCents(Value) / 10;

        Value = cents == 0 ? null : cents / 100m;
    }

    private static long ToCents(decimal? value) => (long)((value ?? 0) * 100);
}