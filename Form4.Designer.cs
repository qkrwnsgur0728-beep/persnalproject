namespace WinFormsApp18
{
    partial class Form4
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
            label1 = new Label();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            cbPay = new ComboBox();
            lbPayInfo = new ListBox();
            nyPay = new Button();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(119, 208);
            label1.Name = "label1";
            label1.Size = new Size(225, 30);
            label1.TabIndex = 1;
            label1.Text = "도로명주소 / 상세주소";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(119, 241);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(347, 23);
            textBox2.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "강원도", "경기도", "경상남도", "경상북도", "서울특별시", "전라남도", "전라북도", "충청남도", "충청북도" });
            comboBox1.Location = new Point(119, 154);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(377, 157);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(121, 23);
            comboBox2.TabIndex = 5;
            // 
            // button2
            // 
            button2.Location = new Point(491, 241);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "입력";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(277, 152);
            label2.Name = "label2";
            label2.Size = new Size(94, 30);
            label2.TabIndex = 8;
            label2.Text = "시/구/군";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(79, 147);
            label3.Name = "label3";
            label3.Size = new Size(34, 30);
            label3.TabIndex = 9;
            label3.Text = "도";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(151, 291);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(375, 88);
            textBox3.TabIndex = 10;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(1041, 63);
            label4.Name = "label4";
            label4.Size = new Size(104, 30);
            label4.TabIndex = 11;
            label4.Text = "결제 방법";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(200, 53);
            label5.Name = "label5";
            label5.Size = new Size(209, 30);
            label5.TabIndex = 12;
            label5.Text = "배송지를 입력하세요";
            // 
            // cbPay
            // 
            cbPay.FormattingEnabled = true;
            cbPay.Items.AddRange(new object[] { "신용카드", "무통장입금" });
            cbPay.Location = new Point(1013, 113);
            cbPay.Name = "cbPay";
            cbPay.Size = new Size(121, 23);
            cbPay.TabIndex = 13;
            cbPay.SelectedIndexChanged += cbPay_SelectedIndexChanged;
            // 
            // lbPayInfo
            // 
            lbPayInfo.FormattingEnabled = true;
            lbPayInfo.ItemHeight = 15;
            lbPayInfo.Items.AddRange(new object[] { "일시불", "3개월 할부", "6개월 할부", "9개월 할부", "12개월 할부" });
            lbPayInfo.Location = new Point(1013, 170);
            lbPayInfo.Name = "lbPayInfo";
            lbPayInfo.Size = new Size(120, 94);
            lbPayInfo.TabIndex = 14;
            // 
            // nyPay
            // 
            nyPay.Location = new Point(1199, 152);
            nyPay.Name = "nyPay";
            nyPay.Size = new Size(75, 23);
            nyPay.TabIndex = 15;
            nyPay.Text = "결제";
            nyPay.UseVisualStyleBackColor = true;
            nyPay.Click += nyPay_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(31, 319);
            label6.Name = "label6";
            label6.Size = new Size(114, 25);
            label6.TabIndex = 16;
            label6.Text = "입력한 주소";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1571, 646);
            Controls.Add(label6);
            Controls.Add(nyPay);
            Controls.Add(lbPayInfo);
            Controls.Add(cbPay);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBox3);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(label1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button button2;
        private Label label2;
        private Label label3;
        private TextBox textBox3;
        private Label label4;
        private Label label5;
        private ComboBox cbPay;
        private ListBox lbPayInfo;
        private Button nyPay;
        private Label label6;
    }
}