namespace SimpleCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel calculatorLayout;
        private Label firstInputLabel;
        private Label secondInputLabel;
        private TextBox firstInput;
        private TextBox secondInput;
        private FlowLayoutPanel operationButtons;
        private Button addButton;
        private Button subtractButton;
        private Button multiplyButton;
        private Button divideButton;
        private Label resultLabel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            calculatorLayout = new TableLayoutPanel();
            firstInputLabel = new Label();
            firstInput = new TextBox();
            secondInputLabel = new Label();
            secondInput = new TextBox();
            operationButtons = new FlowLayoutPanel();
            addButton = new Button();
            subtractButton = new Button();
            multiplyButton = new Button();
            divideButton = new Button();
            resultLabel = new Label();
            calculatorLayout.SuspendLayout();
            operationButtons.SuspendLayout();
            SuspendLayout();
            // 
            // calculatorLayout
            // 
            calculatorLayout.ColumnCount = 2;
            calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            calculatorLayout.Controls.Add(firstInputLabel, 0, 0);
            calculatorLayout.Controls.Add(firstInput, 1, 0);
            calculatorLayout.Controls.Add(secondInputLabel, 0, 1);
            calculatorLayout.Controls.Add(secondInput, 1, 1);
            calculatorLayout.Controls.Add(operationButtons, 0, 2);
            calculatorLayout.Controls.Add(resultLabel, 0, 3);
            calculatorLayout.Dock = DockStyle.Fill;
            calculatorLayout.Location = new Point(0, 0);
            calculatorLayout.Name = "calculatorLayout";
            calculatorLayout.Padding = new Padding(12);
            calculatorLayout.RowCount = 4;
            calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            calculatorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            calculatorLayout.Size = new Size(420, 230);
            calculatorLayout.TabIndex = 0;
            // 
            // firstInputLabel
            // 
            firstInputLabel.Dock = DockStyle.Fill;
            firstInputLabel.Location = new Point(15, 12);
            firstInputLabel.Name = "firstInputLabel";
            firstInputLabel.Size = new Size(104, 42);
            firstInputLabel.TabIndex = 0;
            firstInputLabel.Text = "First number:";
            firstInputLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // firstInput
            // 
            firstInput.AccessibleRole = AccessibleRole.Text;
            firstInput.Dock = DockStyle.Fill;
            firstInput.Location = new Point(125, 15);
            firstInput.Name = "firstInput";
            firstInput.Size = new Size(280, 23);
            firstInput.TabIndex = 1;
            firstInput.TextAlign = HorizontalAlignment.Right;
            // 
            // secondInputLabel
            // 
            secondInputLabel.Dock = DockStyle.Fill;
            secondInputLabel.Location = new Point(15, 54);
            secondInputLabel.Name = "secondInputLabel";
            secondInputLabel.Size = new Size(104, 42);
            secondInputLabel.TabIndex = 2;
            secondInputLabel.Text = "Second number:";
            secondInputLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // secondInput
            // 
            secondInput.AccessibleRole = AccessibleRole.Text;
            secondInput.Dock = DockStyle.Fill;
            secondInput.Location = new Point(125, 57);
            secondInput.Name = "secondInput";
            secondInput.Size = new Size(280, 23);
            secondInput.TabIndex = 3;
            secondInput.TextAlign = HorizontalAlignment.Right;
            // 
            // operationButtons
            // 
            calculatorLayout.SetColumnSpan(operationButtons, 2);
            operationButtons.Controls.Add(addButton);
            operationButtons.Controls.Add(subtractButton);
            operationButtons.Controls.Add(multiplyButton);
            operationButtons.Controls.Add(divideButton);
            operationButtons.Dock = DockStyle.Fill;
            operationButtons.Location = new Point(15, 99);
            operationButtons.Name = "operationButtons";
            operationButtons.Size = new Size(390, 44);
            operationButtons.TabIndex = 4;
            operationButtons.WrapContents = false;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.None;
            addButton.Location = new Point(3, 3);
            addButton.Name = "addButton";
            addButton.Size = new Size(72, 32);
            addButton.TabIndex = 4;
            addButton.Text = "+  Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += AddButton_Click;
            // 
            // subtractButton
            // 
            subtractButton.Anchor = AnchorStyles.None;
            subtractButton.Location = new Point(81, 3);
            subtractButton.Name = "subtractButton";
            subtractButton.Size = new Size(72, 32);
            subtractButton.TabIndex = 5;
            subtractButton.Text = "−  Subtract";
            subtractButton.UseVisualStyleBackColor = true;
            subtractButton.Click += SubtractButton_Click;
            // 
            // multiplyButton
            // 
            multiplyButton.Anchor = AnchorStyles.None;
            multiplyButton.Location = new Point(159, 3);
            multiplyButton.Name = "multiplyButton";
            multiplyButton.Size = new Size(72, 32);
            multiplyButton.TabIndex = 6;
            multiplyButton.Text = "×  Multiply";
            multiplyButton.UseVisualStyleBackColor = true;
            multiplyButton.Click += MultiplyButton_Click;
            // 
            // divideButton
            // 
            divideButton.Anchor = AnchorStyles.None;
            divideButton.Location = new Point(237, 3);
            divideButton.Name = "divideButton";
            divideButton.Size = new Size(72, 32);
            divideButton.TabIndex = 7;
            divideButton.Text = "÷  Divide";
            divideButton.UseVisualStyleBackColor = true;
            divideButton.Click += DivideButton_Click;
            // 
            // resultLabel
            // 
            resultLabel.AccessibleName = "Calculation result";
            calculatorLayout.SetColumnSpan(resultLabel, 2);
            resultLabel.Dock = DockStyle.Fill;
            resultLabel.Location = new Point(15, 146);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(390, 72);
            resultLabel.TabIndex = 6;
            resultLabel.Text = "Enter two numbers and choose an operation.";
            resultLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AcceptButton = addButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 230);
            Controls.Add(calculatorLayout);
            MinimumSize = new Size(360, 220);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simple Calculator";
            calculatorLayout.ResumeLayout(false);
            calculatorLayout.PerformLayout();
            operationButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}
