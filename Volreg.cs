using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace UniversityEventVolunteerManagement
{
    public partial class Volreg : Form
    {
        public Volreg()
        {
            InitializeComponent();
        }

        private void lnklogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    
                    string query = "INSERT INTO RegisteredVolunteers (FullName, Email, Phone, Password, Status) VALUES (@name, @email, @phone, @pass, 'Active')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                       
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhoneNumber.Text);
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                        
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Registration Successful! Data saved to RegisteredVolunteers table.");

                       
                        txtFullName.Clear();
                        txtEmail.Clear();
                        txtPhoneNumber.Clear();
                        txtPassword.Clear();
                    }
                }
                catch (Exception ex)
                {
                    
                    MessageBox.Show("Registration Failed: " + ex.Message);
                }
            }
        }

    }
}
