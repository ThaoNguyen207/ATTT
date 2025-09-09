using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;




namespace QuanLyEMP
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            avatar.Image = Image.FromFile(@"D:\ATTT\QuanLyEMP\resourch\avatarLogin.png");


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                avatar.Image = Image.FromFile(open.FileName);
            }


        }

        private void butTK_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-JDD0FQA;Initial Catalog=EmployeeDB;Integrated Security=True;Trust Server Certificate=True";
            string username = txtTK.Text;
            string password = txtMK.Text;
            string passwordHash = HashHelper.ComputeSha256(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@u AND PasswordHash=@p";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", passwordHash);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                conn.Close();

                if (count > 0)
                    MessageBox.Show("Login success!");
                else
                    MessageBox.Show("Invalid login.");
            }
        }

        private void butMK_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
