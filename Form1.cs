using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace spaceShooter
{
    public partial class Form1 : Form
    {
        bool goLeft, goRight, shooting, isGameOver;
        int score;
        int playerSpeed = 12;
        int enemySpeed;
        int bulletSpeed;
        Random rnd = new Random();

        List<Point> stars = new List<Point>();
        int starSpeed = 4;
        int numStars = 100;

        int playerHP = 100;
        List<PictureBox> enemyBullets = new List<PictureBox>();
        int enemyBulletSpeed = 8;

        public Form1()
        {
            InitializeComponent();
            this.BackColor = Color.Black;
            this.DoubleBuffered = true; // prevent flickering
            resetGame();
            CreateStars();
        }

        private void CreateStars()
        {
            stars.Clear();
            for (int i = 0; i < numStars; i++)
            {
                stars.Add(new Point(rnd.Next(0, this.ClientSize.Width), rnd.Next(0, this.ClientSize.Height)));
            }
        }

        private void MoveStars()
        {
            for (int i = 0; i < stars.Count; i++)
            {
                stars[i] = new Point(stars[i].X, stars[i].Y + starSpeed);
                if (stars[i].Y > this.ClientSize.Height)
                {
                    stars[i] = new Point(rnd.Next(0, this.ClientSize.Width), 0);
                }
            }
        }

        private void ShootEnemyBullet(PictureBox enemy)
        {
            if (rnd.Next(0, 100) < 3) // ~3% chance every frame
            {
                PictureBox bullet = new PictureBox();
                bullet.Size = new Size(5, 20);
                bullet.BackColor = Color.Red;
                bullet.Left = enemy.Left + enemy.Width / 2 - 2;
                bullet.Top = enemy.Top + enemy.Height;
                this.Controls.Add(bullet);
                enemyBullets.Add(bullet);
                bullet.BringToFront();
            }
        }

        private void mainGameTimerEvent(object sender, EventArgs e)
        {
            MoveStars();
            this.Invalidate(); // repaint form

            txtScore.Text = score.ToString();

            enemyOne.Top += enemySpeed;
            enemyTwo.Top += enemySpeed;
            enemyThree.Top += enemySpeed;

            ShootEnemyBullet(enemyOne);
            ShootEnemyBullet(enemyTwo);
            ShootEnemyBullet(enemyThree);

            // If enemy passes screen, reset their position (NOT game over)
            if (enemyOne.Top > 710)
            {
                enemyOne.Top = -rnd.Next(300, 800);
                enemyOne.Left = rnd.Next(20, 600);
            }
            if (enemyTwo.Top > 710)
            {
                enemyTwo.Top = -rnd.Next(500, 900);
                enemyTwo.Left = rnd.Next(20, 600);
            }
            if (enemyThree.Top > 710)
            {
                enemyThree.Top = -rnd.Next(700, 1200);
                enemyThree.Left = rnd.Next(20, 600);
            }

            if (goLeft && player.Left > 0)
            {
                player.Left -= playerSpeed;
            }
            if (goRight && player.Left < 688)
            {
                player.Left += playerSpeed;
            }

            if (shooting)
            {
                bulletSpeed = 20;
                bullet.Top -= bulletSpeed;
            }
            else
            {
                bullet.Left = -300;
                bulletSpeed = 0;
            }

            if (bullet.Top < -30)
            {
                shooting = false;
            }

            if (bullet.Bounds.IntersectsWith(enemyOne.Bounds))
            {
                score += 1;
                enemyOne.Top = -450;
                enemyOne.Left = rnd.Next(20, 600);
                shooting = false;
            }
            if (bullet.Bounds.IntersectsWith(enemyTwo.Bounds))
            {
                score += 1;
                enemyTwo.Top = -650;
                enemyTwo.Left = rnd.Next(20, 600);
                shooting = false;
            }
            if (bullet.Bounds.IntersectsWith(enemyThree.Bounds))
            {
                score += 1;
                enemyThree.Top = -750;
                enemyThree.Left = rnd.Next(20, 600);
                shooting = false;
            }

            // ✅ Increase enemy and bullet speed at the same time
            if (score == 5)
            {
                enemySpeed = 10;
                enemyBulletSpeed = 12;
            }
            if (score == 10)
            {
                enemySpeed = 15;
                enemyBulletSpeed = 18;
            }
            if (score == 20)
            {
                enemySpeed = 20;
                enemyBulletSpeed = 25;
            }

            // Move enemy bullets
            for (int i = enemyBullets.Count - 1; i >= 0; i--)
            {
                enemyBullets[i].Top += enemyBulletSpeed;

                if (enemyBullets[i].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(enemyBullets[i]);
                    enemyBullets.RemoveAt(i);
                }
                else if (enemyBullets[i].Bounds.IntersectsWith(player.Bounds))
                {
                    playerHP -= 10;
                    this.Controls.Remove(enemyBullets[i]);
                    enemyBullets.RemoveAt(i);
                    CheckPlayerHealth();
                }
            }

            // Check collision with enemies
            if (player.Bounds.IntersectsWith(enemyOne.Bounds) ||
                player.Bounds.IntersectsWith(enemyTwo.Bounds) ||
                player.Bounds.IntersectsWith(enemyThree.Bounds))
            {
                playerHP -= 20;
                CheckPlayerHealth();
            }
        }



        private void CheckPlayerHealth()
        {
            if (playerHP <= 0)
            {
                gameOver();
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
            if (e.KeyCode == Keys.Space && shooting == false)
            {
                shooting = true;

                bullet.Top = player.Top - 30;
                bullet.Left = player.Left + (player.Width / 2);
            }
            if (e.KeyCode == Keys.Enter && isGameOver == true)
            {
                resetGame();
            }
        }

        private void resetGame()
        {
            gameTimer.Start();
            enemySpeed = 6;

            enemyOne.Left = rnd.Next(20, 600);
            enemyTwo.Left = rnd.Next(20, 600);
            enemyThree.Left = rnd.Next(20, 600);

            enemyOne.Top = rnd.Next(0, 200) * -1;
            enemyTwo.Top = rnd.Next(0, 500) * -1;
            enemyThree.Top = rnd.Next(0, 900) * -1;

            score = 0;
            bulletSpeed = 0;
            bullet.Left = -300;
            shooting = false;

            txtScore.Text = score.ToString();
            isGameOver = false;

            playerHP = 100;
            foreach (var b in enemyBullets)
            {
                this.Controls.Remove(b);
            }
            enemyBullets.Clear();

            CreateStars();
        }

        private void gameOver()
        {
            isGameOver = true;
            gameTimer.Stop();
            txtScore.Text += Environment.NewLine + "Game Over!!" + Environment.NewLine + "Press Enter to try again.";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Draw stars
            foreach (var star in stars)
            {
                e.Graphics.FillEllipse(Brushes.White, star.X, star.Y, 2, 2);
            }

            // Draw health bar
            int barWidth = 200;
            int barHeight = 20;
            int currentWidth = (int)(barWidth * playerHP / 100.0);

            e.Graphics.FillRectangle(Brushes.Gray, 10, 10, barWidth, barHeight);
            e.Graphics.FillRectangle(Brushes.Green, 10, 10, currentWidth, barHeight);
            e.Graphics.DrawRectangle(Pens.White, 10, 10, barWidth, barHeight);
        }
    }
}
