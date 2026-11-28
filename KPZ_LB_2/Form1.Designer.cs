namespace KPZ_LB_2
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
            lblChoose = new System.Windows.Forms.Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(20, 40);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(166, 36);
            button1.TabIndex = 0;
            button1.Text = "Піцерія №1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(197, 40);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(166, 36);
            button2.TabIndex = 1;
            button2.Text = "Піцерія №2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new System.Drawing.Point(374, 40);
            button3.Name = "button3";
            button3.Size = new System.Drawing.Size(166, 36);
            button3.TabIndex = 2;
            button3.Text = "Піцерія №3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(20, 92);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.BackColor = System.Drawing.Color.White;
            textBox1.ReadOnly = true;
            textBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            textBox1.Size = new System.Drawing.Size(520, 228);
            textBox1.TabIndex = 3;
            // 
            // lblChoose
            // 
            lblChoose.AutoSize = true;
            lblChoose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblChoose.Location = new System.Drawing.Point(20, 16);
            lblChoose.Name = "lblChoose";
            lblChoose.Text = "Оберіть піцерію";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(560, 340);
            Controls.Add(lblChoose);
            Controls.Add(textBox1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Піцерії";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblChoose;

        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox1;
    }
}
