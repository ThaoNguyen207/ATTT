using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLyEMP
{
    public partial class EmployeeForm : Form
    {
        string connectionString = @"Data Source=DESKTOP-JDD0FQA;Initial Catalog=EmployeeDB;Integrated Security=True;Trust Server Certificate=True";
        string passphrase = "MySecretKey123@";


        public EmployeeForm()
        {
            InitializeComponent();
            LoadEmployeesFromSQL();
        }

        private void LoadEmployeesFromSQL()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM Employees";

                    DataTable dt = new DataTable();
                    dt.Columns.Add("MaNV", typeof(int));
                    dt.Columns.Add("TenNV", typeof(string));
                    dt.Columns.Add("ViTri", typeof(string));
                    dt.Columns.Add("CCCD", typeof(string));   // hiển thị Hex
                    dt.Columns.Add("Luong", typeof(string));  // hiển thị Hex

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Lấy VARBINARY chính xác
                            byte[] cccdBytes = reader["CCCD"] != DBNull.Value ? (byte[])reader["CCCD"] : null;
                            byte[] luongBytes = reader["Luong"] != DBNull.Value ? (byte[])reader["Luong"] : null;

                            dt.Rows.Add(
                                reader["MaNV"],
                                reader["TenNV"],
                                reader["ViTri"],
                                cccdBytes != null ? BitConverter.ToString(cccdBytes).Replace("-", "") : "",
                                luongBytes != null ? BitConverter.ToString(luongBytes).Replace("-", "") : ""
                            );
                        }
                    }

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load dữ liệu: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Có thể để trống hoặc thêm xử lý khi click cell
        }
        

        private void butLOAD_Click(object sender, EventArgs e)
        {
            LoadEmployeesFromSQL();

        }
    }
}
