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
using Microsoft.VisualBasic;
using System.Drawing;
using System.Drawing.Printing;

namespace GYM
{
    public partial class SubscriptionForm : Form
    {
        public SubscriptionForm()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void LoadMembers()
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MName FROM MemberTb1", con);
                SqlDataReader dr = cmd.ExecuteReader();

                cmbMember.Items.Clear();
                while (dr.Read())
                {
                    cmbMember.Items.Add(dr["MName"].ToString());
                }
                con.Close();
            }
        }
        private void SubscriptionForm_Load(object sender, EventArgs e)
        {
            LoadMembers();
            LoadSubscriptions();
        }
        public void LoadSubscriptions()
        {
            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SubscriptionTb", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                SubscriptionDGV.DataSource = dt;
            }
        }
        private void ResetForm()
        {
            cmbMember.SelectedIndex = -1;
            cmbPeriod.SelectedIndex = -1;
            txtAmount.Clear();
            chkGym.Checked = false;
            chkSauna.Checked = false;
            chkShower.Checked = false;
        }

        private void btnSubscribe_Click(object sender, EventArgs e)
        {



            // BASIC VALIDATION
            if (cmbMember.SelectedIndex == -1 || cmbPeriod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Member and Period");
                return;
            }

            string memberName = cmbMember.Text.Trim();
            string period = cmbPeriod.Text.Trim();
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount))
            {
                MessageBox.Show("Invalid amount!");
                return;
            }
            DateTime startDate = dtStart.Value.Date;

            string supplement = chkGym.Checked ? "Yes" : "No";
            string sauna = chkSauna.Checked ? "Yes" : "No";
            string shower = chkShower.Checked ? "Yes" : "No";

            // 🔴 STEP 0: CHECK EXISTING SUBSCRIPTIONS IN GRIDVIEW
            bool duplicate = false;
            foreach (DataGridViewRow row in SubscriptionDGV.Rows)
            {
                if (!row.IsNewRow)
                {
                    string existingMember = row.Cells["MemberName"].Value?.ToString() ?? "";
                    string existingPeriod = row.Cells["Period"].Value?.ToString() ?? "";

                    if (existingMember == memberName && existingPeriod == period)
                    {
                        duplicate = true;
                        break;
                    }
                }
            }

            if (duplicate)
            {
                MessageBox.Show(
                    "This member already has a subscription for this period!",
                    "Duplicate Subscription",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // 🟢 STEP 1: INSERT INTO DATABASE
            using (SqlConnection con = new SqlConnection(
                @"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();

                SqlCommand insertCmd = new SqlCommand(@"
            INSERT INTO SubscriptionTb
            (MemberName, Period, Amount, StartDate, Supplement, Sauna, Shower)
            VALUES
            (@name, @period, @amount, @start, @supp, @sauna, @shower)
        ", con);

                insertCmd.Parameters.AddWithValue("@name", memberName);
                insertCmd.Parameters.AddWithValue("@period", period);
                insertCmd.Parameters.AddWithValue("@amount", amount);
                insertCmd.Parameters.AddWithValue("@start", startDate);
                insertCmd.Parameters.AddWithValue("@supp", supplement);
                insertCmd.Parameters.AddWithValue("@sauna", sauna);
                insertCmd.Parameters.AddWithValue("@shower", shower);

                insertCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Subscription added successfully!");

            LoadSubscriptions(); // refresh gridview
            ResetForm();
        

    }






    private void SubscriptionForm_Load_1(object sender, EventArgs e)
        {
            LoadMembers();
            LoadSubscriptions();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (lblSubId.Text == "")
            {
                MessageBox.Show("Please select a subscription to update.");
                return;
            }

            if (cmbMember.Text == "" || cmbPeriod.Text == "" || txtAmount.Text == "")
            {
                MessageBox.Show("Missing information.");
                return;
            }

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Amount must be a number.");
                return;
            }

            string Supplement = chkGym.Checked ? "Yes" : "No";
            string sauna = chkSauna.Checked ? "Yes" : "No";
            string shower = chkShower.Checked ? "Yes" : "No";

            using (SqlConnection con = new SqlConnection(
                @"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE SubscriptionTb SET MemberName=@m, Period=@p, Amount=@a, StartDate=@d, Supplement=@g, Sauna=@s, Shower=@sh WHERE SubId=@id",
                    con);

                cmd.Parameters.AddWithValue("@m", cmbMember.Text);
                cmd.Parameters.AddWithValue("@p", cmbPeriod.Text);
                cmd.Parameters.AddWithValue("@a", amount);
                cmd.Parameters.AddWithValue("@d", dtStart.Value.Date);
                cmd.Parameters.AddWithValue("@g", Supplement);
                cmd.Parameters.AddWithValue("@s", sauna);
                cmd.Parameters.AddWithValue("@sh", shower);
                cmd.Parameters.AddWithValue("@id", lblSubId.Text);

                cmd.ExecuteNonQuery();
                con.Close();
            }

            MessageBox.Show("Subscription updated successfully!");
            LoadSubscriptions();
            ResetForm();
        }
        public void RefreshSubscriptions()
        {
            LoadSubscriptions(); // this reloads the grid inside SubscriptionForm
        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            // BASIC VALIDATION
            if (cmbMember.SelectedIndex == -1 || cmbPeriod.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Member and Period");
                return;
            }

            string memberName = cmbMember.Text.Trim();
            string period = cmbPeriod.Text.Trim();
            decimal amount = Convert.ToDecimal(txtAmount.Text);
            DateTime startDate = dtStart.Value.Date;

            string supplement = chkGym.Checked ? "Yes" : "No";
            string sauna = chkSauna.Checked ? "Yes" : "No";
            string shower = chkShower.Checked ? "Yes" : "No";

            using (SqlConnection con = new SqlConnection(
                @"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();

                // 🔴 STEP 1: CHECK IF ACTIVE SUBSCRIPTION EXISTS
                SqlCommand checkCmd = new SqlCommand(@"
            SELECT COUNT(*) 
            FROM SubscriptionTb
            WHERE MemberName = @name
            AND Period = @period
            AND DATEADD(
                MONTH,
                CASE 
                    WHEN Period LIKE '1%' THEN 1
                    WHEN Period LIKE '2%' THEN 2
                    WHEN Period LIKE '3%' THEN 3
                    ELSE 0
                END,
                StartDate
            ) >= GETDATE()
        ", con);

                checkCmd.Parameters.AddWithValue("@name", memberName);
                checkCmd.Parameters.AddWithValue("@period", period);

                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show(
                        "This member already has an ACTIVE subscription for this period.",
                        "Subscription Blocked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // 🟢 STEP 2: INSERT NEW SUBSCRIPTION
                SqlCommand insertCmd = new SqlCommand(@"
            INSERT INTO SubscriptionTb
            (MemberName, Period, Amount, StartDate, Supplement, Sauna, Shower)
            VALUES
            (@name, @period, @amount, @start, @supp, @sauna, @shower)
        ", con);

                insertCmd.Parameters.AddWithValue("@name", memberName);
                insertCmd.Parameters.AddWithValue("@period", period);
                insertCmd.Parameters.AddWithValue("@amount", amount);
                insertCmd.Parameters.AddWithValue("@start", startDate);
                insertCmd.Parameters.AddWithValue("@supp", supplement);
                insertCmd.Parameters.AddWithValue("@sauna", sauna);
                insertCmd.Parameters.AddWithValue("@shower", shower);

                insertCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Subscription added successfully!");

            LoadSubscriptions();
            ResetForm();
        



    }

    private void SubscriptionDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SubscriptionDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = SubscriptionDGV.Rows[e.RowIndex];

            // Labels & TextBoxes
            lblSubId.Text = row.Cells["SubId"].Value?.ToString() ?? "";
            cmbMember.Text = row.Cells["MemberName"].Value?.ToString() ?? "";
            txtAmount.Text = row.Cells["Amount"].Value?.ToString() ?? "";

            // ComboBox Period - make sure the value exists in items
            string periodValue = row.Cells["Period"]?.Value?.ToString() ?? "";
            if (cmbPeriod.Items.Contains(periodValue))
                cmbPeriod.SelectedItem = periodValue;
            else
                cmbPeriod.SelectedIndex = -1; // reset if not found

            // DateTimePicker
            dtStart.Value = row.Cells["StartDate"].Value != DBNull.Value
                ? Convert.ToDateTime(row.Cells["StartDate"].Value)
                : DateTime.Now;

            // Checkboxes
            chkGym.Checked = row.Cells["Supplement"].Value?.ToString() == "Yes";
            chkSauna.Checked = row.Cells["Sauna"].Value?.ToString() == "Yes";
            chkShower.Checked = row.Cells["Shower"].Value?.ToString() == "Yes";


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            MainForm log = new MainForm();
            log.Show();
            this.Hide();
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


        private void button2_Click(object sender, EventArgs e)
        {
           
            DataGridView dgv = null;

            // Pick the correct DataGridView based on current form
          //  if (this.Name == "Member") dgv = MemberSDGV;
           // else if (this.Name == "PaymentForm") dgv = PaymentDGV;
            if (this.Name == "SubscriptionForm") dgv = SubscriptionDGV;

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

    

