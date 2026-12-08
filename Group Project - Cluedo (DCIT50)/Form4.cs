using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Group_Project___Cluedo__DCIT50_
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        public void EnableButton()
        {
            button1.Enabled = comboBox1.SelectedIndex != -1 && comboBox2.SelectedIndex != -1 && comboBox3.SelectedIndex != -1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5(this);
            form5.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButton();
        }
    }
}
