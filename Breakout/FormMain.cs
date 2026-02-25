using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Breakout
{
    public partial class FormMain : Form
    {
        private SoundPlayer _buttonSound = null;
        public static string playerName = "";
        public FormMain()
        {
            InitializeComponent();
            _buttonSound = new SoundPlayer(Properties.Resources.button);
        }
        private void buttonSound()
        {
            _buttonSound.Play();
        }
        private void buttonExit_Click(object sender, EventArgs e)
        {
            buttonSound();
            Application.Exit();      
        }

        private void buttonTest_Click(object sender, EventArgs e)
        {
            buttonSound();
            FormTest gameFormz = new FormTest("", true);
            gameFormz.Show();
            this.Hide();
 
        }

        private void buttonGame_Click(object sender, EventArgs e)
        {
            buttonSound();
            playerName = Interaction.InputBox("Please enter your name:", "Enter Name", "");
            if (playerName != null && !string.IsNullOrWhiteSpace(playerName))
            {
                StartGame(playerName);
            }
            else
            {
                MessageBox.Show("Player enter a valid name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void StartGame(string playerName)
        {
            FormGame gameFormz = new FormGame(playerName);
            gameFormz.Show();
            this.Hide();
        }

        private void buttonLead_Click(object sender, EventArgs e)
        {
            buttonSound();
            FormLeaderboard gameFormz = new FormLeaderboard();
            gameFormz.Show();
            
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
