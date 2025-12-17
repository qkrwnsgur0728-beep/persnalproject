using System.Windows.Forms;
using WinFormsApp18;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        public string s1;
        public void Data(string data)
        {
            cash.Text = data;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string s1 = "";
            cash.Text = "";

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("기종을 선택해주세요");
            }
            else if (radioButton1.Checked == true)
            {
                button2.Enabled = true;
                C1.Enabled = true;
                C2.Enabled = true;
                C3.Enabled = true;
                C4.Enabled = true;
                radioButton1.Enabled = false;
                radioButton2.Enabled = false;
                button1.Enabled = false;
                back1.Enabled = true;
            }

            if (radioButton1.Checked == true)
                s1 += 1550000 + "\n";
            if (radioButton2.Checked == true)
            {
                Form3 form3 = new Form3();
                form3.Show();
                this.Close();

            }




            cash.Text = s1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string s2 = "";
            colorchoice.Text = "";

            if (!C1.Checked && !C2.Checked && !C3.Checked && !C4.Checked)
            {
                MessageBox.Show("색상을 선택해주세요");
                return;
            }

            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            if (C1.Checked)
            {
                pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_Max_데저트_티타늄-removebg-preview.png");
                colorchoice.Text = "데저트 티타늄";
            }
            else if (C2.Checked)
            {
                pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_max_내추럴_티타늄-removebg-preview.png");
                colorchoice.Text = "내추럴 티타늄";
            }
            else if (C3.Checked)
            {
                pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_max_화이트_티타늄-removebg-preview.png");
                colorchoice.Text = "화이트 티타늄";
            }
            else if (C4.Checked)
            {
                pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_max_블랙_티타늄-removebg-preview.png");
                colorchoice.Text = "블랙 티타늄";
            }

            GB1.Enabled = true;
            GB2.Enabled = true;
            GB3.Enabled = true;
            GB4.Enabled = true;
            GBchoice.Enabled = true;
            button2.Enabled = false;
            C1.Enabled = false;
            C2.Enabled = false;
            C3.Enabled = false;
            C4.Enabled = false;
            back1.Enabled = false;
            back2.Enabled = true;




        }



        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {


            if ((radioButton1.Checked && C1.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 데저트 티타늄 , 용량은 128GB입니다.");
            }
            if ((radioButton1.Checked && C1.Checked && GB2.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 데저트 티타늄 , 용량은 256GB입니다.");
            }
            if ((radioButton1.Checked && C1.Checked && GB3.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 데저트 티타늄 , 용량은 512GB입니다.");

            }
            if ((radioButton1.Checked && C1.Checked && GB4.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 데저트 티타늄 , 용량은 1TB입니다.");
            }

            if ((radioButton1.Checked && C2.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 내추럴 티타늄 , 용량은 128GB입니다.");
            }
            if ((radioButton1.Checked && C2.Checked && GB2.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 내추럴 티타늄 , 용량은 256GB입니다.");
            }
            if ((radioButton1.Checked && C2.Checked && GB3.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 내추럴 티타늄 , 용량은 512GB입니다.");
            }
            if ((radioButton1.Checked && C2.Checked && GB4.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 내추럴 티타늄 , 용량은 1TB입니다.");
            }


            if ((radioButton1.Checked && C3.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 화이트 티타늄 , 용량은 128GB입니다.");
            }
            if ((radioButton1.Checked && C3.Checked && GB2.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 화이트 티타늄 , 용량은 256GB입니다.");
            }
            if ((radioButton1.Checked && C3.Checked && GB3.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 화이트 티타늄 , 용량은 512GB입니다.");
            }
            if ((radioButton1.Checked && C3.Checked && GB4.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 화이트 티타늄 , 용량은 1TB입니다.");
            }

            if ((radioButton1.Checked && C4.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 블랙 티타늄 , 용량은 128GB입니다.");
            }
            if ((radioButton1.Checked && C4.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 블랙 티타늄 , 용량은 256GB입니다.");
            }
            if ((radioButton1.Checked && C4.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 블랙 티타늄 , 용량은 512GB입니다.");
            }
            if ((radioButton1.Checked && C4.Checked && GB1.Checked))
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro ,색상은 블랙 티타늄 , 용량은 1TB입니다.");
            }

            Form4 form4 = new Form4();
            form4.Show();
            this.Close();



        }

        private void GBchoice_Click(object sender, EventArgs e)
        {
            string s1 = "";
            cash.Text = "";
            int number = 1550000;
            int num1 = 0;
            int num2 = 150000;
            int num3 = 450000;
            int num4 = 750000;
            if (!GB1.Checked && !GB2.Checked && !GB3.Checked && !GB4.Checked)
            {
                MessageBox.Show("용량을 선택해 주세요");
                return;
            }



            else if (GB1.Checked == true)
            {
                number += num1;
                s1 = number.ToString();
            }
            else if (GB2.Checked == true)
            {
                number += num2;
                s1 = number.ToString();
            }
            else if (GB3.Checked == true)
            {
                number += num3;
                s1 = number.ToString();
            }
            else if (GB4.Checked == true)
            {
                number += num4;
                s1 = number.ToString();
            }
            cash.Text = s1;
            GB1.Enabled = false;
            GB2.Enabled = false;
            GB3.Enabled = false;
            GB4.Enabled = false;
            GBchoice.Enabled = false;
            back2.Enabled = false;
            button4.Enabled = true;
            back3.Enabled = true;
            back4.Enabled = true;
        }






        private void splitContainer2_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void splitContainer3_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void back1_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            C1.Enabled = false;
            C2.Enabled = false;
            C3.Enabled = false;
            C4.Enabled = false;
            back1.Enabled = false;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            button1.Enabled = true;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }


        private void back2_Click(object sender, EventArgs e)
        {
            GB1.Enabled = false;
            GB2.Enabled = false;
            GB3.Enabled = false;
            GB4.Enabled = false;
            GBchoice.Enabled = false;
            button2.Enabled = true;
            C1.Enabled = true;
            C2.Enabled = true;
            C3.Enabled = true;
            C4.Enabled = true;
            back2.Enabled = false;
            back1.Enabled = true;
            C1.Checked = false;
            C2.Checked = false;
            C3.Checked = false;
            C4.Checked = false;
            int number = 1550000;
            if (GB1.Checked == true)
            {

                s1 = number.ToString();
            }
            if (GB2.Checked == true)
            {

                s1 = number.ToString();
            }
            if (GB3.Checked == true)
            {

                s1 = number.ToString();
            }
            if (GB4.Checked == true)
            {

                s1 = number.ToString();
            }
            cash.Text = s1;
        }


        private void cash_Click(object sender, EventArgs e)
        {

        }

        private void C1_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_1-removebg-preview.png");
            colorchoice.Text = "데저트 티타늄";
        }

        private void C2_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_3-removebg-preview.png");
            colorchoice.Text = "내추럴 티타늄";
        }

        private void C3_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_2-removebg-preview.png");
            colorchoice.Text = "화이트 티타늄";
        }

        private void C4_MouseClick(object sender, MouseEventArgs e)
        {
            pictureBox1.Load(@"C:\Users\moble\Documents\카카오톡 받은 파일\23_Kiosk_박준혁\23_Kiosk_박준혁\박준혁 개인프로젝트\WinFormsApp18\WinFormsApp18\pro_4-removebg-preview.png");
            colorchoice.Text = "블랙 티타늄";
        }

        private void back3_Click(object sender, EventArgs e)
        {
            GB1.Enabled = true;
            GB2.Enabled = true;
            GB3.Enabled = true;
            GB4.Enabled = true;
            GBchoice.Enabled = true;

            back2.Enabled = true;
            button4.Enabled = false;
            back3.Enabled = false;

            GB1.Checked = false;
            GB2.Checked = false;
            GB3.Checked = false;
            GB4.Checked = false;


        }


        private void GB1_MouseClick(object sender, MouseEventArgs e)
        {
            int number = 1550000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GB2_MouseClick(object sender, MouseEventArgs e)
        {
            int number = 1700000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GB3_MouseClick(object sender, MouseEventArgs e)
        {
            int number = 2000000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GB4_MouseClick(object sender, MouseEventArgs e)
        {
            int number = 2300000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void back4_Click(object sender, EventArgs e)
        {
            GB1.Checked = false;
            GB2.Checked = false;
            GB3.Checked = false;
            GB4.Checked = false;
            C1.Checked = false;
            C2.Checked = false;
            C3.Checked = false;
            C4.Checked = false;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            cash.Text = "-";
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            button1.Enabled = true;
            button4.Enabled = false;

            back4.Enabled = false;
            back3.Enabled = false;



        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void C1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
