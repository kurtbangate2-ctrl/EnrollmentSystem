using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
	public partial class Form1 : Form
	{
		private readonly SqlConnection connection = new SqlConnection(
			@"Data Source=DESKTOP-734KPR8\SQLEXPRESS;Initial Catalog=studentdb;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

		public Form1()
		{
			InitializeComponent();
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			BindData();
		}

		private void BtnAdd_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(textBox1.Text, out int studentId) ||
				!int.TryParse(textBox3.Text, out int age))
			{
				MessageBox.Show("Student ID and Age must be numbers.");
				return;
			}

			using (SqlCommand cmd = new SqlCommand(
				"INSERT INTO student_tab (student_id, student_name, age, email, phone, course) " +
				"VALUES (@student_id, @student_name, @age, @email, @phone, @course)", connection))
			{
				cmd.Parameters.AddWithValue("@student_id", studentId);
				cmd.Parameters.AddWithValue("@student_name", textBox2.Text);
				cmd.Parameters.AddWithValue("@age", age);
				cmd.Parameters.AddWithValue("@email", textBox4.Text);
				cmd.Parameters.AddWithValue("@phone", textBox5.Text);
				cmd.Parameters.AddWithValue("@course", textBox6.Text);

				connection.Open();
				cmd.ExecuteNonQuery();
				connection.Close();
			}

			BindData();
			MessageBox.Show("Record Added Successfully");
		}

		private void BindData()
		{
			using (SqlCommand cmd = new SqlCommand("SELECT * FROM student_tab", connection))
			using (SqlDataAdapter da = new SqlDataAdapter(cmd))
			{
				DataTable dt = new DataTable();
				da.Fill(dt);
				dataGridView1.DataSource = dt;
			}
		}

        private void btnNew_Click(object sender, EventArgs e)
        {
			textBox1.Text = "";

			textBox2.Text = "";

			textBox3.Text = "";

			textBox4.Text = "";

			textBox5.Text = "";

			textBox6.Text = "";


		}

        private void btnDelete_Click(object sender, EventArgs e)
        {
			if (!int.TryParse(textBox1.Text, out int studentId))
			{
				MessageBox.Show("Please enter a valid Student ID.");
				return;
			}

			using (SqlCommand cmd = new SqlCommand("DELETE FROM student_tab WHERE student_id=@student_id", connection))
			{
				cmd.Parameters.AddWithValue("@student_id", studentId);
				connection.Open();
				cmd.ExecuteNonQuery();
				connection.Close();
			}

			BindData();
			MessageBox.Show("Record Deleted Successfully");
		}
    }
}