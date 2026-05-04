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

namespace GYM
{
    public partial class ViewMembers : Form
    {
        public ViewMembers()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True");

        private void populate()
        {
            Con.Open();
            string query = "select * from MemberTb1";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
        SqlCommandBuilder builder = new SqlCommandBuilder();
        var ds = new DataSet();
        sda.Fill(ds);
            MemberSDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
    private void ViewMemberscs_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
           MainForm log = new MainForm();
            log.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            string keyword = textBox1.Text.Trim();

            if (keyword == "")
            {
                MessageBox.Show("Please enter a name or phone to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM MemberTb1 WHERE MName LIKE @keyword OR MPhone LIKE @keyword",
                    con
                );
                da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                MemberSDGV.DataSource = dt;
            
        }
    }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            LoadData();
        }
        private void LoadData()
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MemberTb1", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                MemberSDGV.DataSource = dt;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
