using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Data;

namespace UniversityEventVolunteerManagement
{
    public partial class OrganizerForm : Form
    {
        public OrganizerForm()
        {
            InitializeComponent();
        }

        private void OrganizerForm_Load(object sender, EventArgs e)
        {
            LoadTrackingData();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {

        }

        private void btnAssign_Click(object sender, EventArgs e)
        {
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    
                    string query = "UPDATE Tasks SET VolunteerID = @vId WHERE TaskID = @tId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@vId", txtVolunteerId.Text);
                        cmd.Parameters.AddWithValue("@tId", txtAssignTaskId.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Task {txtAssignTaskId.Text} assigned to Volunteer {txtVolunteerId.Text}!");

                            
                            LoadTrackingData();

                          
                            txtVolunteerId.Clear();
                            txtAssignTaskId.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Task ID not found in database.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                   
                    string query = "INSERT INTO Tasks (taskcode, Description, DueDate, Priority, [Status]) VALUES (@cod, @desc, @date, @priority, 'Pending')";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@cod", txtTaskId.Text);
                        cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                        cmd.Parameters.AddWithValue("@date", txtDueDate.Text);
                        cmd.Parameters.AddWithValue("@priority", txtPriority.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Task successfully saved to SQL Database!", "Success");

                        
                        LoadTrackingData();

                        
                        txtTaskId.Clear();
                        txtDescription.Clear();
                        txtDueDate.Clear();
                        txtPriority.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {

        }

        private void LoadTrackingData()
        {
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                   
                    string query = "SELECT TaskID AS [Task ID], VolunteerID AS [Assigned To], [Status] FROM Tasks";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    
                    guna2DataGridView2.Columns.Clear();

                    guna2DataGridView2.DataSource = dt;
                    guna2DataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnOrganizerLogout_Click(object sender, EventArgs e)
        {
            
            DialogResult confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                
                LoginForm login = new LoginForm();

                
                login.Show();
                this.Close(); 
            }
        }
    }
}
