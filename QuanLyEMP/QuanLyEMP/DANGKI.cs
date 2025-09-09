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

namespace QuanLyEMP
{
    public partial class DANGKI : Form
    {
        public DANGKI()
        {
            InitializeComponent();
            avatar.Image = Image.FromFile(@"D:\ATTT\QuanLyEMP\resourch\avatarLogin.png");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void butDK_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-JDD0FQA;Initial Catalog=EmployeeDB;Integrated Security=True;Trust Server Certificate=True";
            string username = txtDK.Text;
            string password = txtMKDK.Text;
            string passwordHash = HashHelper.ComputeSha256(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @p)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", passwordHash);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            MessageBox.Show("Đăng ký thành công!");
        }

        private void avatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                avatar.Image = Image.FromFile(open.FileName);
            }
        }

        private void butthoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
