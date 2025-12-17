using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1;

namespace WinFormsApp18
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }










        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {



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




            Form4 form4 = new Form4();
            form4.Show();
            this.Close();



        }














        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string s1 = "";
            cash.Text = "";

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("기종을 선택해주세요");
            }
            else if (radioButton2.Checked == true)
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

            if (radioButton2.Checked == true)
                s1 += 1900000 + "\n";
            if (radioButton1.Checked == true)
            {
                Form2 form2 = new Form2();
                form2.Show(); this.Close();
            }
            cash.Text = s1;
        }

        private void button2_Click_1(object sender, EventArgs e)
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
                pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_Max1-removebg-preview.png");
                colorchoice.Text = "데저트 티타늄";
            }
            else if (C2.Checked)
            {
                pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_2-removebg-preview.png");
                colorchoice.Text = "내추럴 티타늄";
            }
            else if (C3.Checked)
            {
                pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_3-removebg-preview.png");
                colorchoice.Text = "화이트 티타늄";
            }
            else if (C4.Checked)
            {
                pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_4-removebg-preview.png");
                colorchoice.Text = "블랙 티타늄";
            }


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

        private void back1_Click_1(object sender, EventArgs e)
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

        private void C1_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_Max_데저트_티타늄-removebg-preview.png");
            colorchoice.Text = "데저트 티타늄";
        }
        private void C2_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_max_내추럴_티타늄-removebg-preview.png");
            colorchoice.Text = "내추럴 티타늄";
        }

        private void C3_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_max_화이트_티타늄-removebg-preview.png");
            colorchoice.Text = "화이트 티타늄";
        }

        private void C4_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox1.Load(@"C:\Users\모블\source\repos\WinFormsApp18\WinFormsApp18\pro_max_블랙_티타늄-removebg-preview.png");
            colorchoice.Text = "블랙 티타늄";
        }

        private void GB2_CheckedChanged(object sender, EventArgs e)
        {
            string s1;
            int number = 1900000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GB3_CheckedChanged(object sender, EventArgs e)
        {
            string s1;
            int number = 2200000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GB4_CheckedChanged(object sender, EventArgs e)
        {
            string s1;
            int number = 2500000;
            s1 = number.ToString();
            cash.Text = s1;
        }

        private void GBchoice_Click_1(object sender, EventArgs e)
        {
            string s1 = "";
            cash.Text = "";
            int number = 1900000;
            int num2 = 0;
            int num3 = 300000;
            int num4 = 600000;
            if (!GB2.Checked && !GB3.Checked && !GB4.Checked)
            {
                MessageBox.Show("용량을 선택해 주세요");
                return;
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

            GB2.Enabled = false;
            GB3.Enabled = false;
            GB4.Enabled = false;
            GBchoice.Enabled = false;
            back2.Enabled = false;
            button4.Enabled = true;
            back3.Enabled = true;
            back4.Enabled = true;
        }

        private void back2_Click_1(object sender, EventArgs e)
        {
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

            if (GB2.Checked == true)
            {

                cash.Text = number.ToString();
            }
            if (GB3.Checked == true)
            {

                cash.Text = number.ToString();
            }
            if (GB4.Checked == true)
            {

                cash.Text = number.ToString();
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (radioButton2.Checked && C1.Checked && GB2.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 데저트 티타늄 , 용량은 256GB입니다.");
            }
            if (radioButton2.Checked && C1.Checked && GB3.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 데저트 티타늄 , 용량은 512GB입니다.");

            }
            if (radioButton2.Checked && C1.Checked && GB4.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 데저트 티타늄 , 용량은 1TB입니다.");
            }


            if (radioButton2.Checked && C2.Checked && GB2.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 내추럴 티타늄 , 용량은 256GB입니다.");
            }
            if (radioButton2.Checked && C2.Checked && GB3.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 내추럴 티타늄 , 용량은 512GB입니다.");
            }
            if (radioButton2.Checked && C2.Checked && GB4.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 내추럴 티타늄 , 용량은 1TB입니다.");
            }



            if (radioButton2.Checked && C3.Checked && GB2.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 화이트 티타늄 , 용량은 256GB입니다.");
            }
            if (radioButton2.Checked && C3.Checked && GB3.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 화이트 티타늄 , 용량은 512GB입니다.");
            }
            if (radioButton2.Checked && C3.Checked && GB4.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 화이트 티타늄 , 용량은 1TB입니다.");
            }
            if (radioButton2.Checked && C4.Checked && GB2.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 블랙 티타늄 , 용량은 256GB입니다.");
            }
            if (radioButton2.Checked && C4.Checked && GB3.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 블랙 티타늄 , 용량은 512GB입니다.");
            }
            if (radioButton2.Checked && C4.Checked && GB4.Checked)
            {
                MessageBox.Show($"고객님께서 고르신 기종은 iPhone Pro Max ,색상은 블랙 티타늄 , 용량은 1TB입니다.");
            }




            Form4 form4 = new Form4();
            form4.Show();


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
        }

        private void back3_Click_1(object sender, EventArgs e)
        {
            GB2.Enabled = true;
            GB3.Enabled = true;
            GB4.Enabled = true;
            GBchoice.Enabled = true;
            back2.Enabled = true;
            button4.Enabled = false;
            back3.Enabled = false;
            GB2.Checked = false;
            GB3.Checked = false;
            GB4.Checked = false;
            back4.Enabled = false;
        }

        private void back4_Click_1(object sender, EventArgs e)
        {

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
            back4.Enabled = false;
            back3.Enabled = false;
            button4.Enabled = false;

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
    
