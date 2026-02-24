using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        SqlConnection m_SqlConnection;
        SqlCommand m_SqlCommand;
        public Form1()
        {
            InitializeComponent();
            m_SqlConnection = new SqlConnection();
            m_SqlConnection.ConnectionString = "Data Source = . ;Initial Catalog = Northwind;Integrated Security = True ;TrustServerCertificate=true";

            m_SqlCommand = new SqlCommand();
            m_SqlCommand.Connection = m_SqlConnection;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            m_SqlCommand.CommandText = "Select EmployeeID,FirstName,LastName from Employees";
            SqlDataReader reader;
            m_SqlConnection.Open();
            reader = m_SqlCommand.ExecuteReader();
            while (reader.Read())
            {
                string st = (int)reader[0] + "\t" + reader[1].ToString() + "\t" + reader[2].ToString(); ;
                listBox1.Items.Add(st);
            }
            reader.Close();
            m_SqlConnection.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string str = "INSERT INTO Employees(LastName, FirstName) VALUES('" + textBox1.Text + "','" + textBox2.Text + "')";
            m_SqlCommand.CommandText = str;
            m_SqlConnection.Open();
            int affectedRows = m_SqlCommand.ExecuteNonQuery();
            m_SqlConnection.Close();
            textBox1.Text = textBox2.Text = "";
            MessageBox.Show("Affected Rows = " + affectedRows);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string selectedItem = listBox1.SelectedItem.ToString();
            int employeeID = int.Parse(selectedItem.Split('\t')[0]);

            string str = "UPDATE Employees SET LastName = '" + textBox1.Text + "', FirstName = '" + textBox2.Text + "' WHERE EmployeeID = " + employeeID;
            m_SqlCommand.CommandText = str;
            m_SqlConnection.Open();
            int affectedRows = m_SqlCommand.ExecuteNonQuery();
            m_SqlConnection.Close();
            textBox1.Text = textBox2.Text = "";
            MessageBox.Show("Affected Rows = " + affectedRows);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string selectedItem = listBox1.SelectedItem.ToString();
            int employeeID = int.Parse(selectedItem.Split('\t')[0]);
            string str = "DELETE FROM Employees WHERE EmployeeID = "+ employeeID;
            m_SqlCommand.CommandText = str;
            m_SqlConnection.Open();
            int affectedRows = m_SqlCommand.ExecuteNonQuery();
            m_SqlConnection.Close();
            textBox1.Text = textBox2.Text = "";
            MessageBox.Show("Affected Rows = " + affectedRows);
        }
    }
}
