using ShuntingYardAlgorithm;
using UserInterfaceHandler;
using System.Text;

namespace Calculator
{
    partial class Calculator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        readonly Tokenizer tokenizer = new Tokenizer();
        readonly ShuntingYardParser parser = new ShuntingYardParser();
        readonly Evaluator evaluator = new Evaluator();

        readonly InputHandler inputHandler = new InputHandler();

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            LeftParenthesis = new Button();
            RightParenthesis = new Button();
            button0 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            textBox1 = new TextBox();
            buttonPlus = new Button();
            buttonMinus = new Button();
            buttonMultipy = new Button();
            buttonDivision = new Button();
            buttonExponent = new Button();
            buttonCalculation = new Button();
            buttonDelete = new Button();
            buttonPoint = new Button();
            SuspendLayout();
            // 
            // LeftParenthesis
            // 
            LeftParenthesis.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            LeftParenthesis.Location = new Point(5, 274);
            LeftParenthesis.Name = "LeftParenthesis";
            LeftParenthesis.Size = new Size(65, 75);
            LeftParenthesis.TabIndex = 0;
            LeftParenthesis.Text = "(";
            LeftParenthesis.UseVisualStyleBackColor = true;
            LeftParenthesis.Click += buttonParenthesis_Click;
            // 
            // RightParenthesis
            // 
            RightParenthesis.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            RightParenthesis.Location = new Point(124, 274);
            RightParenthesis.Name = "RightParenthesis";
            RightParenthesis.Size = new Size(65, 75);
            RightParenthesis.TabIndex = 1;
            RightParenthesis.Text = ")";
            RightParenthesis.UseVisualStyleBackColor = true;
            RightParenthesis.Click += buttonParenthesis_Click;
            // 
            // button0
            // 
            button0.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button0.Location = new Point(68, 274);
            button0.Name = "button0";
            button0.Size = new Size(65, 75);
            button0.TabIndex = 2;
            button0.Text = "0";
            button0.UseVisualStyleBackColor = true;
            button0.Click += buttonDigit_Click;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(1, 204);
            button1.Name = "button1";
            button1.Size = new Size(65, 75);
            button1.TabIndex = 3;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += buttonDigit_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.Location = new Point(64, 204);
            button2.Name = "button2";
            button2.Size = new Size(65, 75);
            button2.TabIndex = 4;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += buttonDigit_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button3.Location = new Point(124, 204);
            button3.Name = "button3";
            button3.Size = new Size(65, 75);
            button3.TabIndex = 5;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += buttonDigit_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button4.Location = new Point(1, 136);
            button4.Name = "button4";
            button4.Size = new Size(65, 75);
            button4.TabIndex = 6;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += buttonDigit_Click;
            // 
            // button5
            // 
            button5.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button5.Location = new Point(64, 136);
            button5.Name = "button5";
            button5.Size = new Size(65, 75);
            button5.TabIndex = 7;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += buttonDigit_Click;
            // 
            // button6
            // 
            button6.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button6.Location = new Point(124, 136);
            button6.Name = "button6";
            button6.Size = new Size(65, 75);
            button6.TabIndex = 8;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += buttonDigit_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button7.Location = new Point(5, 66);
            button7.Name = "button7";
            button7.Size = new Size(65, 75);
            button7.TabIndex = 9;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += buttonDigit_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button8.Location = new Point(64, 66);
            button8.Name = "button8";
            button8.Size = new Size(65, 75);
            button8.TabIndex = 10;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += buttonDigit_Click;
            // 
            // button9
            // 
            button9.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button9.Location = new Point(124, 66);
            button9.Name = "button9";
            button9.Size = new Size(65, 75);
            button9.TabIndex = 11;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += buttonDigit_Click;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            textBox1.Location = new Point(-3, 12);
            textBox1.MaxLength = 25;
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(316, 50);
            textBox1.TabIndex = 12;
            textBox1.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonPlus
            // 
            buttonPlus.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonPlus.Location = new Point(186, 66);
            buttonPlus.Name = "buttonPlus";
            buttonPlus.Size = new Size(65, 75);
            buttonPlus.TabIndex = 13;
            buttonPlus.Text = "+";
            buttonPlus.UseVisualStyleBackColor = true;
            buttonPlus.Click += buttonMathSign_Click;
            // 
            // buttonMinus
            // 
            buttonMinus.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonMinus.Location = new Point(248, 68);
            buttonMinus.Name = "buttonMinus";
            buttonMinus.Size = new Size(65, 75);
            buttonMinus.TabIndex = 14;
            buttonMinus.Text = "-";
            buttonMinus.UseVisualStyleBackColor = true;
            buttonMinus.Click += buttonMathSign_Click;
            // 
            // buttonMultipy
            // 
            buttonMultipy.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonMultipy.Location = new Point(186, 136);
            buttonMultipy.Name = "buttonMultipy";
            buttonMultipy.Size = new Size(65, 75);
            buttonMultipy.TabIndex = 15;
            buttonMultipy.Text = "*";
            buttonMultipy.UseVisualStyleBackColor = true;
            buttonMultipy.Click += buttonMathSign_Click;
            // 
            // buttonDivision
            // 
            buttonDivision.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonDivision.Location = new Point(248, 136);
            buttonDivision.Name = "buttonDivision";
            buttonDivision.Size = new Size(65, 75);
            buttonDivision.TabIndex = 16;
            buttonDivision.Text = "/";
            buttonDivision.UseVisualStyleBackColor = true;
            buttonDivision.Click += buttonMathSign_Click;
            // 
            // buttonExponent
            // 
            buttonExponent.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonExponent.Location = new Point(186, 204);
            buttonExponent.Name = "buttonExponent";
            buttonExponent.Size = new Size(65, 75);
            buttonExponent.TabIndex = 17;
            buttonExponent.Text = "^";
            buttonExponent.UseVisualStyleBackColor = true;
            buttonExponent.Click += buttonMathSign_Click;
            // 
            // buttonCalculation
            // 
            buttonCalculation.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonCalculation.Location = new Point(186, 274);
            buttonCalculation.Name = "buttonCalculation";
            buttonCalculation.Size = new Size(65, 75);
            buttonCalculation.TabIndex = 18;
            buttonCalculation.Text = "=";
            buttonCalculation.UseVisualStyleBackColor = true;
            buttonCalculation.Click += buttonCalculation_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonDelete.Location = new Point(248, 274);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(65, 75);
            buttonDelete.TabIndex = 19;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonPoint
            // 
            buttonPoint.Font = new Font("Times New Roman", 24F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonPoint.Location = new Point(248, 204);
            buttonPoint.Name = "buttonPoint";
            buttonPoint.Size = new Size(65, 75);
            buttonPoint.TabIndex = 20;
            buttonPoint.Text = ",";
            buttonPoint.UseVisualStyleBackColor = true;
            buttonPoint.Click += buttonPoint_Click;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(315, 350);
            Controls.Add(buttonPoint);
            Controls.Add(buttonDelete);
            Controls.Add(buttonCalculation);
            Controls.Add(buttonExponent);
            Controls.Add(buttonDivision);
            Controls.Add(buttonMultipy);
            Controls.Add(buttonMinus);
            Controls.Add(buttonPlus);
            Controls.Add(textBox1);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(button0);
            Controls.Add(RightParenthesis);
            Controls.Add(LeftParenthesis);
            Name = "Calculator";
            Text = "Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button LeftParenthesis;
        private Button RightParenthesis;
        private Button button0;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private TextBox textBox1;
        private Button buttonPlus;
        private Button buttonMinus;
        private Button buttonMultipy;
        private Button buttonDivision;
        private Button buttonExponent;
        private Button buttonCalculation;
        private Button buttonDelete;
        private Button buttonPoint;
    }
}
