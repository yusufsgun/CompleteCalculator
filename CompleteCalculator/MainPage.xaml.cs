using System;
using System.Globalization;

namespace CompleteCalculator;

public partial class MainPage : ContentPage
{
    double firstNumber;
    string operation = "";

    public MainPage()
    {
        InitializeComponent();
    }

    bool TryGetCurrentEntry(out double number)
    {
        number = 0;

        if (string.IsNullOrWhiteSpace(NumberEntry.Text))
            return false;

        return double.TryParse(NumberEntry.Text,
                               NumberStyles.Any,
                               CultureInfo.InvariantCulture,
                               out number);
    }

    void OnAddClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out firstNumber))
            return;

        operation = "+";
        NumberEntry.Text = "";
    }

    void OnSubtractClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out firstNumber))
            return;

        operation = "-";
        NumberEntry.Text = "";
    }

    void OnMultiplyClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out firstNumber))
            return;

        operation = "×";
        NumberEntry.Text = "";
    }

    void OnDivideClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out firstNumber))
            return;

        operation = "÷";
        NumberEntry.Text = "";
    }

    void OnEqualsClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out double secondNumber))
            return;

        double result = 0;

        switch (operation)
        {
            case "+":
                result = firstNumber + secondNumber;
                break;
            case "-":
                result = firstNumber - secondNumber;
                break;
            case "×":
                result = firstNumber * secondNumber;
                break;
            case "÷":
                if (secondNumber == 0)
                {
                    ResultLabel.Text = "Hata: 0'a bölünemez";
                    NumberEntry.Text = "";
                    return;
                }
                result = firstNumber / secondNumber;
                break;
            default:
                result = secondNumber;
                break;
        }

        ResultLabel.Text = "Sonuç: " + result.ToString(CultureInfo.InvariantCulture);
        NumberEntry.Text = "";
        operation = "";
        firstNumber = 0;
    }

    void OnClearAllClicked(object sender, EventArgs e)
    {
        NumberEntry.Text = "";
        ResultLabel.Text = "";
        firstNumber = 0;
        operation = "";
    }

    void OnClearEntryClicked(object sender, EventArgs e)
    {
        NumberEntry.Text = "";
    }

    void OnSquareClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out double value))
            return;

        double result = value * value;
        ResultLabel.Text = "Sonuç: " + result.ToString(CultureInfo.InvariantCulture);
        NumberEntry.Text = result.ToString(CultureInfo.InvariantCulture);
    }

    void OnSqrtClicked(object sender, EventArgs e)
    {
        if (!TryGetCurrentEntry(out double value))
            return;

        if (value < 0)
        {
            ResultLabel.Text = "Hata: Negatif sayının kökü yok";
            return;
        }

        double result = Math.Sqrt(value);
        ResultLabel.Text = "Sonuç: " + result.ToString(CultureInfo.InvariantCulture);
        NumberEntry.Text = result.ToString(CultureInfo.InvariantCulture);
    }

    void OnDecimalClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(NumberEntry.Text))
        {
            NumberEntry.Text = "0.";
        }
        else if (!NumberEntry.Text.Contains("."))
        {
            NumberEntry.Text += ".";
        }
    }
}
