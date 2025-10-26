using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ortalama_bulma
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(textBox1.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int toplam = 0, ort, elemansayisi;
            elemansayisi = listBox1.Items.Count;
            label6.Text = elemansayisi.ToString();
            for (int i = 0; i < elemansayisi; i++)
            {
                toplam = toplam + Convert.ToInt32(listBox1.Items[i]);
            }
            label5.Text = toplam.ToString();

            ort = toplam / elemansayisi;
            label7.Text = ort.ToString();
        }
    }
}
