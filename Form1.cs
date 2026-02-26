using System.Windows.Forms;

namespace Lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (maskedTextBox1.MaskCompleted == false)
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun!");
                label3.Text = "";
                maskedTextBox1.Focus();
            }
            else
            {
                label3.Text = "Telefon: " + maskedTextBox1.Text;
            }

            if (maskedTextBox2.MaskCompleted == false)
            {
                MessageBox.Show("Lütfen tüm alanlarý doldurun!");
                label4.Text = "";
                maskedTextBox2.Focus();
            }
            else
            {
                label4.Text = "Tarih: " + maskedTextBox2.Text;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(richTextBox1.Text);
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string adSoyad1, adSoyad2;
            adSoyad1 = "Bengi Özkaya";
            adSoyad2 = "Bengi \nÖzkaya";

            nameText.Text = adSoyad1;
            surnameText.Text = adSoyad2;

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            listBox1.Items.Add("Kiþisel Bilgiler");
            listBox1.Items.Add("Ad: " + txtName.Text);
            listBox1.Items.Add("TC: " + mTxtTC.Text);
            listBox1.Items.Add("Telefon: " + mTxtTelefon.Text);
            listBox1.Items.Add("Yaþ: " + txtYas.Text);

            if (radioButton1.Checked)
            {
                listBox1.Items.Add(radioButton1.Text);
            }
            else if (radioButton2.Checked)
            {
                listBox1.Items.Add(radioButton2.Text);
            }

            listBox1.Items.Add("");
            listBox1.Items.Add("Kiþisel Bilgiler 2");
            listBox1.Items.Add(comboBox1.Text);
            listBox1.Items.Add(textBox3.Text);

            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    listBox1.Items.Add(checkedListBox1.Items[i].ToString());
                }
            }

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            const double pi = 3.14;
            double r, alan, cevre;
            r = Convert.ToDouble(textBox1.Text);
            
            cevre = 2 * pi * r;
            alan = pi * r * r;

            cevre = Math.Round(cevre, 3);
            alan = Math.Round(alan, 3);

            textBox2.Text = cevre.ToString();
            textBox4.Text = alan.ToString();
        }
    }
}
