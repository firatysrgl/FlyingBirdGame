using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlyingBirdGame
{
    public partial class Form1 : Form
    {
        System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer();
        Rectangle birdRect;
        PictureBox pipeTop = new PictureBox();
        PictureBox pipeBottom = new PictureBox();
        Label scoreLabel = new Label();
        Label highScoreLabel = new Label();
        Label levelLabel = new Label();

        int gravity = 5;
        int pipeSpeed = 5;
        int pipeGap = 200;
        int score = 0;
        int highScore = 0;
        int level = 1;
        bool gameOver = false;

        Random rnd = new Random();

        public Form1()
        {
            this.KeyPreview = true;
            this.Width = 500;
            this.Height = 700;
            this.Text = "Flyin Bird Game";
            this.BackColor = Color.SkyBlue;

            // Kuş
            birdRect = new Rectangle(100, this.Height / 2, 30, 30);

            // Üst boru
            pipeTop.Size = new Size(60, rnd.Next(150, 300));
            pipeTop.BackColor = Color.Green;
            pipeTop.Top = 0;
            pipeTop.Left = this.Width;
            this.Controls.Add(pipeTop);

            // Alt boru
            pipeBottom.Size = new Size(60, this.Height - pipeTop.Height - pipeGap);
            pipeBottom.BackColor = Color.Green;
            pipeBottom.Top = pipeTop.Height + pipeGap;
            pipeBottom.Left = this.Width;
            this.Controls.Add(pipeBottom);

            // Skor etiketi
            scoreLabel.Text = "Score: 0";
            scoreLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            scoreLabel.ForeColor = Color.Black;
            scoreLabel.BackColor = Color.Transparent;
            scoreLabel.Top = 10;
            scoreLabel.Left = 10;
            scoreLabel.AutoSize = true;
            this.Controls.Add(scoreLabel);

            // High Score etiketi
            highScoreLabel.Text = "High Score: 0";
            highScoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            highScoreLabel.ForeColor = Color.Black;
            highScoreLabel.BackColor = Color.Transparent;
            highScoreLabel.Top = 40;
            highScoreLabel.Left = 10;
            highScoreLabel.AutoSize = true;
            this.Controls.Add(highScoreLabel);

            // Level etiketi
            levelLabel.Text = "Level: 1";
            levelLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            levelLabel.ForeColor = Color.Black;
            levelLabel.BackColor = Color.Transparent;
            levelLabel.Top = 70;
            levelLabel.Left = 10;
            levelLabel.AutoSize = true;
            this.Controls.Add(levelLabel);

            // Timer
            gameTimer.Interval = 20;
            gameTimer.Tick += GameTick;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (gameOver) return;

            birdRect.Y += gravity;
            pipeTop.Left -= pipeSpeed;
            pipeBottom.Left -= pipeSpeed;

            if (pipeTop.Right < 0)
            {
                int pipeHeight = rnd.Next(150, 300);
                pipeTop.Height = pipeHeight;
                pipeTop.Left = this.Width;

                pipeBottom.Height = this.Height - pipeHeight - pipeGap;
                pipeBottom.Top = pipeHeight + pipeGap;
                pipeBottom.Left = this.Width;

                score += 10;
                scoreLabel.Text = $"Score: {score}";

                if (score > highScore)
                {
                    highScore = score;
                    highScoreLabel.Text = $"High Score: {highScore}";
                }

                level = (score / 100) + 1;
                levelLabel.Text = $"Level: {level}";
                pipeSpeed = 5 + level;
                pipeGap = Math.Max(100, 200 - (level * 10));
            }

            Rectangle birdBounds = new Rectangle(birdRect.X, birdRect.Y, birdRect.Width, birdRect.Height);
            if (birdBounds.IntersectsWith(pipeTop.Bounds) ||
                birdBounds.IntersectsWith(pipeBottom.Bounds) ||
                birdRect.Y < 0 ||
                birdRect.Bottom > this.Height)
            {
                GameOver();
            }

            this.Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (gameOver)
                {
                    RestartGame();
                }
                else
                {
                    birdRect.Y -= 50;
                }
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Brush birdBrush = Brushes.Red;
            int squareSize = 6;
            for (int i = 0; i < birdRect.Width; i += squareSize)
            {
                for (int j = 0; j < birdRect.Height; j += squareSize)
                {
                    g.FillRectangle(birdBrush, birdRect.X + i, birdRect.Y + j, squareSize, squareSize);
                }
            }
        }

        private void GameOver()
        {
            gameOver = true;
            gameTimer.Stop();
            levelLabel.Text += " - GAME OVER (Space ile yeniden başla)";
        }

        private void RestartGame()
        {
            score = 0;
            pipeSpeed = 5;
            pipeGap = 200;
            level = 1;
            gameOver = false;

            birdRect.X = 100;
            birdRect.Y = this.Height / 2;
            birdRect.Width = 30;
            birdRect.Height = 30;

            scoreLabel.Text = "Score: 0";
            levelLabel.Text = "Level: 1";

            pipeTop.Left = this.Width;
            pipeBottom.Left = this.Width;

            gameTimer.Start();
            this.Invalidate();
        }
    }
}
