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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

       

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("재고가 없습니다");
        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            Form9 form9 = new Form9();
            form9.Show();
            this.Close();
        }
    }
}
