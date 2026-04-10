using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Flappy_bird;

namespace Flappy_bird
{
    public partial class PauseMenu : Form
    {
        private Form1 gameForm;

        public PauseMenu(Form1 form)
        {
            gameForm = form;
            InitializeComponent();
            this.Text = "Пауза";
            this.Size = new System.Drawing.Size(300, 200);

            Button resumeButton = new Button();
            resumeButton.Text = "Продовжити гру";
            resumeButton.Size = new System.Drawing.Size(130, 40);
            resumeButton.Location = new System.Drawing.Point(85, 40);
            resumeButton.Click += ResumeButton_Click;

            Button exitButton = new Button();
            exitButton.Text = "Вийти в меню";
            exitButton.Size = new System.Drawing.Size(130, 40);
            exitButton.Location = new System.Drawing.Point(85, 100);
            exitButton.Click += ExitButton_Click;

            this.Controls.Add(resumeButton);
            this.Controls.Add(exitButton);
        }

        private void ResumeButton_Click(object sender, EventArgs e)
        {
            gameForm.TogglePause(); 
            this.Close(); 
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            if(gameForm != null && !gameForm.IsDisposed) 
    {
                gameForm.Close();
            }

            using (MenuForm menuForm = new MenuForm())
            {
                menuForm.ShowDialog();
            }

            this.Close();
        }
        

    }

   
}
