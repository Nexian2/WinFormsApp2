using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void lblhitung_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text;
            int nilai1 = int.Parse(textBox2.Text);

            if (nilai1 < 0)
            {
                MessageBox.Show("Nilai tidak boleh negatif.");

            }
            else if (nilai1 >= 90)
            {
                MessageBox.Show("Grade: A");
            }
            else if (nilai1 >= 80)
            {
                MessageBox.Show("Grade: B");
            }
            else if (nilai1 >= 70)
            {
                MessageBox.Show("Grade: C");
            }
            else if (nilai1 >= 60)
            {
                MessageBox.Show("Grade: D");
            }
            else
            {
                MessageBox.Show("Grade: F");
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
             Form1 f = new Form1();
             f.Show();
             this.Hide();
        }
    }
}