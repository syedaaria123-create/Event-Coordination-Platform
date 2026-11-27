using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace UniversityEventVolunteerManagement
{
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();

            txtOrgPassword.PasswordChar = '●';
            txtOrgPassword.ForeColor = Color.Black;
            btnOrganizerSuspend.Click += btnOrganizerSuspend_Click;
            btnVolunteerSuspend.Click += btnVolunteerSuspend_Click1;
            btnStudentSuspend.Click += btnStudentSuspend_Click;

        }

        private void guna2HtmlLabel9_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "INSERT INTO Organizers (FullName, Email, Phone, Password, Status) VALUES (@name, @email, @phone, @pass, 'Active')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@name", txtOrgName.Text);
                        cmd.Parameters.AddWithValue("@email", txtOrgEmail.Text);
                        cmd.Parameters.AddWithValue("@phone", txtOrgPhone.Text);
                        cmd.Parameters.AddWithValue("@pass", txtOrgPassword.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("New Organizer Registered Successfully!");


                        LoadOrganizerData();


                        txtOrgName.Clear();
                        txtOrgEmail.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Registration Error: " + ex.Message);
                }
            }
        }

        private void LoadVolunteerData()
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT VolunteerID, FullName, Email, Phone, Status FROM RegisteredVolunteers";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    dgvVolunteerAdmin.Columns.Clear();
                    dgvVolunteerAdmin.DataSource = dt;
                    dgvVolunteerAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvVolunteerAdmin.ReadOnly = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Volunteers: " + ex.Message);
                }
            }
        }

        private void btnSuspend_Click(object sender, EventArgs e)
        {

            string targetId = txtOrganizerId.Text;
            string targetEmail = txtOrgEmail.Text;
            string filePath = "Organizers.txt";

            if (string.IsNullOrWhiteSpace(targetId))
            {
                MessageBox.Show("Please enter an Organizer ID to suspend.");
                return;
            }

            try
            {
                if (File.Exists(filePath))
                {

                    List<string> lines = File.ReadAllLines(filePath).ToList();
                    List<string> updatedLines = new List<string>();
                    bool found = false;

                    foreach (string line in lines)
                    {

                        string[] parts = line.Split(',');

                        if (parts[0] == targetId)
                        {
                            found = true;

                            continue;
                        }
                        updatedLines.Add(line);
                    }

                    if (found)
                    {

                        File.WriteAllLines(filePath, updatedLines);
                        MessageBox.Show($"Organizer {targetId} has been suspended/removed from the system.");


                        txtOrganizerId.Clear();
                        txtOrgEmail.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Organizer ID not found in records.");
                    }
                }
                else
                {
                    MessageBox.Show("Database file not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtStudentSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void LoadOrganizerData()
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT OrgID, FullName, Email, Phone, Status FROM Organizers";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    dgvOrganizerAdmin.Columns.Clear();
                    dgvOrganizerAdmin.DataSource = dt;


                    dgvOrganizerAdmin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void LoadStudentDataAdmin()
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT StudentID, Name, Email, Phone, Status FROM Volunteers";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);


                    dgvStudentAdmin.AutoGenerateColumns = false;


                    dgvStudentAdmin.Columns[0].DataPropertyName = "StudentID";

                    dgvStudentAdmin.Columns[1].DataPropertyName = "Name";

                    dgvStudentAdmin.Columns[2].DataPropertyName = "Email";

                    dgvStudentAdmin.Columns[3].DataPropertyName = "Phone";

                    dgvStudentAdmin.Columns[4].DataPropertyName = "Status";





                    dgvStudentAdmin.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Admin Student Load Error: " + ex.Message);
                }
            }
        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
        {

            DialogResult confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {

                LoginForm login = new LoginForm();


                login.Show();
                this.Close();
            }
        }

        private void btnOrganizerSuspend_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "UPDATE Organizers SET Status = 'Suspended' WHERE OrgID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@id", txtOrganizerId.Text);

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Organizer Suspended Successfully.");

                            LoadOrganizerData();
                        }
                        else
                        {
                            MessageBox.Show("No organizer found with OrgID: " + txtOrganizerId.Text);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Update Error: " + ex.Message);
                }
            }
        }




        private void btnVolunteerSuspend_Click1(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE RegisteredVolunteers SET Status = 'Suspended' WHERE VolunteerID = @id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtVolunteerId.Text);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Volunteer Suspended.");
                        LoadVolunteerData();
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            }
        }

        private void btnStudentSuspend_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "UPDATE Volunteers SET Status = 'Suspended' WHERE StudentID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtStudentId.Text);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Student " + txtStudentId.Text + " suspended. Reason: " + txtStudentReason.Text);


                            LoadStudentDataAdmin();


                            txtStudentId.Clear();
                            txtStudentEmail.Clear();
                            txtStudentReason.Clear();
                        }
                        else
                        {
                            MessageBox.Show("No student found with that ID.");
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }

        private void btnOrganizerSearch_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Organizers WHERE FullName LIKE @search + '%'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@search", txtOrganizerSearch.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvOrganizerAdmin.DataSource = dt;
            }
        }

        private void btnVolunteerSearch_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM RegisteredVolunteers WHERE FullName LIKE @search + '%'";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@search", txtVolunteerSearch.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvVolunteerAdmin.DataSource = dt;
            }
        }

        private void btnStudentSearch_Click(object sender, EventArgs e)
        {
            string connectionString = @"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT StudentID, Name, Email, Phone, Status FROM Volunteers WHERE Name LIKE @search + '%'";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@search", txtStudentSearch.Text);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvStudentAdmin.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Search Error: " + ex.Message); }
            }
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            LoadOrganizerData();
            LoadVolunteerData();
            LoadStudentDataAdmin();
        }

        
    }
}
