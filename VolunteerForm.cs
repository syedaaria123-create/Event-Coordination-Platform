using System;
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


namespace UniversityEventVolunteerManagement
{
    public partial class VolunteerForm : Form
    {
        public VolunteerForm()
        {
            InitializeComponent();
        }

        private void VolunteerForm_Load(object sender, EventArgs e)
        {

        }

       

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void LoadStudentListForVolunteer()
        {
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT StudentID, Name, Department, Semester, Phone, Email, Skills FROM Volunteers";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                   
                    dgvStudentListVolunteer.AutoGenerateColumns = false;

                    
                    dgvStudentListVolunteer.Columns[0].DataPropertyName = "StudentID";
                    dgvStudentListVolunteer.Columns[1].DataPropertyName = "Name";
                    dgvStudentListVolunteer.Columns[2].DataPropertyName = "Department";
                    dgvStudentListVolunteer.Columns[3].DataPropertyName = "Semester";
                    dgvStudentListVolunteer.Columns[4].DataPropertyName = "Phone";
                    dgvStudentListVolunteer.Columns[5].DataPropertyName = "Email";
                    dgvStudentListVolunteer.Columns[6].DataPropertyName = "Skills";

                   
                    dgvStudentListVolunteer.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Load Error: " + ex.Message); }
            }
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            string connectionString =@"Server=LAPTOP-BUR4AIH7\SQLEXPRESS;Database=AIUB_EventHub;Integrated Security=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    
                    string query = "INSERT INTO Volunteers (Name, Department, Semester, Phone, Email, Skills, Status) " +
                                   "VALUES (@name, @dept, @sem, @phone, @email, @skills, 'Active')";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtStudentName.Text);
                        cmd.Parameters.AddWithValue("@dept", txtDept.Text);
                        cmd.Parameters.AddWithValue("@sem", txtSemester.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@skills", txtSkills.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Student Added Successfully!");

                        
                        LoadStudentListForVolunteer();

                        dgvMyTasks.Columns["Action"].DefaultCellStyle.NullValue = "Update";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void ClearRegistrationForm()
        {
            txtStudentName.Clear();
            txtStudentID.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSemester.Clear();
            txtDept.Clear();
            txtSkills.Clear();
        }

        private void btnVolunteerLogout_Click(object sender, EventArgs e)
        {
            
            DialogResult confirm = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                
                LoginForm login = new LoginForm();

                
                login.Show();
                this.Close(); 
            }
        }

        private void dgvMyTasks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMyTasks.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                string connectionString = @"Server=(localdb)\MSSQLLocalDB; Database=AIUB_EventHub; Integrated Security=True;";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        var row = dgvMyTasks.Rows[e.RowIndex];

                        object taskId = row.Cells["colTaskID"].Value;
                        string desc = row.Cells["colDescription"].Value?.ToString() ?? "";
                        string due = row.Cells["colDueDate"].Value?.ToString() ?? DateTime.Now.ToShortDateString();
                        string priority = row.Cells["colpriority"].Value?.ToString() ?? "Normal";
                        string status = row.Cells["colStatus"].Value?.ToString() ?? "Pending";

                        string query;
                       
                        if (taskId == null || taskId == DBNull.Value || string.IsNullOrEmpty(taskId.ToString()))
                        {
                            query = "INSERT INTO dbo.Tasks (Description, DueDate, Priority, Status) VALUES (@desc, @due, @priority, @status)";
                        }
                        else
                        {
                            query = "UPDATE dbo.Tasks SET Description=@desc, DueDate=@due, Priority=@priority, Status=@status WHERE TaskID=@id";
                        }

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@desc", desc);
                            cmd.Parameters.AddWithValue("@due", due);
                            cmd.Parameters.AddWithValue("@priority", priority);
                            cmd.Parameters.AddWithValue("@status", status);
                            if (query.Contains("@id")) cmd.Parameters.AddWithValue("@id", taskId);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Work Saved Successfully!");

                           
                            LoadMyTasks();
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                }
            }
        }


        private void LoadMyTasks()
        {
            string connectionString = @"Server=(localdb)\MSSQLLocalDB; Database=AIUB_EventHub; Integrated Security=True;";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT TaskID, Description, DueDate, Priority, Status FROM dbo.Tasks";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvMyTasks.AutoGenerateColumns = false;
                    dgvMyTasks.DataSource = null;

                    
                    dgvMyTasks.Columns["colTaskID"].DataPropertyName = "TaskID";
                    dgvMyTasks.Columns["colDescription"].DataPropertyName = "Description";
                    dgvMyTasks.Columns["colDueDate"].DataPropertyName = "DueDate";
                    dgvMyTasks.Columns["colpriority"].DataPropertyName = "Priority";
                    dgvMyTasks.Columns["colStatus"].DataPropertyName = "Status";

                    dgvMyTasks.DataSource = dt;
                }
                catch (Exception ex) { MessageBox.Show("Load Error: " + ex.Message); }
            }
        }
    }
}
