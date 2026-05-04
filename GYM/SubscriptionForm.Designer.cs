namespace GYM
{
    partial class SubscriptionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cmbMember = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.chkGym = new System.Windows.Forms.CheckBox();
            this.chkSauna = new System.Windows.Forms.CheckBox();
            this.chkShower = new System.Windows.Forms.CheckBox();
            this.btnSubscribe = new System.Windows.Forms.Button();
            this.cmbPeriod = new System.Windows.Forms.ComboBox();
            this.SubscriptionDGV = new System.Windows.Forms.DataGridView();
            this.btnReset = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.lblSubId = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.SubscriptionDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbMember
            // 
            this.cmbMember.FormattingEnabled = true;
            this.cmbMember.Location = new System.Drawing.Point(24, 91);
            this.cmbMember.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbMember.Name = "cmbMember";
            this.cmbMember.Size = new System.Drawing.Size(180, 28);
            this.cmbMember.TabIndex = 1;
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(24, 258);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(148, 26);
            this.txtAmount.TabIndex = 2;
            // 
            // dtStart
            // 
            this.dtStart.Location = new System.Drawing.Point(24, 354);
            this.dtStart.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtStart.Name = "dtStart";
            this.dtStart.Size = new System.Drawing.Size(298, 26);
            this.dtStart.TabIndex = 3;
            // 
            // chkGym
            // 
            this.chkGym.AutoSize = true;
            this.chkGym.ForeColor = System.Drawing.Color.White;
            this.chkGym.Location = new System.Drawing.Point(18, 420);
            this.chkGym.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkGym.Name = "chkGym";
            this.chkGym.Size = new System.Drawing.Size(121, 24);
            this.chkGym.TabIndex = 4;
            this.chkGym.Text = "Supplement";
            this.chkGym.UseVisualStyleBackColor = true;
            this.chkGym.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // chkSauna
            // 
            this.chkSauna.AutoSize = true;
            this.chkSauna.ForeColor = System.Drawing.Color.White;
            this.chkSauna.Location = new System.Drawing.Point(150, 420);
            this.chkSauna.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkSauna.Name = "chkSauna";
            this.chkSauna.Size = new System.Drawing.Size(82, 24);
            this.chkSauna.TabIndex = 5;
            this.chkSauna.Text = "Sauna";
            this.chkSauna.UseVisualStyleBackColor = true;
            this.chkSauna.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // chkShower
            // 
            this.chkShower.AutoSize = true;
            this.chkShower.ForeColor = System.Drawing.Color.White;
            this.chkShower.Location = new System.Drawing.Point(232, 420);
            this.chkShower.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkShower.Name = "chkShower";
            this.chkShower.Size = new System.Drawing.Size(89, 24);
            this.chkShower.TabIndex = 6;
            this.chkShower.Text = "Shower";
            this.chkShower.UseVisualStyleBackColor = true;
            // 
            // btnSubscribe
            // 
            this.btnSubscribe.BackColor = System.Drawing.Color.Black;
            this.btnSubscribe.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnSubscribe.FlatAppearance.BorderSize = 3;
            this.btnSubscribe.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.btnSubscribe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.btnSubscribe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubscribe.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubscribe.ForeColor = System.Drawing.Color.Silver;
            this.btnSubscribe.Location = new System.Drawing.Point(4, 475);
            this.btnSubscribe.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSubscribe.Name = "btnSubscribe";
            this.btnSubscribe.Size = new System.Drawing.Size(162, 58);
            this.btnSubscribe.TabIndex = 7;
            this.btnSubscribe.Text = "SUBSCRIBE";
            this.btnSubscribe.UseVisualStyleBackColor = false;
            this.btnSubscribe.Click += new System.EventHandler(this.btnSubscribe_Click);
            // 
            // cmbPeriod
            // 
            this.cmbPeriod.FormattingEnabled = true;
            this.cmbPeriod.Items.AddRange(new object[] {
            "1 Month",
            "2 Months",
            "3 Months"});
            this.cmbPeriod.Location = new System.Drawing.Point(24, 180);
            this.cmbPeriod.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbPeriod.Name = "cmbPeriod";
            this.cmbPeriod.Size = new System.Drawing.Size(180, 28);
            this.cmbPeriod.TabIndex = 8;
            // 
            // SubscriptionDGV
            // 
            this.SubscriptionDGV.BackgroundColor = System.Drawing.Color.White;
            this.SubscriptionDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SubscriptionDGV.Location = new System.Drawing.Point(333, 91);
            this.SubscriptionDGV.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.SubscriptionDGV.Name = "SubscriptionDGV";
            this.SubscriptionDGV.Size = new System.Drawing.Size(717, 414);
            this.SubscriptionDGV.TabIndex = 14;
            this.SubscriptionDGV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SubscriptionDGV_CellClick);
            this.SubscriptionDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.SubscriptionDGV_CellContentClick);
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.Maroon;
            this.btnReset.FlatAppearance.BorderSize = 3;
            this.btnReset.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.btnReset.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(176, 477);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(150, 57);
            this.btnReset.TabIndex = 15;
            this.btnReset.Text = "RESET";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.DarkRed;
            this.button3.Cursor = System.Windows.Forms.Cursors.Default;
            this.button3.FlatAppearance.BorderSize = 3;
            this.button3.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Red;
            this.button3.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(646, 518);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(156, 62);
            this.button3.TabIndex = 37;
            this.button3.Text = "DELETE";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.Cursor = System.Windows.Forms.Cursors.Default;
            this.button1.FlatAppearance.BorderSize = 3;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Silver;
            this.button1.Location = new System.Drawing.Point(428, 517);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(174, 63);
            this.button1.TabIndex = 36;
            this.button1.Text = "UPDATE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblSubId
            // 
            this.lblSubId.AutoSize = true;
            this.lblSubId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(71)))), ((int)(((byte)(109)))));
            this.lblSubId.Location = new System.Drawing.Point(171, 14);
            this.lblSubId.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubId.Name = "lblSubId";
            this.lblSubId.Size = new System.Drawing.Size(13, 20);
            this.lblSubId.TabIndex = 38;
            this.lblSubId.Text = ".";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(71)))), ((int)(((byte)(109)))));
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(339, 12);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(364, 52);
            this.label4.TabIndex = 45;
            this.label4.Text = "SUBSCRIPTION";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(28, 217);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(113, 32);
            this.label6.TabIndex = 46;
            this.label6.Text = "Amount";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(28, 312);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 32);
            this.label5.TabIndex = 47;
            this.label5.Text = "Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(28, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 32);
            this.label2.TabIndex = 48;
            this.label2.Text = "Duration";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 32);
            this.label1.TabIndex = 49;
            this.label1.Text = "Members";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Black;
            this.button4.Cursor = System.Windows.Forms.Cursors.Default;
            this.button4.FlatAppearance.BorderSize = 3;
            this.button4.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button4.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Silver;
            this.button4.Location = new System.Drawing.Point(842, 515);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(138, 65);
            this.button4.TabIndex = 44;
            this.button4.Text = "BACK";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DarkSlateGray;
            this.button2.Cursor = System.Windows.Forms.Cursors.Default;
            this.button2.FlatAppearance.BorderSize = 3;
            this.button2.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.button2.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.LightGray;
            this.button2.Location = new System.Drawing.Point(842, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 69);
            this.button2.TabIndex = 50;
            this.button2.Text = "Export";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // SubscriptionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(71)))), ((int)(((byte)(109)))));
            this.ClientSize = new System.Drawing.Size(1058, 620);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.lblSubId);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.SubscriptionDGV);
            this.Controls.Add(this.cmbPeriod);
            this.Controls.Add(this.btnSubscribe);
            this.Controls.Add(this.chkShower);
            this.Controls.Add(this.chkSauna);
            this.Controls.Add(this.chkGym);
            this.Controls.Add(this.dtStart);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.cmbMember);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "SubscriptionForm";
            this.Text = "SubscriptionForm";
            this.Load += new System.EventHandler(this.SubscriptionForm_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.SubscriptionDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbMember;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.CheckBox chkGym;
        private System.Windows.Forms.CheckBox chkSauna;
        private System.Windows.Forms.CheckBox chkShower;
        private System.Windows.Forms.Button btnSubscribe;
        private System.Windows.Forms.ComboBox cmbPeriod;
        private System.Windows.Forms.DataGridView SubscriptionDGV;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblSubId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button2;
    }
}