using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Point_of_Sale
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string userid = txtUserID.Text;
            string password = txtPassword.Text;

            string apiUrl = "http://localhost:8080/api/Users/UserLogin?Userid="+userid+"&password="+password;

            //var loginData = new
            //{
            //    Username = userid,
            //    Password = password
            //};

            using (HttpClient client = new HttpClient())
            {

                var json = JsonConvert.SerializeObject(apiUrl);

                //var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();

                    MainForm obj = new MainForm();
                    obj.Show();
                    this.Hide();
                   
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
        }

        
    }
}

