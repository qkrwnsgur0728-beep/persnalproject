using WinFormsApp1;

namespace WinFormsApp18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        

        private void iphone1_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
        }

        private void iphone2_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7();
            form7.Show();
        }

        private void iphone3_Click(object sender, EventArgs e)
        {
            Form8 form8 = new Form8();
            form8.Show();
        }

        private void ibuy1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void ibuy2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("재고가 없습니다");
        }

        private void ibuy3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("재고가 없습니다");
        }
    }
}
