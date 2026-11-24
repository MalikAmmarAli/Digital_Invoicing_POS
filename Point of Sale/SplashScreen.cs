using System;
using System.Windows.Forms;

namespace Point_of_Sale
{
    public partial class SplashScreen : Form
    {
        Timer timer = new Timer();

        public SplashScreen()
        {
            InitializeComponent();
        }

        private void SplashScreen_Load(object sender, EventArgs e)
        {
            progressBar1.Value = 0;

            timer.Interval = 70; // speed
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            progressBar1.Value += 2;

            if (progressBar1.Value >= 100)
            {
                timer.Stop();

                this.Hide();
                Login login = new Login();
                login.Show();
            }
        }
    }
}