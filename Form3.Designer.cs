namespace WinFormsApp18
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            splitContainer3 = new SplitContainer();
            pictureBox1 = new PictureBox();
            splitContainer1 = new SplitContainer();
            button1 = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            back1 = new Button();
            C1 = new RadioButton();
            C4 = new RadioButton();
            C2 = new RadioButton();
            C3 = new RadioButton();
            label2 = new Label();
            button2 = new Button();
            colorchoice = new Label();
            label1 = new Label();
            back4 = new Button();
            back2 = new Button();
            splitContainer2 = new SplitContainer();
            label5 = new Label();
            GBchoice = new Button();
            GB2 = new RadioButton();
            GB3 = new RadioButton();
            GB4 = new RadioButton();
            back3 = new Button();
            button4 = new Button();
            label7 = new Label();
            cash = new Label();
            label3 = new Label();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer3).BeginInit();
            splitContainer3.Panel1.SuspendLayout();
            splitContainer3.Panel2.SuspendLayout();
            splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // splitContainer3
            // 
            splitContainer3.Location = new Point(28, 12);
            splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            splitContainer3.Panel1.BackColor = Color.White;
            splitContainer3.Panel1.Controls.Add(pictureBox1);
            // 
            // splitContainer3.Panel2
            // 
            splitContainer3.Panel2.BackColor = Color.White;
            splitContainer3.Panel2.Controls.Add(splitContainer1);
            splitContainer3.Size = new Size(776, 432);
            splitContainer3.SplitterDistance = 353;
            splitContainer3.TabIndex = 40;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 28);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(366, 360);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(3, 15);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.White;
            splitContainer1.Panel1.Controls.Add(button1);
            splitContainer1.Panel1.Controls.Add(radioButton1);
            splitContainer1.Panel1.Controls.Add(radioButton2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.White;
            splitContainer1.Panel2.Controls.Add(back1);
            splitContainer1.Panel2.Controls.Add(C1);
            splitContainer1.Panel2.Controls.Add(C4);
            splitContainer1.Panel2.Controls.Add(C2);
            splitContainer1.Panel2.Controls.Add(C3);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(button2);
            splitContainer1.Panel2.Controls.Add(colorchoice);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Size = new Size(437, 436);
            splitContainer1.SplitterDistance = 218;
            splitContainer1.TabIndex = 37;
            // 
            // button1
            // 
            button1.Location = new Point(358, 87);
            button1.Name = "button1";
            button1.Size = new Size(55, 45);
            button1.TabIndex = 27;
            button1.Text = "기종 \r\n선택";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Image = (Image)resources.GetObject("radioButton1.Image");
            radioButton1.Location = new Point(3, 0);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(364, 106);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Image = (Image)resources.GetObject("radioButton2.Image");
            radioButton2.Location = new Point(0, 112);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(362, 103);
            radioButton2.TabIndex = 2;
            radioButton2.TabStop = true;
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // back1
            // 
            back1.Enabled = false;
            back1.Location = new Point(303, 99);
            back1.Name = "back1";
            back1.Size = new Size(75, 23);
            back1.TabIndex = 37;
            back1.Text = "뒤로";
            back1.UseVisualStyleBackColor = true;
            back1.Click += back1_Click_1;
            // 
            // C1
            // 
            C1.AutoSize = true;
            C1.Enabled = false;
            C1.Image = (Image)resources.GetObject("C1.Image");
            C1.Location = new Point(21, 116);
            C1.Name = "C1";
            C1.Size = new Size(57, 51);
            C1.TabIndex = 33;
            C1.TabStop = true;
            C1.UseVisualStyleBackColor = true;
            C1.CheckedChanged += C1_CheckedChanged;
            // 
            // C4
            // 
            C4.AutoSize = true;
            C4.Enabled = false;
            C4.Image = (Image)resources.GetObject("C4.Image");
            C4.Location = new Point(246, 121);
            C4.Name = "C4";
            C4.Size = new Size(51, 45);
            C4.TabIndex = 36;
            C4.TabStop = true;
            C4.UseVisualStyleBackColor = true;
            C4.CheckedChanged += C4_CheckedChanged;
            // 
            // C2
            // 
            C2.AutoSize = true;
            C2.Enabled = false;
            C2.Image = (Image)resources.GetObject("C2.Image");
            C2.Location = new Point(98, 121);
            C2.Name = "C2";
            C2.Size = new Size(52, 49);
            C2.TabIndex = 34;
            C2.TabStop = true;
            C2.UseVisualStyleBackColor = true;
            C2.CheckedChanged += C2_CheckedChanged;
            // 
            // C3
            // 
            C3.AutoSize = true;
            C3.Enabled = false;
            C3.Image = (Image)resources.GetObject("C3.Image");
            C3.Location = new Point(170, 123);
            C3.Name = "C3";
            C3.Size = new Size(53, 44);
            C3.TabIndex = 35;
            C3.TabStop = true;
            C3.UseVisualStyleBackColor = true;
            C3.CheckedChanged += C3_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("맑은 고딕", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 74);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 9;
            label2.Text = "색상 :";
            // 
            // button2
            // 
            button2.Enabled = false;
            button2.Location = new Point(301, 70);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 28;
            button2.Text = "색상 선택";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // colorchoice
            // 
            colorchoice.AutoSize = true;
            colorchoice.Location = new Point(78, 78);
            colorchoice.Name = "colorchoice";
            colorchoice.Size = new Size(12, 15);
            colorchoice.TabIndex = 11;
            colorchoice.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(2, 19);
            label1.Name = "label1";
            label1.Size = new Size(311, 25);
            label1.TabIndex = 8;
            label1.Text = "색상. 맘에 드는 색상을 선택하세요";
            // 
            // back4
            // 
            back4.Enabled = false;
            back4.Location = new Point(17, 154);
            back4.Name = "back4";
            back4.Size = new Size(90, 23);
            back4.TabIndex = 32;
            back4.Text = "전체 초기화";
            back4.UseVisualStyleBackColor = true;
            back4.Click += back4_Click_1;
            // 
            // back2
            // 
            back2.Location = new Point(282, 17);
            back2.Name = "back2";
            back2.Size = new Size(75, 23);
            back2.TabIndex = 31;
            back2.Text = "뒤로";
            back2.UseVisualStyleBackColor = true;
            back2.Click += back2_Click_1;
            // 
            // splitContainer2
            // 
            splitContainer2.Location = new Point(28, 450);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.BackColor = Color.White;
            splitContainer2.Panel1.Controls.Add(back2);
            splitContainer2.Panel1.Controls.Add(label5);
            splitContainer2.Panel1.Controls.Add(GBchoice);
            splitContainer2.Panel1.Controls.Add(GB2);
            splitContainer2.Panel1.Controls.Add(GB3);
            splitContainer2.Panel1.Controls.Add(GB4);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.BackColor = Color.White;
            splitContainer2.Panel2.Controls.Add(back4);
            splitContainer2.Panel2.Controls.Add(back3);
            splitContainer2.Panel2.Controls.Add(button4);
            splitContainer2.Panel2.Controls.Add(label7);
            splitContainer2.Panel2.Controls.Add(cash);
            splitContainer2.Size = new Size(776, 583);
            splitContainer2.SplitterDistance = 284;
            splitContainer2.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(17, 15);
            label5.Name = "label5";
            label5.Size = new Size(140, 25);
            label5.TabIndex = 20;
            label5.Text = "저장 용량 선택";
            // 
            // GBchoice
            // 
            GBchoice.Enabled = false;
            GBchoice.Location = new Point(187, 17);
            GBchoice.Name = "GBchoice";
            GBchoice.Size = new Size(75, 23);
            GBchoice.TabIndex = 29;
            GBchoice.Text = "용량 선택";
            GBchoice.UseVisualStyleBackColor = true;
            GBchoice.Click += GBchoice_Click_1;
            // 
            // GB2
            // 
            GB2.AutoSize = true;
            GB2.Enabled = false;
            GB2.Image = (Image)resources.GetObject("GB2.Image");
            GB2.Location = new Point(30, 63);
            GB2.Name = "GB2";
            GB2.Size = new Size(351, 95);
            GB2.TabIndex = 17;
            GB2.UseVisualStyleBackColor = true;
            GB2.CheckedChanged += GB2_CheckedChanged;
            // 
            // GB3
            // 
            GB3.AutoSize = true;
            GB3.Enabled = false;
            GB3.Image = (Image)resources.GetObject("GB3.Image");
            GB3.Location = new Point(411, 65);
            GB3.Name = "GB3";
            GB3.Size = new Size(354, 100);
            GB3.TabIndex = 18;
            GB3.UseVisualStyleBackColor = true;
            GB3.CheckedChanged += GB3_CheckedChanged;
            // 
            // GB4
            // 
            GB4.AutoSize = true;
            GB4.Enabled = false;
            GB4.Image = (Image)resources.GetObject("GB4.Image");
            GB4.Location = new Point(31, 169);
            GB4.Name = "GB4";
            GB4.Size = new Size(358, 105);
            GB4.TabIndex = 19;
            GB4.UseVisualStyleBackColor = true;
            GB4.CheckedChanged += GB4_CheckedChanged;
            // 
            // back3
            // 
            back3.Enabled = false;
            back3.Location = new Point(30, 110);
            back3.Name = "back3";
            back3.Size = new Size(75, 23);
            back3.TabIndex = 32;
            back3.Text = "뒤로";
            back3.UseVisualStyleBackColor = true;
            back3.Click += back3_Click_1;
            // 
            // button4
            // 
            button4.Enabled = false;
            button4.Location = new Point(30, 71);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 30;
            button4.Text = "결제";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(30, 23);
            label7.Name = "label7";
            label7.Size = new Size(90, 21);
            label7.TabIndex = 23;
            label7.Text = "결제 금액 :";
            // 
            // cash
            // 
            cash.AutoSize = true;
            cash.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            cash.Location = new Point(135, 15);
            cash.Name = "cash";
            cash.Size = new Size(22, 30);
            cash.TabIndex = 26;
            cash.Text = "-";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(500, 301);
            label3.Name = "label3";
            label3.Size = new Size(0, 15);
            label3.TabIndex = 39;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-46, -7);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(1024, 2048);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 42;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(853, 1061);
            Controls.Add(splitContainer3);
            Controls.Add(splitContainer2);
            Controls.Add(label3);
            Controls.Add(pictureBox2);
            Name = "Form3";
            Text = "Form3";
            splitContainer3.Panel1.ResumeLayout(false);
            splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer3).EndInit();
            splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SplitContainer splitContainer3;
        private PictureBox pictureBox1;
        private SplitContainer splitContainer1;
        private Button button1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private Button back1;
        private RadioButton C1;
        private RadioButton C4;
        private RadioButton C2;
        private RadioButton C3;
        private Label label2;
        private Button button2;
        private Label colorchoice;
        private Label label1;
        private Button back4;
        private Button back2;
        private SplitContainer splitContainer2;
        private Label label5;
        private Button GBchoice;
        private RadioButton GB2;
        private RadioButton GB3;
        private RadioButton GB4;
        private Button back3;
        private Button button4;
        private Label label7;
        private Label cash;
        private Label label3;
        private PictureBox pictureBox2;
    }
}