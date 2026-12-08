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
    public partial class Form5 : Form
    {
        Form4 form4;
        public Form5(Form4 previousForm)
        {
            InitializeComponent();
            form4 = previousForm;
        }
        public void EnableButton()
        {
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    pictureBox1.Image = Variables.EvidenceImage[6];
                    break;

                case 1:
                    pictureBox1.Image = Variables.EvidenceImage[7];
                    break;

                case 2:
                    pictureBox1.Image = Variables.EvidenceImage[8];
                    break;

                case 3:
                    pictureBox1.Image = Variables.EvidenceImage[9];
                    break;

            }

            switch (comboBox2.SelectedIndex)
            {
                case 0:
                    pictureBox2.Image = Variables.EvidenceImage[0];
                    break;

                case 1:
                    pictureBox2.Image = Variables.EvidenceImage[1];
                    break;

                case 2:
                    pictureBox2.Image = Variables.EvidenceImage[2];
                    break;

                case 3:
                    pictureBox2.Image = Variables.EvidenceImage[3];
                    break;

                case 4:
                    pictureBox2.Image = Variables.EvidenceImage[4];
                    break;

                case 5:
                    pictureBox2.Image = Variables.EvidenceImage[5];
                    break;
            }

            switch (comboBox3.SelectedIndex)
            {
                case 0:
                    pictureBox3.Image = Variables.EvidenceImage[10];
                    break;

                case 1:
                    pictureBox3.Image = Variables.EvidenceImage[11];
                    break;

                case 2:
                    pictureBox3.Image = Variables.EvidenceImage[12];
                    break;

                case 3:
                    pictureBox3.Image = Variables.EvidenceImage[13];
                    break;

                case 4:
                    pictureBox3.Image = Variables.EvidenceImage[14];
                    break;

            }

            button1.Enabled = button1.Enabled = comboBox1.SelectedIndex != -1 && comboBox2.SelectedIndex != -1 && comboBox3.SelectedIndex != -1;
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

        private void button1_Click(object sender, EventArgs e)
        {
            //Hides Form4 and Form5
            form4.Hide();
            this.Hide();

            //Display Main Evidence
            Form8 form8 = new Form8();
            Form7 form7 = new Form7();
            Form6 form6 = new Form6();

            //Lose Version
            form8.pictureBox1.Image = Variables.EvidenceImage[Variables.RndMainEvidenceWeapon];
            form8.pictureBox2.Image = Variables.EvidenceImage[Variables.RndMainEvidenceSuspect];
            form8.pictureBox3.Image = Variables.EvidenceImage[Variables.RndMainEvidenceLocation];

            //Win if you're the suspect Version
            form7.pictureBox1.Image = Variables.EvidenceImage[Variables.RndMainEvidenceWeapon];
            form7.pictureBox2.Image = Variables.EvidenceImage[Variables.RndMainEvidenceSuspect];
            form7.pictureBox3.Image = Variables.EvidenceImage[Variables.RndMainEvidenceLocation];

            //Win Version
            form6.pictureBox1.Image = Variables.EvidenceImage[Variables.RndMainEvidenceWeapon];
            form6.pictureBox2.Image = Variables.EvidenceImage[Variables.RndMainEvidenceSuspect];
            form6.pictureBox3.Image = Variables.EvidenceImage[Variables.RndMainEvidenceLocation];

            //Results
            Form1 form1 = new Form1();
            //Lose
            if ((comboBox1.SelectedText != Variables.MainEvidenceWeapon) || 
                (comboBox2.SelectedText != Variables.MainEvidenceSuspect) || 
                (comboBox3.SelectedText != Variables.MainEvidenceLocation))
            {
                form8.Show();
                this.Hide();
            }

            //Win if you're the suspect
            else if ((form1.comboBox1.SelectedText == comboBox2.SelectedText) &&
                           (comboBox1.SelectedText == Variables.MainEvidenceWeapon) &&
                           (comboBox2.SelectedText == Variables.MainEvidenceSuspect) &&
                           (comboBox3.SelectedText == Variables.MainEvidenceLocation))
            {
                form7.Show();
                this.Hide();
            }

            //Win
            else if ((comboBox1.SelectedText == Variables.MainEvidenceWeapon) &&
                     (comboBox2.SelectedText == Variables.MainEvidenceSuspect) &&
                     (comboBox3.SelectedText == Variables.MainEvidenceLocation))
            {
                form6.Show();
                this.Hide();
            }

        }
    }
}
