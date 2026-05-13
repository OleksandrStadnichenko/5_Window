namespace _5_Window
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            groupBox2 = new GroupBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            groupBox3 = new GroupBox();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(74, 46);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(322, 125);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Розмір вікна";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(180, 74);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(132, 34);
            textBox2.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 41);
            label1.Name = "label1";
            label1.Size = new Size(133, 28);
            label1.TabIndex = 3;
            label1.Text = "Ширина (см):";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(180, 33);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(132, 34);
            textBox1.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 80);
            label2.Name = "label2";
            label2.Size = new Size(118, 28);
            label2.TabIndex = 4;
            label2.Text = "Висота (см):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Controls.Add(checkBox2);
            groupBox2.Location = new Point(74, 177);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(322, 125);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(6, 33);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(118, 32);
            checkBox1.TabIndex = 9;
            checkBox1.Text = "Доставка";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(6, 80);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(266, 32);
            checkBox2.TabIndex = 10;
            checkBox2.Text = "Підвіконик (200 грн за м)";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radioButton3);
            groupBox3.Controls.Add(radioButton2);
            groupBox3.Controls.Add(radioButton1);
            groupBox3.Controls.Add(label3);
            groupBox3.Location = new Point(427, 46);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(276, 196);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Стіклопакет";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(6, 110);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(200, 32);
            radioButton3.TabIndex = 2;
            radioButton3.TabStop = true;
            radioButton3.Text = "Енергозберігаюча";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(6, 73);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(155, 32);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "Двухкамерна";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(6, 35);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(161, 32);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Однокамерна";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 164);
            label3.Name = "label3";
            label3.Size = new Size(206, 28);
            label3.TabIndex = 5;
            label3.Text = "Ціна за кв. м: 350 грн";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(427, 261);
            label4.Name = "label4";
            label4.Size = new Size(0, 28);
            label4.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(433, 362);
            button1.Name = "button1";
            button1.Size = new Size(134, 44);
            button1.TabIndex = 7;
            button1.Text = "Розрахувати";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(609, 362);
            button2.Name = "button2";
            button2.Size = new Size(94, 44);
            button2.TabIndex = 8;
            button2.Text = "Вихід";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 630);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Стіклопакет";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private TextBox textBox2;
        private Label label1;
        private TextBox textBox1;
        private Label label2;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label3;
        private Label label4;
        private Button button1;
        private Button button2;
    }
}
