    using System.Drawing;
    using System.Windows.Forms;
    using System;

    namespace Flappy_bird
    {
        public partial class MenuForm : Form
        {
            public MenuForm()
            {
                InitializeComponent();
                this.Text = "Меню";
                this.Size = new System.Drawing.Size(500, 400);  
                this.BackColor = Color.LightBlue;
                Label titleLabel = new Label();
                titleLabel.Text = "Flappy Bird";
                titleLabel.Font = new Font("Arial", 20, FontStyle.Bold);
                titleLabel.Size = new Size(250, 50);
                titleLabel.Location = new Point(125, 20);  
                titleLabel.TextAlign = ContentAlignment.MiddleCenter;
                titleLabel.ForeColor = Color.DarkBlue; 

                Button playButton = new Button();
                playButton.Text = "Грати";
                playButton.Size = new System.Drawing.Size(180, 50);
                playButton.Location = new System.Drawing.Point(160, 120);
                playButton.BackColor = Color.LightGreen;
                playButton.Font = new Font("Arial", 12, FontStyle.Bold);
                playButton.Click += button1_Click;

                Button exitButton = new Button();
                exitButton.Text = "Вийти";
                exitButton.Size = new System.Drawing.Size(180, 50);
                exitButton.Location = new System.Drawing.Point(160, 200);
                exitButton.BackColor = Color.LightCoral;
                exitButton.Font = new Font("Arial", 12, FontStyle.Bold);
                exitButton.Click += button2_Click;

                this.Controls.Add(titleLabel);
                this.Controls.Add(playButton);
                this.Controls.Add(exitButton);
           
            }

            private void button1_Click(object sender, EventArgs e)
            {
                Form1 gameForm = new Form1();
                gameForm.Show();
                this.Hide();
            }

            private void button2_Click(object sender, EventArgs e)
            {
                Application.Exit();
            }

     
        }
    }
