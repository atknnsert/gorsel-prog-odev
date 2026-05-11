using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace görsel_prog_ödev
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                listBox1.Items.Add(checkBox1.Text);
            }
            else
            {
                listBox1.Items.Remove(checkBox1.Text);
            }
            label2.Text = "Toplam Hobi: " + listBox1.Items.Count;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                listBox1.Items.Add(checkBox2.Text);
            }
            else
            {
                listBox1.Items.Remove(checkBox2.Text);
            }
            label2.Text = "Toplam Hobi: " + listBox1.Items.Count;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {
                listBox1.Items.Add(checkBox3.Text);
            }
            else
            {
                listBox1.Items.Remove(checkBox3.Text);
            }
            label2.Text = "Toplam Hobi: " + listBox1.Items.Count;
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                listBox1.Items.Add(checkBox4.Text);
            }
            else
            {
                listBox1.Items.Remove(checkBox4.Text);
            }
            label2.Text = "Toplam Hobi: " + listBox1.Items.Count;
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                listBox1.Items.Add(checkBox5.Text);
            }
            else
            {
                listBox1.Items.Remove(checkBox5.Text);
            }
            label2.Text = "Toplam Hobi: " + listBox1.Items.Count;
        }
    }
}
