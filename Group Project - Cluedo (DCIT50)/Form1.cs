using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Group_Project___Cluedo__DCIT50_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public void buttonenabler()
        {
            button1.Enabled = comboBox1.SelectedIndex != -1 && !string.IsNullOrWhiteSpace(textBox1.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Bot Character Selection
            Random rnd = new Random();
            int BotRndChar1, BotRndChar2, BotRndChar3;
            int[] BotCharacter = Enumerable.Range(0, 6).Where(x => x != comboBox1.SelectedIndex).OrderBy(x => rnd.Next()).ToArray();
            BotRndChar1 = BotCharacter[0];
            BotRndChar2 = BotCharacter[1];
            BotRndChar3 = BotCharacter[2];

            Form4 form4 = new Form4();
            form4.label15.Text = textBox1.Text;
            form4.label16.Text = "(" + comboBox1.SelectedItem.ToString() + ")";

            //Player Character Selection
            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 1:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 2:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 3:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 4:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;

                case 5:
                    form4.pictureBox7.Image = Variables.CharacterImage[comboBox1.SelectedIndex];
                    break;
            }

            //Bot Character Selection
            form4.pictureBox1.Image = Variables.CharacterImage[BotRndChar1];
            form4.label5.Text = Variables.CharacterName[BotRndChar1];
            form4.label2.Text = Variables.CharacterName[BotRndChar1];

            form4.pictureBox2.Image = Variables.CharacterImage[BotRndChar2];
            form4.label6.Text = Variables.CharacterName[BotRndChar2];
            form4.label3.Text = Variables.CharacterName[BotRndChar2];

            form4.pictureBox3.Image = Variables.CharacterImage[BotRndChar3];
            form4.label7.Text = Variables.CharacterName[BotRndChar3];
            form4.label4.Text = Variables.CharacterName[BotRndChar3];

            //Player Evidence Display
            form4.pictureBox6.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[0]];
            form4.label12.Text = Variables.PlayerEvidence1;

            form4.pictureBox5.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[1]];
            form4.label13.Text = Variables.PlayerEvidence2;

            form4.pictureBox4.Image = Variables.EvidenceImage[Variables.RndPlayerEvidence[2]];
            form4.label14.Text = Variables.PlayerEvidence3;

            //Player Starting Dialogue
            form4.textBox1.Text = textBox1.Text + ": (Its my first day on the job, I hope I can solve this case!)";
            form4.Show();

            //Randomize Intro
            int RndIntro;
            RndIntro = rnd.Next(2, 4);

            if (RndIntro == 2) {
                Form2 form2 = new Form2();
                form2.Show();
            }
            else if (RndIntro == 3) {
                Form3 form3 = new Form3();
                form3.Show();
            }

            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            buttonenabler();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonenabler();
        }
    }
}
