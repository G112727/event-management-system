using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Software_Engineering1.DashboardForm;

namespace Software_Engineering1
{
    public partial class ShopForm : Form
    {
        public ShopForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DashboardForm dashboardForm = new DashboardForm();
            dashboardForm.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EventForm eventForm = new EventForm();
            eventForm.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            membershipForm membershipform = new membershipForm();
            membershipform.Show();
            this.Close();
        }

        private void label18_Click(object sender, EventArgs e)
        {
            LoggedInUser.Username = "Guest";
            LoggedInUser.IsLoggedIn = false;

            LoginForm form5 = new LoginForm();
            this.Hide();
            form5.Show();
        }

        private void label19_Click(object sender, EventArgs e)
        {
    
        }

        private void ShopForm_Load(object sender, EventArgs e)
        {
            label18.Text = $"{LoggedInUser.Username}";
            label19.Visible = LoggedInUser.IsLoggedIn;
        }
    }
}
