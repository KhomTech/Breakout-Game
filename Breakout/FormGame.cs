using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System.Net.Http.Headers;

namespace Breakout
{
    public partial class FormGame : Form
    {
        private SoundPlayer _playerBounceSound = null;
        private SoundPlayer _hitblocksSound = null;
        private SoundPlayer _loseSound = null;
        private SoundPlayer _winSound = null;
        private SoundPlayer _loserSound = null;
        private SoundPlayer _buttonSound = null;

        private void balldeng()
        {
            _playerBounceSound.Play();
        }
        private void hitblocks()
        {
            _hitblocksSound.Play();
        }
        private void lose()
        {
            _loseSound.Play();
        }
        private void win()
        {
            _winSound.Play();
        }
        private void loser()
        {
            _loserSound.Play();
        }
        private void buttonSound()
        {
            _buttonSound.Play();
        }

        bool goLeft;
        bool goRight;
        bool isGameOver;

        int score;
        public static string highScore = "";
        int ballx;
        int bally;
        int playerSpeed;
        int life;

        Random rnd = new Random();
        PictureBox[] blockArray;
        public FormGame(string playerName)
        {
            InitializeComponent();
            PlaceBlocks();
            _playerBounceSound = new SoundPlayer(Properties.Resources.ballo);
            _hitblocksSound = new SoundPlayer(Properties.Resources.hitblocks);
            _loseSound = new SoundPlayer(Properties.Resources.lose);
            _winSound = new SoundPlayer(Properties.Resources.win);
            _loserSound = new SoundPlayer(Properties.Resources.loser);
            _buttonSound = new SoundPlayer(Properties.Resources.button);




        }

        private void setupGame()
        {
            isGameOver = false;
            score = 0;
            life = 3;
            ballx = 5;
            bally = 5;
            playerSpeed = 12;
            txtScore.Text = "Score: " + score;
            ball.Left = player.Left + (player.Width / 2) - (ball.Width / 2); ;
            ball.Top = 600;
            player.Left = 600;
            gameTImer.Stop();

        }
        private void gameOver()
        {
            isGameOver = true;
            gameTImer.Stop();
            txtScore.Text = "Score: " + score;
            highScore = Convert.ToString(score);
        }
        private void PlaceBlocks()

        {
            blockArray = new PictureBox[104];
            int a = 0;
            int top = 80;
            int left = 105;
            Color[] colorArray = { Color.DeepPink, Color.Red, Color.OrangeRed, Color.Yellow, Color.Green, Color.Blue, Color.Purple, Color.Cyan };

            for (int i = 0; i < blockArray.Length; i++)
            {
                blockArray[i] = new PictureBox();
                blockArray[i].Height = 30;
                blockArray[i].Width = 100;
                blockArray[i].Tag = "blocks";
                blockArray[i].BackColor = colorArray[i / 13];
                if (a == 13)
                {
                    top = top + 40;
                    left = 105;
                    a = 0;
                }
                if (a < 13)
                {
                    a++;
                    blockArray[i].Left = left;
                    blockArray[i].Top = top;
                    this.Controls.Add(blockArray[i]);
                    left = left + 106;
                }
            }
            setupGame();
        }
        private void removeBlocks()
        {
            foreach (PictureBox x in blockArray)
            {
                this.Controls.Remove(x);
            }
        }

        private void mainGameTimerEvent(object sender, EventArgs e)
        {

            txtScore.Text = "Score: " + score;
            txtLife.Text = "Life:" + life;
            
            
            if (goLeft == true && player.Left > 50)
            {
                player.Left -= playerSpeed;
            }
            if (goRight == true && player.Left < 1253)
            {
                player.Left += playerSpeed;
            }
            ball.Left += ballx;
            ball.Top += bally;
            if (ball.Left < 50 || ball.Left > 1498)
            {
                balldeng();
                ballx = -ballx;
            }
            if (ball.Top < 0)
            {
                balldeng();
                bally = -bally;
            }
            if (ball.Bounds.IntersectsWith(player.Bounds))
            {
                balldeng();
                ball.Top = 750;
                bally = rnd.Next(5, 12) * -1;
                if (ballx < 0)
                {
                    ballx = rnd.Next(5, 12) * -1;
                }
                else
                {
                    ballx = rnd.Next(5, 12);
                }
            }
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "blocks")
                {
                    if (ball.Bounds.IntersectsWith(x.Bounds))
                    {
                        hitblocks();
                        score += 1;
                        bally = -bally;
                        this.Controls.Remove(x);
                        
                    }
                    
                }
            }
            if (score == 104)
            {
                win();
                gameOver();
                labelWin.Text = "YOU WIN!!";
            }
            if (ball.Top > 800)
            {
                life--;
                txtLife.Text = "Life:" + life;
                gameTImer.Stop();
                lose();
                
                ball.Left = player.Left + (player.Width / 2) - (ball.Width / 2); ;
                ball.Top = 600; 
                if(life < 1)
                {
                    loser();
                    txtLife.Text = "life:0 ";
                    gameOver();
                    labelStart.Text = "   YOU LOSE TRY AGAIN";
                    
 
                }
            }

        }

        private void keyisup(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
            }
            if (e.KeyCode == Keys.Enter && isGameOver == true)
            {
                removeBlocks();
                PlaceBlocks();
            }
            if (e.KeyCode == Keys.Enter && life > 0)
            {
                gameTImer.Start();
            }
            if (e.KeyCode == Keys.Enter && isGameOver == false)
            {
                gameTImer.Start();
                labelStart.Text = "";
            }
            
        }

        private void keyisdown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
            }

        }

        private void toolStripButtonStop_Click(object sender, EventArgs e)
        {
            buttonSound();
            gameTImer.Stop();
        }

        private void toolStripButtonStart_Click(object sender, EventArgs e)
        {
            buttonSound();
            gameTImer.Start();
            labelStart.Text = "";
        }

        private void toolStripButtonMain_Click(object sender, EventArgs e)
        {
            buttonSound();
            highScore = Convert.ToString(score);
            FormMain gameFormz = new FormMain();
            gameFormz.Show();
            gameTImer.Stop();
            this.Hide();
        }

        private void FormGame_FormClosing(object sender, FormClosingEventArgs e)
        {
            buttonSound();
            highScore = Convert.ToString(score);
            Application.Exit();
        }
    }
}
