using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GYM
{
    public partial class AddMember : Form
    {
        public AddMember()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True");
        private void AddMember_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (NameTb.Text == "" || PhoneTb.Text == "" || AmountTb.Text == "" || AgeTb.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            // Validate Gender
            if (GenderCb.SelectedItem == null)
            {
                MessageBox.Show("Please select a gender.");
                return;
            }

            // Validate Timing
            if (TimingCb.SelectedItem == null)
            {
                MessageBox.Show("Please select a timing.");
                return;
            }

            // Validate Age
            int age;
            if (!int.TryParse(AgeTb.Text, out age))
            {
                MessageBox.Show("Age must be a number!");
                return;
            }

            // Validate Amount
            decimal amount;
            if (!decimal.TryParse(AmountTb.Text, out amount))
            {
                MessageBox.Show("Amount must be a number!");
                return;
            }

            try
            {
                Con.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MemberTb1 (MName, MPhone, MGen, MAge, MAmount, MTiming) " +
                    "VALUES (@name, @phone, @gen, @age, @amount, @timing)", Con);

                cmd.Parameters.AddWithValue("@name", NameTb.Text);
                cmd.Parameters.AddWithValue("@phone", PhoneTb.Text);
                cmd.Parameters.AddWithValue("@gen", GenderCb.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@timing", TimingCb.SelectedItem.ToString());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Member Successfully Added");

                Con.Close();

                // Reset fields
                NameTb.Text = "";
                PhoneTb.Text = "";
                AgeTb.Text = "";
                AmountTb.Text = "";
                GenderCb.Text = "";
                TimingCb.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }



        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AmountTb.Text = "";
            AgeTb.Text = "";
            NameTb.Text = "";
            PhoneTb.Text = "";
            GenderCb.Text = "";
            TimingCb.Text = "";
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
    }
}
