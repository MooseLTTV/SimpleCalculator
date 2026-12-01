using System.Globalization;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object? sender, EventArgs e) => Calculate(subtract: false);

        private void SubtractButton_Click(object? sender, EventArgs e) => Calculate(subtract: true);

        private void Calculate(bool subtract)
        {
            if (!decimal.TryParse(firstInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var first))
            {
                ShowError("Enter a valid number in the first field.");
                firstInput.Focus();
                return;
            }

            if (!decimal.TryParse(secondInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var second))
            {
                ShowError("Enter a valid number in the second field.");
                secondInput.Focus();
                return;
            }

            try
            {
                var result = subtract ? first - second : first + second;
                resultLabel.ForeColor = SystemColors.ControlText;
                resultLabel.Text = $"Result: {result.ToString(CultureInfo.CurrentCulture)}";
            }
            catch (OverflowException)
            {
                ShowError("The result is outside the supported numeric range.");
            }
        }

        private void ShowError(string message)
        {
            resultLabel.ForeColor = Color.Firebrick;
            resultLabel.Text = message;
        }
    }
}
