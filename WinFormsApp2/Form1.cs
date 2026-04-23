using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string textBox1 = "Admin";
            string textBox2 = "Admin213";

            if (textBox1 == "Admin" && textBox2 == "Admin213")
            {
                Form2 f = new Form2();
                f.Show();
                this.Hide();
            } else
            {
                MessageBox.Show("Inccorect Username And Password...");
            }
        }
    }
}
