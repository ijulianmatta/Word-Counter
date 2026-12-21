namespace WordCounter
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
            lblTitke = new Label();
            lblInput = new Label();
            txtInput = new TextBox();
            btnButton = new Button();
            lblResult = new Label();
            lblExtra = new Label();
            SuspendLayout();
            // 
            // lblTitke
            // 
            lblTitke.AutoSize = true;
            lblTitke.Location = new Point(323, 27);
            lblTitke.Name = "lblTitke";
            lblTitke.Size = new Size(164, 32);
            lblTitke.TabIndex = 0;
            lblTitke.Text = "Word Counter";
            lblTitke.Click += label1_Click;
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(334, 75);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(121, 32);
            lblInput.TabIndex = 1;
            lblInput.Text = "Enter text:";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(287, 130);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(200, 39);
            txtInput.TabIndex = 2;
            // 
            // btnButton
            // 
            btnButton.Location = new Point(220, 204);
            btnButton.Name = "btnButton";
            btnButton.Size = new Size(311, 46);
            btnButton.TabIndex = 3;
            btnButton.Text = "Count Words";
            btnButton.UseVisualStyleBackColor = true;
            btnButton.Click += btnButton_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(304, 294);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(151, 32);
            lblResult.TabIndex = 4;
            lblResult.Text = "Word  count:";
            lblResult.Click += lblResult_Click;
            // 
            // lblExtra
            // 
            lblExtra.AutoSize = true;
            lblExtra.Location = new Point(50, 342);
            lblExtra.Name = "lblExtra";
            lblExtra.Size = new Size(0, 32);
            lblExtra.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblExtra);
            Controls.Add(lblResult);
            Controls.Add(btnButton);
            Controls.Add(txtInput);
            Controls.Add(lblInput);
            Controls.Add(lblTitke);
            Name = "Form1";
            Text = "Word Counter";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitke;
        private Label lblInput;
        private TextBox txtInput;
        private Button btnButton;
        private Label lblResult;
        private Label lblExtra;
    }
}
