using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlyinBirdGame
{
    public class Form1 : Form
    {
        Timer gameTimer = new Timer();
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
        int backgroundOffset = 0;
        int buildingWidth = 80;

        // Patlama kontrolü
        bool showExplosion = false;
        int explosionFrame = 0;

        public Form1()
        {
            this.KeyPreview = true;
            this.ClientSize = new Size(500, 700);
            this.Text = "FlyinBirdGame";
            this.DoubleBuffered = true;

            birdRect = new Rectangle(100, this.ClientSize.Height / 2, 30, 30);

            pipeTop.Size = new Size(60, rnd.Next(150, 300));
            pipeTop.BackColor = Color.Green;
            pipeTop.Top = 0;
            pipeTop.Left = this.ClientSize.Width;
            this.Controls.Add(pipeTop);

            pipeBottom.Size = new Size(60, this.ClientSize.Height - pipeTop.Height - pipeGap);
            pipeBottom.BackColor = Color.Green;
            pipeBottom.Top = pipeTop.Height + pipeGap;
            pipeBottom.Left = this.ClientSize.Width;
            this.Controls.Add(pipeBottom);

            scoreLabel.Text = "Score: 0";
            scoreLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            scoreLabel.ForeColor = Color.Black;
            scoreLabel.BackColor = Color.Transparent;
            scoreLabel.Top = 10;
            scoreLabel.Left = 10;
            scoreLabel.AutoSize = true;
            this.Controls.Add(scoreLabel);

            highScoreLabel.Text = "High Score: 0";
            highScoreLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            highScoreLabel.ForeColor = Color.Black;
            highScoreLabel.BackColor = Color.Transparent;
            highScoreLabel.Top = 40;
            highScoreLabel.Left = 10;
            highScoreLabel.AutoSize = true;
            this.Controls.Add(highScoreLabel);

            levelLabel.Text = "Level: 1";
            levelLabel.Font = new Font("Arial", 14, FontStyle.Bold);
            levelLabel.ForeColor = Color.Black;
            levelLabel.BackColor = Color.Transparent;
            levelLabel.Top = 70;
            levelLabel.Left = 10;
            levelLabel.AutoSize = true;
            this.Controls.Add(levelLabel);

            gameTimer.Interval = 20;
            gameTimer.Tick += GameTick;
            gameTimer.Start();

            this.KeyDown += Form1_KeyDown;
            this.Paint += Form1_Paint;
        }

        private void GameTick(object sender, EventArgs e)
        {
            if (gameOver)
            {
                if (showExplosion)
                {
                    explosionFrame++;
                    if (explosionFrame > 20) showExplosion = false;
                }
                return;
            }

            birdRect.Y += gravity;
            pipeTop.Left -= pipeSpeed;
            pipeBottom.Left -= pipeSpeed;

            backgroundOffset -= 2;
            if (backgroundOffset <= -this.ClientSize.Width) backgroundOffset = 0;

            if (pipeTop.Right < 0)
            {
                int pipeHeight = rnd.Next(150, 300);
                pipeTop.Height = pipeHeight;
                pipeTop.Left = this.ClientSize.Width;

                pipeBottom.Height = this.ClientSize.Height - pipeHeight - pipeGap;
                pipeBottom.Top = pipeHeight + pipeGap;
                pipeBottom.Left = this.ClientSize.Width;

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
                birdRect.Bottom >= this.ClientSize.Height - 100) // Zemin kontrolü
            {
                GameOver();
            }

            this.Invalidate();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (gameOver) RestartGame();
                else birdRect.Y -= 50;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            g.Clear(Color.SkyBlue);

            g.FillRectangle(Brushes.Green, 0, h - 100, w, 100);

            for (int i = 0; i < w / buildingWidth + 2; i++)
            {
                int x = i * buildingWidth + backgroundOffset;
                int height = 120 + ((i * 37) % 140);

                Rectangle building = new Rectangle(x, h - 100 - height, buildingWidth - 10, height);
                g.FillRectangle(Brushes.LightGray, building);

                for (int px = building.X + 5; px < building.Right - 5; px += 15)
                {
                    for (int py = building.Y + 5; py < building.Bottom - 5; py += 20)
                    {
                        g.FillRectangle(Brushes.Yellow, px, py, 8, 10);
                    }
                }
            }

            for (int i = 0; i < 3; i++)
            {
                int cx = (i * 250 + (backgroundOffset / 2));
                while (cx < -300) cx += w + 300;
                int cy = 50 + i * 20;
                g.FillEllipse(Brushes.White, cx, cy, 100, 40);
                g.FillEllipse(Brushes.White, cx + 30, cy - 10, 80, 50);
            }

            // Kuş
            if (!gameOver || showExplosion)
            {
                g.FillEllipse(Brushes.Yellow, birdRect);
                g.FillEllipse(Brushes.Black, birdRect.X + birdRect.Width - 10, birdRect.Y + 5, 5, 5);
                g.FillPolygon(Brushes.Orange, new Point[] {
                    new Point(birdRect.Right, birdRect.Y + birdRect.Height / 2 - 5),
                    new Point(birdRect.Right + 10, birdRect.Y + birdRect.Height / 2),
                    new Point(birdRect.Right, birdRect.Y + birdRect.Height / 2 + 5)
                });
            }

            // Patlama efekti
            if (showExplosion)
            {
                g.FillEllipse(Brushes.Red, birdRect.X - explosionFrame, birdRect.Y - explosionFrame, birdRect.Width + explosionFrame * 2, birdRect.Height + explosionFrame * 2);
                g.FillEllipse(Brushes.Orange, birdRect.X - explosionFrame / 2, birdRect.Y - explosionFrame / 2, birdRect.Width + explosionFrame, birdRect.Height + explosionFrame);
            }

            g.FillRectangle(Brushes.Green, pipeTop.Bounds);
            g.FillRectangle(Brushes.Green, pipeBottom.Bounds);

            if (gameOver && !showExplosion)
            {
                g.DrawString("GAME OVER (SPACE ile yeniden başla)", new Font("Arial", 16, FontStyle.Bold), Brushes.Red, new PointF(50, h / 2 - 30));
            }
        }

        private void GameOver()
        {
            gameOver = true;
            showExplosion = true;
            explosionFrame = 0;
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
            showExplosion = false;

            birdRect.X = 100;
            birdRect.Y = this.ClientSize.Height / 2;
            birdRect.Width = 30;
            birdRect.Height = 30;

            scoreLabel.Text = "Score: 0";
            levelLabel.Text = "Level: 1";

            int ph = rnd.Next(150, 300);
            pipeTop.Height = ph;
            pipeTop.Left = this.ClientSize.Width;
            pipeBottom.Height = this.ClientSize.Height - ph - pipeGap;
            pipeBottom.Top = ph + pipeGap;
            pipeBottom.Left = this.ClientSize.Width;

            gameTimer.Start();
            this.Invalidate();
        }
    }
}
