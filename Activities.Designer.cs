namespace finalassignment
{
    partial class Activities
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Activities));
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSelectAct = new System.Windows.Forms.Label();
            this.cmbAct = new System.Windows.Forms.ComboBox();
            this.lblMetric1 = new System.Windows.Forms.Label();
            this.txtMetric1 = new System.Windows.Forms.TextBox();
            this.lblMetric2 = new System.Windows.Forms.Label();
            this.lblMetric3 = new System.Windows.Forms.Label();
            this.txtMetric2 = new System.Windows.Forms.TextBox();
            this.txtMetric3 = new System.Windows.Forms.TextBox();
            this.btnRecordAct = new System.Windows.Forms.Button();
            this.lblCalResult = new System.Windows.Forms.Label();
            this.btnBackToDash = new System.Windows.Forms.Button();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(562, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(216, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Record Activity";
            // 
            // lblSelectAct
            // 
            this.lblSelectAct.AutoSize = true;
            this.lblSelectAct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectAct.ForeColor = System.Drawing.Color.White;
            this.lblSelectAct.Location = new System.Drawing.Point(475, 85);
            this.lblSelectAct.Name = "lblSelectAct";
            this.lblSelectAct.Size = new System.Drawing.Size(79, 25);
            this.lblSelectAct.TabIndex = 1;
            this.lblSelectAct.Text = "Activity :";
            // 
            // cmbAct
            // 
            this.cmbAct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAct.FormattingEnabled = true;
            this.cmbAct.Items.AddRange(new object[] {
            "Walking",
            "Swimming",
            "Running",
            "Hiking",
            "Cycling",
            "Weightlifting"});
            this.cmbAct.Location = new System.Drawing.Point(737, 89);
            this.cmbAct.Name = "cmbAct";
            this.cmbAct.Size = new System.Drawing.Size(250, 28);
            this.cmbAct.TabIndex = 2;
            this.cmbAct.SelectedIndexChanged += new System.EventHandler(this.cmbAct_SelectedIndexChanged);
            // 
            // lblMetric1
            // 
            this.lblMetric1.AutoSize = true;
            this.lblMetric1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric1.ForeColor = System.Drawing.Color.White;
            this.lblMetric1.Location = new System.Drawing.Point(483, 153);
            this.lblMetric1.Name = "lblMetric1";
            this.lblMetric1.Size = new System.Drawing.Size(71, 25);
            this.lblMetric1.TabIndex = 3;
            this.lblMetric1.Text = "Metric1";
            // 
            // txtMetric1
            // 
            this.txtMetric1.Location = new System.Drawing.Point(737, 153);
            this.txtMetric1.Name = "txtMetric1";
            this.txtMetric1.Size = new System.Drawing.Size(250, 26);
            this.txtMetric1.TabIndex = 4;
            // 
            // lblMetric2
            // 
            this.lblMetric2.AutoSize = true;
            this.lblMetric2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric2.ForeColor = System.Drawing.Color.White;
            this.lblMetric2.Location = new System.Drawing.Point(483, 225);
            this.lblMetric2.Name = "lblMetric2";
            this.lblMetric2.Size = new System.Drawing.Size(71, 25);
            this.lblMetric2.TabIndex = 5;
            this.lblMetric2.Text = "Metric2";
            // 
            // lblMetric3
            // 
            this.lblMetric3.AutoSize = true;
            this.lblMetric3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMetric3.ForeColor = System.Drawing.Color.White;
            this.lblMetric3.Location = new System.Drawing.Point(483, 310);
            this.lblMetric3.Name = "lblMetric3";
            this.lblMetric3.Size = new System.Drawing.Size(71, 25);
            this.lblMetric3.TabIndex = 6;
            this.lblMetric3.Text = "Metric3";
            // 
            // txtMetric2
            // 
            this.txtMetric2.Location = new System.Drawing.Point(737, 226);
            this.txtMetric2.Name = "txtMetric2";
            this.txtMetric2.Size = new System.Drawing.Size(250, 26);
            this.txtMetric2.TabIndex = 7;
            // 
            // txtMetric3
            // 
            this.txtMetric3.Location = new System.Drawing.Point(737, 310);
            this.txtMetric3.Name = "txtMetric3";
            this.txtMetric3.Size = new System.Drawing.Size(250, 26);
            this.txtMetric3.TabIndex = 8;
            // 
            // btnRecordAct
            // 
            this.btnRecordAct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordAct.Location = new System.Drawing.Point(583, 392);
            this.btnRecordAct.Name = "btnRecordAct";
            this.btnRecordAct.Size = new System.Drawing.Size(195, 43);
            this.btnRecordAct.TabIndex = 9;
            this.btnRecordAct.Text = "Record and Calculate";
            this.btnRecordAct.UseVisualStyleBackColor = true;
            this.btnRecordAct.Click += new System.EventHandler(this.btnRecordAct_Click);
            // 
            // lblCalResult
            // 
            this.lblCalResult.AutoSize = true;
            this.lblCalResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalResult.ForeColor = System.Drawing.Color.White;
            this.lblCalResult.Location = new System.Drawing.Point(599, 461);
            this.lblCalResult.Name = "lblCalResult";
            this.lblCalResult.Size = new System.Drawing.Size(159, 25);
            this.lblCalResult.TabIndex = 10;
            this.lblCalResult.Text = "Calories Burned : 0";
            // 
            // btnBackToDash
            // 
            this.btnBackToDash.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBackToDash.Location = new System.Drawing.Point(604, 510);
            this.btnBackToDash.Name = "btnBackToDash";
            this.btnBackToDash.Size = new System.Drawing.Size(150, 38);
            this.btnBackToDash.TabIndex = 11;
            this.btnBackToDash.Text = "Back to Dashboard";
            this.btnBackToDash.UseVisualStyleBackColor = true;
            this.btnBackToDash.Click += new System.EventHandler(this.btnBackToDash_Click);
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(1137, 88);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(73, 21);
            this.lblLogo.TabIndex = 12;
            this.lblLogo.Text = "Fit Track";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1139, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(68, 71);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 13;
            this.pictureBox1.TabStop = false;
            // 
            // Activities
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.ClientSize = new System.Drawing.Size(1249, 592);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.btnBackToDash);
            this.Controls.Add(this.lblCalResult);
            this.Controls.Add(this.btnRecordAct);
            this.Controls.Add(this.txtMetric3);
            this.Controls.Add(this.txtMetric2);
            this.Controls.Add(this.lblMetric3);
            this.Controls.Add(this.lblMetric2);
            this.Controls.Add(this.txtMetric1);
            this.Controls.Add(this.lblMetric1);
            this.Controls.Add(this.cmbAct);
            this.Controls.Add(this.lblSelectAct);
            this.Controls.Add(this.lblTitle);
            this.Name = "Activities";
            this.Text = "Activities :";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSelectAct;
        private System.Windows.Forms.ComboBox cmbAct;
        private System.Windows.Forms.Label lblMetric1;
        private System.Windows.Forms.TextBox txtMetric1;
        private System.Windows.Forms.Label lblMetric2;
        private System.Windows.Forms.Label lblMetric3;
        private System.Windows.Forms.TextBox txtMetric2;
        private System.Windows.Forms.TextBox txtMetric3;
        private System.Windows.Forms.Button btnRecordAct;
        private System.Windows.Forms.Label lblCalResult;
        private System.Windows.Forms.Button btnBackToDash;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}