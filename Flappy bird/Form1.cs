using System;
using System.Drawing;
using System.Windows.Forms;

namespace Flappy_bird
{
    public partial class Form1 : Form
    {
    private const int GROUND_LEVEL = 600;
private const float JUMP_STRENGTH = -0.170f;
        player bird;
        TheWall wall1;
        TheWall wall2;
        Timer timer1;
        float gravity;
        private Label scoreLabel;
        private float speedMultiplier = 0.005f;
        private bool isPaused = false; 
        private PauseMenu currentPauseMenu = null;
        public Form1()
        {
            InitializeComponent();

            scoreLabel = new Label();
            scoreLabel.Text = "Score: 0";
            scoreLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            scoreLabel.Location = new Point(this.ClientSize.Width - scoreLabel.Width - 20, 10);
            scoreLabel.AutoSize = true;
            scoreLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            scoreLabel.ForeColor = Color.DarkRed;
            this.Controls.Add(scoreLabel);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            timer1 = new Timer();
            timer1.Interval = 10;
            timer1.Tick += new EventHandler(update);
            timer1.Start();

            Init(); 

            Invalidate();

            Button pauseButton = new Button();
            pauseButton.Text = "Пауза";
            pauseButton.Size = new System.Drawing.Size(100, 50);
            pauseButton.Location = new System.Drawing.Point(10, 10);
            pauseButton.BackColor = Color.LightYellow;
            pauseButton.Font = new Font("Arial", 10, FontStyle.Bold);
            pauseButton.Click += (sender, e) => TogglePause();

            this.Controls.Add(pauseButton);
            this.Refresh();
            this.Resize += new EventHandler(Form1_Resize);
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
         
            scoreLabel.Location = new Point(this.ClientSize.Width - scoreLabel.Width - 20, 10);
        }

        public void Init()
        {

            speedMultiplier = 0.005f;

            bird = new player(200, 200);
            bird.score = 0;
            scoreLabel.Text = "Score: " + bird.score;

            bird.isAlive = true;

            wall1 = new TheWall(500, -200, true);
            wall2 = new TheWall(500, 300);

            gravity = 0;
            timer1.Start();
        }

        private void update(object sender, EventArgs e)
        {
            if (bird.y > GROUND_LEVEL || Collide(bird, wall1) || Collide(bird, wall2))
            {
                bird.isAlive = false;
                timer1.Stop();
               
                Init();
            }

            if (bird.gravityValue < 0.1f)
                bird.gravityValue += 0.006f;
            gravity += bird.gravityValue;
            bird.y += gravity;

            if (bird.isAlive)
            {
                MoveWalls();
            }
            scoreLabel.Text = "Score: " + bird.score + " | Speed: " + speedMultiplier.ToString("F3");
            Invalidate();
        }

        private void CreateNewWall()
        {
            if (wall1.x < bird.x - 100)
            {
                Random random = new Random();
                int y1 = random.Next(-250, 0);

                wall1 = new TheWall(500, y1, true);
                wall2 = new TheWall(500, y1 + 500);

                bird.score++;
                scoreLabel.Text = "Score: " + bird.score;

                if (bird.score >= 5 && bird.score % 5 == 0)
                {
                    speedMultiplier += 0.25f;
                    Console.WriteLine("Швидкість змінилася! Нова speedMultiplier: " + speedMultiplier);
                }
            }
        }

        private void MoveWalls()
        {
            wall1.x -= (int)(3 + 2 * speedMultiplier);
            wall2.x -= (int)(3 + 2 * speedMultiplier);
            CreateNewWall();
        }

        private bool Collide(player bird, TheWall wall)
        {
            Rectangle birdRect = new Rectangle((int)bird.x, (int)bird.y, bird.size, bird.size);
            Rectangle wallRect = new Rectangle(wall.x, wall.y, wall.sizeX, wall.sizeY);
            return birdRect.IntersectsWith(wallRect);
        }

        public void TogglePause()
        {
            if (!isPaused && currentPauseMenu == null)
            {
                isPaused = true; 
                timer1.Stop(); 

                currentPauseMenu = new PauseMenu(this); 
                currentPauseMenu.ShowDialog(); 

                if (isPaused)
                {
                    timer1.Start();
                    isPaused = false;
                }
                currentPauseMenu = null; 
            }
            
            else if (isPaused && currentPauseMenu != null)
            {
                isPaused = false; 
                timer1.Start(); 
                
            }
         
        }

        private void OnPaint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.DrawImage(bird.birdImg, bird.x, bird.y, bird.size, bird.size);
            graphics.DrawImage(wall1.wallImg, wall1.x, wall1.y, wall1.sizeX, wall1.sizeY);
            graphics.DrawImage(wall2.wallImg, wall2.x, wall2.y, wall2.sizeX, wall2.sizeY);
        }

        private void JumpButton_Click(object sender, EventArgs e)
        {
            if (bird.isAlive)
            {
                gravity = 0;
                bird.gravityValue = JUMP_STRENGTH;
            }
        }
    }
}

