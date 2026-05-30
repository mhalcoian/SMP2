using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SMP2
{
    public partial class Form1 : Form
    {
        private readonly string _connString = @"Data Source=MHALCO-IAN\SQLEXPRESS;Initial Catalog=SMP2;Integrated Security=True;TrustServerCertificate=True";
        private SqlConnection _conn;

        public Form1()
        {
            InitializeComponent();
            _conn = new SqlConnection(_connString);
            LoadStudentData();
        }

        private string GenerateId()
        {
            _conn.Open();

            string queryId = @"SELECT IDENT_CURRENT('Student') + 1";

            using (SqlCommand cmd = new SqlCommand(queryId, _conn))
            {
                int currentId = Convert.ToInt32(cmd.ExecuteScalar());
                _conn.Close();
                return $"ST-{currentId:D3}";
            }
        }

        private void ResetFields()
        {
            lblId.Text = GenerateId();
            txtName.Text = string.Empty;
            dtpDob.Value = DateTime.Now;
            lblAge.Text = "0";
        }

        private void LoadStudentData()
        {
            _conn.Open();

            string querySelect = @"SELECT student_id, name, dob, age
                                FROM Student";

            using (SqlCommand cmd = new SqlCommand(querySelect, _conn))
            {
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudent.DataSource = dt;
                    _conn.Close();
                    ResetFields();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _conn.Open();

            int newId = 1;
            string queryAdd = @"INSERT INTO Student (name, dob, age)
                                VALUES (@name, @dob, @age)
                                SELECT SCOPE_IDENTITY()";
            using (SqlCommand cmd = new SqlCommand(queryAdd, _conn))
            {
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDob.Value);
                cmd.Parameters.AddWithValue("@age", int.Parse(lblAge.Text));

                newId = Convert.ToInt32(cmd.ExecuteScalar());
            }

            string student_id = $"ST-{newId:D3}";
            string queryUpdate = @"UPDATE Student SET student_id = @student_id
                                WHERE id = @id";
            using (SqlCommand cmd = new SqlCommand(queryUpdate, _conn))
            {
                cmd.Parameters.AddWithValue("@student_id", student_id);
                cmd.Parameters.AddWithValue("@id", newId);

                cmd.ExecuteNonQuery();
                _conn.Close();
                if (MessageBox.Show($"Student with {student_id} added successfully.") == DialogResult.OK)
                    LoadStudentData();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _conn.Open();

            string queryUpdate = @"UPDATE Student SET name = @name,
                                dob = @dob, age = @age
                                WHERE student_id = @student_id";
            using (SqlCommand cmd = new SqlCommand(queryUpdate, _conn))
            {
                cmd.Parameters.AddWithValue("@student_id", lblId.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dob", dtpDob.Value);
                cmd.Parameters.AddWithValue("@age", int.Parse(lblAge.Text));

                cmd.ExecuteNonQuery();
                _conn.Close();
                if (MessageBox.Show($"Student with {lblId.Text} updated successfully.") == DialogResult.OK)
                    LoadStudentData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            _conn.Open();

            string queryDelete = @"DELETE FROM Student
                                WHERE student_id = @student_id";
            using (SqlCommand cmd = new SqlCommand(queryDelete, _conn))
            {
                cmd.Parameters.AddWithValue("@student_id", lblId.Text);

                cmd.ExecuteNonQuery();
                _conn.Close();
                if (MessageBox.Show($"Student with {lblId.Text} deleted successfully.") == DialogResult.OK)
                    LoadStudentData();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudentData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _conn.Open();

            string querySelect = @"SELECT student_id, name, dob, age
                                FROM Student
                                WHERE student_id = @search OR
                                name LIKE '%' + @search + '%'";

            using (SqlCommand cmd = new SqlCommand(querySelect, _conn))
            {
                cmd.Parameters.AddWithValue("@search", txtSearch.Text);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStudent.DataSource = dt;
                    _conn.Close();
                }
            }
        }

        private void dtpDob_ValueChanged(object sender, EventArgs e)
        {
            int year = DateTime.Now.Year - dtpDob.Value.Year;
            int month = DateTime.Now.Month - dtpDob.Value.Month;
            int day = DateTime.Now.Day - dtpDob.Value.Day;
            int age = ((year * 365) + (month * 31) + day) / 365;
            lblAge.Text = age.ToString();
        }

        private void dgvStudent_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStudent.Rows.Count > 0)
            {
                lblId.Text = dgvStudent.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtName.Text = dgvStudent.Rows[e.RowIndex].Cells[1].Value.ToString();
                dtpDob.Text = dgvStudent.Rows[e.RowIndex].Cells[2].Value.ToString();
                lblAge.Text = dgvStudent.Rows[e.RowIndex].Cells[3].Value.ToString();
            }
        }
    }
}
