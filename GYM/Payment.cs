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
using GYM;
using System.Linq;


namespace GYM
{
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }

      SqlConnection Con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True");
        private void FillName()
        {
            Con.Open();
            SqlCommand cmd = new SqlCommand("select Mname from MemberTb1", Con);
            SqlDataReader rdr;
            rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("Mname", typeof(string));
            dt.Load(rdr);
            NameCb.ValueMember = "Mname";
            NameCb.DataSource = dt;
            Con.Close();

        }
        


        private void populate()
        {
            Con.Open();
            string query = "select * from PaymentTb1";
            SqlDataAdapter sda = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder();
            var ds = new DataSet();
            sda.Fill(ds);
           PaymentDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
       
      
        {
            // PaymentForm.cs btnPay_Click
            if (NameCb.Text == "" || AmountTb.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            // Validate amount
            decimal amount;
            if (!decimal.TryParse(AmountTb.Text, out amount))
            {
                MessageBox.Show("Amount must be a number!");
                return;
            }

            // Payment period
            string payperiode = dateTimePicker1.Value.Month.ToString() + dateTimePicker1.Value.Year.ToString();

            Con.Open();

            // Check if already paid
            SqlDataAdapter sda = new SqlDataAdapter(
                "SELECT COUNT(*) FROM PaymentTb1 WHERE PMember = @mem AND PMonth = @month",
                Con
            );
            sda.SelectCommand.Parameters.AddWithValue("@mem", NameCb.SelectedValue.ToString());
            sda.SelectCommand.Parameters.AddWithValue("@month", payperiode);

            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows[0][0].ToString() == "1")
            {
                MessageBox.Show("Already Paid For This Month");
            }
            else
            {
                // Insert Payment
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO PaymentTb1 (PMonth, PMember, PAmount, PayDate) VALUES (@month, @mem, @amount, @paydate)",
                    Con
                );

                cmd.Parameters.AddWithValue("@month", payperiode);
                cmd.Parameters.AddWithValue("@mem", NameCb.SelectedValue.ToString());
                cmd.Parameters.AddWithValue("@amount", amount);
                cmd.Parameters.AddWithValue("@paydate", dateTimePicker1.Value.Date);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Amount Paid Successfully");

                // Bonus logic: Auto-update SubscriptionTb
                bool bonus = dateTimePicker1.Value.Day <= 5;

                // Insert new subscription or update existing
                SqlCommand subCheck = new SqlCommand(
                    "SELECT COUNT(*) FROM SubscriptionTb WHERE MemberName = @mem AND Period = @month",
                    Con
                );
                subCheck.Parameters.AddWithValue("@mem", NameCb.Text);
                subCheck.Parameters.AddWithValue("@month", payperiode);
                int exists = Convert.ToInt32(subCheck.ExecuteScalar());

                if (exists == 0)
                {
                    SqlCommand subInsert = new SqlCommand(
                        "INSERT INTO SubscriptionTb (MemberName, Period, Amount, StartDate, Supplement, Sauna, Shower) " +
                        "VALUES (@m, @p, @a, @d, @g, @s, @sh)",
                        Con
                    );
                    subInsert.Parameters.AddWithValue("@m", NameCb.Text);
                    subInsert.Parameters.AddWithValue("@p", payperiode);
                    subInsert.Parameters.AddWithValue("@a", amount);
                    subInsert.Parameters.AddWithValue("@d", dateTimePicker1.Value.Date);
                    subInsert.Parameters.AddWithValue("@g", "Yes"); // Supplement
                    subInsert.Parameters.AddWithValue("@s", bonus ? "Yes" : "No"); // Sauna bonus
                    subInsert.Parameters.AddWithValue("@sh", bonus ? "Yes" : "No"); // Shower bonus
                    subInsert.ExecuteNonQuery();
                }
                else
                {
                    if (bonus)
                    {
                        SqlCommand subUpdate = new SqlCommand(
                            "UPDATE SubscriptionTb SET Sauna = 'Yes', Shower = 'Yes' WHERE MemberName = @m AND Period = @p",
                            Con
                        );
                        subUpdate.Parameters.AddWithValue("@m", NameCb.Text);
                        subUpdate.Parameters.AddWithValue("@p", payperiode);
                        subUpdate.ExecuteNonQuery();
                    }
                }
            }

            Con.Close();
            populate(); // refresh payment DGV


        }







        private void Payment_Load(object sender, EventArgs e)
        {
            FillName();
            populate();
        }

        private void PaymentDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void SearchName_Click(object sender, EventArgs e)
       
        {
            string keyword = textBox1.Text.Trim();

            if (keyword == "")
            {
                MessageBox.Show("Please enter a name to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM PaymentTb1 WHERE PMember LIKE @keyword",
                    con
                );

                da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                PaymentDGV.DataSource = dt;
            }
        }

    

    private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            populate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            NameCb.Text = "";
            AmountTb.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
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



        private void button5_Click(object sender, EventArgs e)
        {
                    
            DataGridView dgv = null;

            // Select correct DataGridView based on form
            //if (this.Name == "MemberForm") dgv = MemberSDGV;
             if (this.Name == "Payment") dgv = PaymentDGV;
           // else if (this.Name == "SubscriptionForm") dgv = SubscriptionDGV;

            if (dgv == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export!");
                return;
            }

            string format = Microsoft.VisualBasic.Interaction.InputBox(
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

        private void PaymentDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = PaymentDGV.Rows[e.RowIndex];

                // Fill other fields
                NameCb.Text = row.Cells["PMember"].Value?.ToString() ?? "";
                AmountTb.Text = row.Cells["PAmount"].Value?.ToString() ?? "";

                // DAYS LEFT & BONUS LOGIC
                lblDaysLeft.Text = "No payment date"; // default

                object payObj = row.Cells["PayDate"].Value;

                if (payObj != DBNull.Value && payObj != null)
                {
                    DateTime payDate = Convert.ToDateTime(payObj);
                    int daysUsed = (DateTime.Now - payDate).Days;
                    int daysLeft = 30 - daysUsed;
                    if (daysLeft < 0) daysLeft = 0;

                    lblDaysLeft.Text = $"{daysLeft} days left";

                    // BONUS
                    if (daysUsed <= 5)
                    {
                        lblDaysLeft.Text += " | Bonus: Sauna Access";
                    }
                }
                else
                {
                    lblDaysLeft.Text = "Payment not made yet";
                }
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            
            // 1️⃣ Make sure a row is selected
            if (PaymentDGV.CurrentRow == null || PaymentDGV.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a payment to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Get Payment ID from the selected row safely
            object idObj = PaymentDGV.CurrentRow.Cells["PId"].Value; // make sure your primary key column is PId
            if (idObj == null || idObj == DBNull.Value)
            {
                MessageBox.Show("Invalid payment selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int paymentId;
            if (!int.TryParse(idObj.ToString(), out paymentId))
            {
                MessageBox.Show("Invalid payment ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3️⃣ Confirm deletion
            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this payment?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            // 4️⃣ Delete from database
            using (SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-L4IKQS6;Initial Catalog=GymSysDB;Integrated Security=True"))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM PaymentTb1 WHERE PId = @id", con))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = paymentId;
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Payment deleted successfully!");

            // 5️⃣ Refresh grid
            populate(); // your method to reload PaymentDGV
        

    }
}

}


   
        
       
       

    






