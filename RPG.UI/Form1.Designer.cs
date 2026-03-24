namespace RPG.UI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BasicAttack = new Button();
            SpecialAttack = new Button();
            richTextBox1 = new RichTextBox();
            labelStatus = new Label();
            SuspendLayout();
            // 
            // BasicAttack
            // 
            BasicAttack.Location = new Point(60, 338);
            BasicAttack.Name = "BasicAttack";
            BasicAttack.Size = new Size(129, 34);
            BasicAttack.TabIndex = 0;
            BasicAttack.Text = "BasicAttack";
            BasicAttack.UseVisualStyleBackColor = true;
            BasicAttack.Click += button1_Click;
            // 
            // SpecialAttack
            // 
            SpecialAttack.Location = new Point(580, 338);
            SpecialAttack.Name = "SpecialAttack";
            SpecialAttack.Size = new Size(147, 34);
            SpecialAttack.TabIndex = 1;
            SpecialAttack.Text = "SpecialAttack";
            SpecialAttack.UseVisualStyleBackColor = true;
            SpecialAttack.Click += button2_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(144, 12);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(476, 211);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = "";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(144, 248);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(97, 25);
            labelStatus.TabIndex = 3;
            labelStatus.Text = "labelStatus";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(781, 418);
            Controls.Add(labelStatus);
            Controls.Add(richTextBox1);
            Controls.Add(SpecialAttack);
            Controls.Add(BasicAttack);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BasicAttack;
        private Button SpecialAttack;
        private RichTextBox richTextBox1;
        private Label labelStatus;
    }
}