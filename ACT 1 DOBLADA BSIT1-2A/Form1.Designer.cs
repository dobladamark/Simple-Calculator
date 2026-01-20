namespace ACT_1_DOBLADA_BSIT1_2A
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNum1 = new TextBox();
            txtNum2 = new TextBox();
            txtResult = new TextBox();
            btnAdd = new Button();
            btnSub = new Button();
            btnMul = new Button();
            btnDiv = new Button();
            btnReset = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 20F);
            label1.Location = new Point(303, 9);
            label1.Name = "label1";
            label1.Size = new Size(357, 43);
            label1.TabIndex = 0;
            label1.Text = "Simple Calculator";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(251, 90);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 1;
            label2.Text = "Num1:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(251, 174);
            label3.Name = "label3";
            label3.Size = new Size(52, 20);
            label3.TabIndex = 2;
            label3.Text = "Num2:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(251, 350);
            label4.Name = "label4";
            label4.Size = new Size(52, 20);
            label4.TabIndex = 3;
            label4.Text = "Result:";
            label4.Click += label4_Click;
            // 
            // txtNum1
            // 
            txtNum1.Location = new Point(337, 83);
            txtNum1.Name = "txtNum1";
            txtNum1.Size = new Size(288, 27);
            txtNum1.TabIndex = 4;
            txtNum1.TextChanged += txtNum1_TextChanged;
            // 
            // txtNum2
            // 
            txtNum2.Location = new Point(337, 167);
            txtNum2.Name = "txtNum2";
            txtNum2.Size = new Size(288, 27);
            txtNum2.TabIndex = 5;
            txtNum2.TextChanged += txtNum2_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(337, 343);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(288, 27);
            txtResult.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.ActiveBorder;
            btnAdd.ForeColor = SystemColors.ActiveCaptionText;
            btnAdd.Location = new Point(346, 244);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(63, 49);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSub
            // 
            btnSub.BackColor = SystemColors.ActiveBorder;
            btnSub.Location = new Point(415, 244);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(63, 49);
            btnSub.TabIndex = 8;
            btnSub.Text = "-";
            btnSub.UseVisualStyleBackColor = false;
            btnSub.Click += btnSub_Click;
            // 
            // btnMul
            // 
            btnMul.BackColor = SystemColors.ActiveBorder;
            btnMul.Location = new Point(484, 244);
            btnMul.Name = "btnMul";
            btnMul.Size = new Size(63, 49);
            btnMul.TabIndex = 9;
            btnMul.Text = "*";
            btnMul.UseVisualStyleBackColor = false;
            btnMul.Click += btnMul_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = SystemColors.ActiveBorder;
            btnDiv.Location = new Point(553, 244);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(62, 49);
            btnDiv.TabIndex = 10;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += btnDiv_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(444, 426);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 11;
            btnReset.Text = "RESET";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(909, 481);
            Controls.Add(btnReset);
            Controls.Add(btnDiv);
            Controls.Add(btnMul);
            Controls.Add(btnSub);
            Controls.Add(btnAdd);
            Controls.Add(txtResult);
            Controls.Add(txtNum2);
            Controls.Add(txtNum1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNum1;
        private TextBox txtNum2;
        private TextBox txtResult;
        private Button btnAdd;
        private Button btnSub;
        private Button btnMul;
        private Button btnDiv;
        private Button btnReset;
    }
}
