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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp18
{
    

    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
           
        }

        public void UpdateData(string data)
        {
            string combo1Text = comboBox1.Text;
            string combo2Text = comboBox2.Text;
            string inputText = textBox2.Text;


            textBox2.Text = combo1Text + " " + combo2Text + " " + inputText;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();

            if (comboBox1.SelectedIndex == 0)
            {
                comboBox2.Items.Add("강릉시");
                comboBox2.Items.Add("고성군");
                comboBox2.Items.Add("동해시");
                comboBox2.Items.Add("삼척시");
                comboBox2.Items.Add("속초시");
                comboBox2.Items.Add("속초시");
                comboBox2.Items.Add("양구군");
                comboBox2.Items.Add("양양군");
                comboBox2.Items.Add("영월군");
                comboBox2.Items.Add("원주시");
                comboBox2.Items.Add("인제군");
                comboBox2.Items.Add("정선군");
                comboBox2.Items.Add("철원군");
                comboBox2.Items.Add("춘천시");
                comboBox2.Items.Add("태백시");
                comboBox2.Items.Add("평창군");
                comboBox2.Items.Add("홍천군");
                comboBox2.Items.Add("화천군");
                comboBox2.Items.Add("횡성군");
               
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                comboBox2.Items.Add("가평군");
                comboBox2.Items.Add("과천시");
                comboBox2.Items.Add("광명시");
                comboBox2.Items.Add("광주시");
                comboBox2.Items.Add("구리시");
                comboBox2.Items.Add("군포시");
                comboBox2.Items.Add("김포시");
                comboBox2.Items.Add("남양주시");
                comboBox2.Items.Add("동두천시");
                comboBox2.Items.Add("수원시");
                comboBox2.Items.Add("시흥시");
                comboBox2.Items.Add("안산시");
                comboBox2.Items.Add("안성시");
                comboBox2.Items.Add("안양시");
                comboBox2.Items.Add("양주시");
                comboBox2.Items.Add("양평군");
                comboBox2.Items.Add("여주시");
                comboBox2.Items.Add("연천군");
                comboBox2.Items.Add("오산시");
                comboBox2.Items.Add("용인시");
                comboBox2.Items.Add("의왕시");
                comboBox2.Items.Add("의정부시");
                comboBox2.Items.Add("이천시");
                comboBox2.Items.Add("파주시");
                comboBox2.Items.Add("평택시");
                comboBox2.Items.Add("포천시");
                comboBox2.Items.Add("하남시");
                comboBox2.Items.Add("화성시");
               
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                comboBox2.Items.Add("거제시");
                comboBox2.Items.Add("거창군");
                comboBox2.Items.Add("고성군");
                comboBox2.Items.Add("김해시");
                comboBox2.Items.Add("남해군");
                comboBox2.Items.Add("밀양시");
                comboBox2.Items.Add("사천시");
                comboBox2.Items.Add("산청군");
                comboBox2.Items.Add("양산시");
                comboBox2.Items.Add("의령군");
                comboBox2.Items.Add("진주시");
                comboBox2.Items.Add("창녕군");
                comboBox2.Items.Add("창원시");
                comboBox2.Items.Add("통영시");
                comboBox2.Items.Add("하동군");
                comboBox2.Items.Add("함안군");
                comboBox2.Items.Add("함양군");
                comboBox2.Items.Add("합천군");
               
            }
            else if (comboBox1.SelectedIndex == 3)
            {
                comboBox2.Items.Add("경산시");
                comboBox2.Items.Add("경주시");
                comboBox2.Items.Add("고령군");
                comboBox2.Items.Add("구미시");
                comboBox2.Items.Add("김천시");
                comboBox2.Items.Add("문경시");
                comboBox2.Items.Add("봉화군");
                comboBox2.Items.Add("상주시");
                comboBox2.Items.Add("성주군");
                comboBox2.Items.Add("안동시");
                comboBox2.Items.Add("영덕군");
                comboBox2.Items.Add("영양군");
                comboBox2.Items.Add("영주시");
                comboBox2.Items.Add("영천시");
                comboBox2.Items.Add("예천군");
                comboBox2.Items.Add("울릉군");
                comboBox2.Items.Add("울진군");
                comboBox2.Items.Add("의성군");
                comboBox2.Items.Add("청도군");
                comboBox2.Items.Add("청송군");
                comboBox2.Items.Add("칠곡군");

            }
            else if (comboBox1.SelectedIndex == 4)
            {
                comboBox2.Items.Add("강남구");
                comboBox2.Items.Add("강동구");
                comboBox2.Items.Add("강북구");
                comboBox2.Items.Add("강서구");
                comboBox2.Items.Add("관악구");
                comboBox2.Items.Add("광진구");
                comboBox2.Items.Add("구로구");
                comboBox2.Items.Add("금천구");
                comboBox2.Items.Add("노원구");
                comboBox2.Items.Add("동대문구");
                comboBox2.Items.Add("동작구");
                comboBox2.Items.Add("마포구");
                comboBox2.Items.Add("망원구");
                comboBox2.Items.Add("서대문구");
                comboBox2.Items.Add("서초구");
                comboBox2.Items.Add("성동구");
                comboBox2.Items.Add("성북구");
                comboBox2.Items.Add("송파구");
                comboBox2.Items.Add("양천구");
                comboBox2.Items.Add("영등포구");
                comboBox2.Items.Add("용산구");
                comboBox2.Items.Add("은평구");
                comboBox2.Items.Add("종로구");
                comboBox2.Items.Add("중구");
                comboBox2.Items.Add("중랑구");
                
            }
            else if (comboBox1.SelectedIndex == 4)
            {
                comboBox2.Items.Add("강진군");
                comboBox2.Items.Add("곡성군");
                comboBox2.Items.Add("고흥군");
                comboBox2.Items.Add("광양시");
                comboBox2.Items.Add("구례군");
                comboBox2.Items.Add("나주시");
                comboBox2.Items.Add("담양군");
                comboBox2.Items.Add("목포시");
                comboBox2.Items.Add("무안군");
                comboBox2.Items.Add("보성군");
                comboBox2.Items.Add("순천시");
                comboBox2.Items.Add("신안군");
                comboBox2.Items.Add("완도군");
                comboBox2.Items.Add("여수시");
                comboBox2.Items.Add("영광군");
                comboBox2.Items.Add("영암군");
                comboBox2.Items.Add("장성군");
                comboBox2.Items.Add("장흥군");
                comboBox2.Items.Add("진도군");
                comboBox2.Items.Add("함평군");
                comboBox2.Items.Add("해남군");
                comboBox2.Items.Add("화순군");
               

            }
            else if (comboBox1.SelectedIndex == 5)
            {
                comboBox2.Items.Add("고창군");
                comboBox2.Items.Add("군산시");
                comboBox2.Items.Add("김제시");
                comboBox2.Items.Add("남원시");
                comboBox2.Items.Add("부안군");
                comboBox2.Items.Add("순창군");
                comboBox2.Items.Add("익산시");
                comboBox2.Items.Add("임실군");
                comboBox2.Items.Add("전주시 덕진구");
                comboBox2.Items.Add("전주시 완산구");
                comboBox2.Items.Add("정읍시");
                comboBox2.Items.Add("장수군");
                comboBox2.Items.Add("진안군");
                comboBox2.Items.Add("무주군");
                comboBox2.Items.Add("완주군");
                comboBox2.Items.Add("임실군");
               

            }
            else if (comboBox1.SelectedIndex == 6)
            {
                comboBox2.Items.Add("계룡시");
                comboBox2.Items.Add("공주시");
                comboBox2.Items.Add("금산군");
                comboBox2.Items.Add("논산시");
                comboBox2.Items.Add("당진시");
                comboBox2.Items.Add("보령시");
                comboBox2.Items.Add("부여군");
                comboBox2.Items.Add("서산시");
                comboBox2.Items.Add("서천군");
                comboBox2.Items.Add("천안시 동남구");
                comboBox2.Items.Add("천안시 서북구");
                comboBox2.Items.Add("청양군");
                comboBox2.Items.Add("아산시");
                comboBox2.Items.Add("예산군");
                comboBox2.Items.Add("홍성군");
                comboBox2.Items.Add("태안군");

            }
            else if (comboBox1.SelectedIndex == 7)
            {
                comboBox2.Items.Add("괴산군");
                comboBox2.Items.Add("단양군");
                comboBox2.Items.Add("보은군");
                comboBox2.Items.Add("청주시 상당구");
                comboBox2.Items.Add("청주시 서원구");
                comboBox2.Items.Add("청주시 청원구");
                comboBox2.Items.Add("청주시 흥덕구");
                comboBox2.Items.Add("충주시");
                comboBox2.Items.Add("증평군");
                comboBox2.Items.Add("진천군");
                comboBox2.Items.Add("제천시");
                comboBox2.Items.Add("옥천군");
                comboBox2.Items.Add("영동군");
                comboBox2.Items.Add("음성군");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string a1 = comboBox1.Text;
            string a2 = comboBox2.Text;
            string inputText = textBox2.Text;
            textBox3.Text = a1 + a2 + inputText;




        }

        private void cbPay_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbPayInfo.Items.Clear();

            if (cbPay.SelectedIndex == 0)

            {
                lbPayInfo.Items.Add("일시불");
                lbPayInfo.Items.Add("3개월 할부");
                lbPayInfo.Items.Add("6개월 할부");
                lbPayInfo.Items.Add("9개월 할부");
                lbPayInfo.Items.Add("12개월 할부");
            }
            else if (cbPay.SelectedIndex == 1)
            {
                lbPayInfo.Items.Add("일시불");
                lbPayInfo.Items.Add("3개월 할부");
                lbPayInfo.Items.Add("6개월 할부");
                lbPayInfo.Items.Add("9개월 할부");
                lbPayInfo.Items.Add("12개월 할부");

            }

        }

        private void nyPay_Click(object sender, EventArgs e)
        {
           
            string dd = textBox3.Text;
            if (cbPay.Text == "" || lbPayInfo.Text == "")
            {
                MessageBox.Show("결제방법 및 정보를 다시 확인해 주세요");
                return;

            }
            string str = cbPay.Text + "(으)로 " + lbPayInfo.Text + "결제방법을" + "\n선택하셨습니다.";
            MessageBox.Show(str);
            MessageBox.Show("결제 되었습니다");
            MessageBox.Show("배송주소는 " + dd + "입니다");
            Close();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            
            



        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string dd = textBox3.Text;
        }
    }
}

