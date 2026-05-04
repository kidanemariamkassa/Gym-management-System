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
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic;

namespace GYM
{
    public partial class UpdateDelete : Form
    {
        public UpdateDelete()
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
        private void UpdateDelete_Load(object sender, EventArgs e)
        {
            populate();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            ResetFields();
        }

        private void ResetFields()
        {
            NameTb.Clear();
            PhoneTb.Clear();
            GenderCb.SelectedIndex = -1;
            AgeTb.Clear();
            AmountTb.Clear();
            TimingCB.SelectedIndex = -1;

            lbllD.Text = "";   // Clear selected ID

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }



        private void MemberSDGV_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {



        }

        private void MemberSDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = MemberSDGV.Rows[e.RowIndex];

                NameTb.Text = row.Cells["MName"].Value.ToString();
                PhoneTb.Text = row.Cells["MPhone"].Value.ToString();
                GenderCb.Text = row.Cells["MGen"].Value.ToString();
                AgeTb.Text = row.Cells["MAge"].Value.ToString();
                AmountTb.Text = row.Cells["MAmount"].Value.ToString();
                TimingCB.Text = row.Cells["MTiming"].Value.ToString();

                lbllD.Text = row.Cells["MId"].Value.ToString();   // Hidden label for ID
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            // 1. Strong validation: Ensure a row is selected
            int memberId;
            if (!int.TryParse(lbllD.Text, out memberId))
            {
                MessageBox.Show("Please select a member first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Validate Age
            int age;
            if (!int.TryParse(AgeTb.Text, out age))
            {
                MessageBox.Show("Age must be a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Validate Amount
            decimal amount;
            if (!decimal.TryParse(AmountTb.Text, out amount))
            {
                MessageBox.Show("Amount must be a number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Update database
            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE MemberTb1 SET MName=@name, MPhone=@phone, MGen=@gen, MAge=@age, MAmount=@amount, MTiming=@timing WHERE MId=@id",
                    con);

                cmd.Parameters.AddWithValue("@name", NameTb.Text);
                cmd.Parameters.AddWithValue("@phone", PhoneTb.Text);
                cmd.Parameters.AddWithValue("@gen", GenderCb.Text);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@timing", TimingCB.Text);
                cmd.Parameters.AddWithValue("@id", memberId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Member updated successfully!", "Success");

            LoadData();
            ResetFields();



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


        private void button3_Click(object sender, EventArgs e)
        {



            // Strong validation: Check if ID is a valid number
            int memberId;
            if (!int.TryParse(lbllD.Text, out memberId))
            {
                MessageBox.Show("Please select a member to delete.", "Error",
                                 MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this member?",
                                                   "Confirm Delete",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM MemberTb1 WHERE MId=@id", con);
                    cmd.Parameters.AddWithValue("@id", memberId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Member deleted successfully!");
                LoadData();
                ResetFields();
            }


        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            MainForm log = new MainForm();
            log.Show();
            this.Hide();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {



            string keyword = textBox12.Text.Trim();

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

        private void button5_Click(object sender, EventArgs e)
        {

            textBox12.Clear();
            LoadData();
        }

        private void button7_Click(object sender, EventArgs e)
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
            if (TimingCB.SelectedItem == null)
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
                cmd.Parameters.AddWithValue("@timing", TimingCB.SelectedItem.ToString());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Member Successfully Added");

                Con.Close();

                // Reset fields
                NameTb.Text = "";
                PhoneTb.Text = "";
                AgeTb.Text = "";
                AmountTb.Text = "";
                GenderCb.Text = "";
                TimingCB.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }

        }

        private void ExportToCSV(DataGridView dgv)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV (*.csv)|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    // Column headers
                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        sb.Append(dgv.Columns[i].HeaderText);
                        if (i < dgv.Columns.Count - 1) sb.Append(",");
                    }
                    sb.AppendLine();

                    // Rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgv.Columns.Count; i++)
                            {
                                sb.Append(row.Cells[i].Value?.ToString());
                                if (i < dgv.Columns.Count - 1) sb.Append(",");
                            }
                            sb.AppendLine();
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString());
                    MessageBox.Show("Exported to CSV!");
                }
            }
        }

        private void ExportToWord(DataGridView dgv)
        {
            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Word (*.txt)|*.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    System.Text.StringBuilder sb = new System.Text.StringBuilder();

                    // Use a monospaced font later in Word for alignment
                    // Prepare headers
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        sb.Append(col.HeaderText.PadRight(20)); // fixed width for each column
                    }
                    sb.AppendLine();

                    // Prepare rows
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string text = cell.FormattedValue?.ToString() ?? "";
                                sb.Append(text.PadRight(20)); // same fixed width
                            }
                            sb.AppendLine();
                        }
                    }

                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString());
                    MessageBox.Show("Exported to Word (TXT)!");
                }
            }
        }


        private void ExportToPDF(DataGridView dgv)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!");
                return;
            }

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (sender, e) =>
            {
                int startX = 50;
                int startY = 50;
                int offsetY = 0;

                // Calculate column widths based on content
                int[] colWidths = new int[dgv.Columns.Count];
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    int maxWidth = (int)e.Graphics.MeasureString(dgv.Columns[i].HeaderText, new Font("Arial", 12, FontStyle.Bold)).Width;
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            string val = row.Cells[i].Value?.ToString() ?? "";
                            int w = (int)e.Graphics.MeasureString(val, new Font("Arial", 10)).Width;
                            if (w > maxWidth) maxWidth = w;
                        }
                    }
                    colWidths[i] = maxWidth + 20; // add padding
                }

                // Print headers
                int x = startX;
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    e.Graphics.DrawString(dgv.Columns[i].HeaderText, new Font("Arial", 12, FontStyle.Bold),
                        Brushes.Black, x, startY + offsetY);
                    x += colWidths[i];
                }
                offsetY += 30;

                // Print rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        x = startX;
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            e.Graphics.DrawString(row.Cells[i].Value?.ToString() ?? "", new Font("Arial", 10),
                                Brushes.Black, x, startY + offsetY);
                            x += colWidths[i];
                        }
                        offsetY += 25;
                    }
                }
            };

            // Print dialog
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = pd;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                pd.Print();
                MessageBox.Show("PDF exported successfully!");
            }
        }


        private void button8_Click(object sender, EventArgs e)
        {
            DataGridView dgv = null;

            // Pick the correct DataGridView based on current form
             if (this.Name == "UpdateDelete") dgv = MemberSDGV;
            // else if (this.Name == "PaymentForm") dgv = PaymentDGV;
           // if (this.Name == "SubscriptionForm") dgv = SubscriptionDGV;

            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!");
                return;
            }

            // Ask format using InputBox
            string format = Interaction.InputBox(
                "Enter export format: CSV, WORD, PDF", "Export Format", "CSV");

            if (string.IsNullOrEmpty(format)) return;

            format = format.ToUpper();

            if (format == "CSV")
                ExportToCSV(dgv);
            else if (format == "WORD")
                ExportToWord(dgv);
            else if (format == "PDF")
                ExportToPDF(dgv);
            else
                MessageBox.Show("Invalid format.");
        }
    }
    
}
    
    
