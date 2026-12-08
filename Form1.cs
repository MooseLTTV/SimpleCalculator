using System.Globalization;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        private void AddButton_Click(object? sender, EventArgs e) => Calculate(Operation.Add);

        private void SubtractButton_Click(object? sender, EventArgs e) => Calculate(Operation.Subtract);

        private void MultiplyButton_Click(object? sender, EventArgs e) => Calculate(Operation.Multiply);

        private void DivideButton_Click(object? sender, EventArgs e) => Calculate(Operation.Divide);

        private enum Operation
        {
            Add,
            Subtract,
            Multiply,
            Divide
        }

        private void Calculate(Operation operation)
        {
            if (!decimal.TryParse(firstInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var first))
            {
                ShowError("Invalid input: enter a valid number in the first field.");
                firstInput.Focus();
                return;
            }

            if (!decimal.TryParse(secondInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var second))
            {
                ShowError("Invalid input: enter a valid number in the second field.");
                secondInput.Focus();
                return;
            }

            if (operation == Operation.Divide && second == decimal.Zero)
            {
                ShowError("Cannot divide by zero. Enter a number other than zero.");
                secondInput.Focus();
                return;
            }

            try
            {
                var result = operation switch
                {
                    Operation.Add => first + second,
                    Operation.Subtract => first - second,
                    Operation.Multiply => first * second,
                    Operation.Divide => first / second,
                    _ => throw new InvalidOperationException("Unknown operation.")
                };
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
