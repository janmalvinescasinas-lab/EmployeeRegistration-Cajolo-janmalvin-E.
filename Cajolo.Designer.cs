namespace WindowsFormsApplication45
{
    partial class Form1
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.abcSave = new System.Windows.Forms.Button();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.abcDepartment = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.abcID = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.abcName = new System.Windows.Forms.Label();
            this.abcUpload = new System.Windows.Forms.Button();
            this.tabPage1 = new System.Windows.Forms.TabControl();
            this.abcRegistration = new System.Windows.Forms.TabPage();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.abcPreview = new System.Windows.Forms.TabPage();
            this.panel1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.abcRegistration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::WindowsFormsApplication45.Properties.Resources.Jellyfish;
            this.panel1.Controls.Add(this.progressBar1);
            this.panel1.Controls.Add(this.abcSave);
            this.panel1.Controls.Add(this.textBox3);
            this.panel1.Controls.Add(this.abcDepartment);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.abcID);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.abcName);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(796, 192);
            this.panel1.TabIndex = 0;
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(56, 158);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(717, 23);
            this.progressBar1.TabIndex = 14;
            // 
            // abcSave
            // 
            this.abcSave.Location = new System.Drawing.Point(512, 129);
            this.abcSave.Name = "abcSave";
            this.abcSave.Size = new System.Drawing.Size(75, 23);
            this.abcSave.TabIndex = 12;
            this.abcSave.Text = "SAVE";
            this.abcSave.UseVisualStyleBackColor = true;
            this.abcSave.Click += new System.EventHandler(this.abcSave_Click);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(185, 94);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 11;
            // 
            // abcDepartment
            // 
            this.abcDepartment.AutoSize = true;
            this.abcDepartment.Location = new System.Drawing.Point(22, 94);
            this.abcDepartment.Name = "abcDepartment";
            this.abcDepartment.Size = new System.Drawing.Size(146, 13);
            this.abcDepartment.TabIndex = 10;
            this.abcDepartment.Text = "EMPLOYEE DEPARTMENT:";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(122, 58);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 9;
            // 
            // abcID
            // 
            this.abcID.AutoSize = true;
            this.abcID.Location = new System.Drawing.Point(19, 58);
            this.abcID.Name = "abcID";
            this.abcID.Size = new System.Drawing.Size(82, 13);
            this.abcID.TabIndex = 8;
            this.abcID.Text = "EMPLOYEE ID:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(122, 17);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 7;
            // 
            // abcName
            // 
            this.abcName.AutoSize = true;
            this.abcName.Location = new System.Drawing.Point(16, 17);
            this.abcName.Name = "abcName";
            this.abcName.Size = new System.Drawing.Size(102, 13);
            this.abcName.TabIndex = 2;
            this.abcName.Text = "EMPLOYEE NAME:";
            // 
            // abcUpload
            // 
            this.abcUpload.Location = new System.Drawing.Point(396, 18);
            this.abcUpload.Name = "abcUpload";
            this.abcUpload.Size = new System.Drawing.Size(75, 23);
            this.abcUpload.TabIndex = 13;
            this.abcUpload.Text = "UPLOAD";
            this.abcUpload.UseVisualStyleBackColor = true;
            this.abcUpload.Click += new System.EventHandler(this.abcUpload_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.abcRegistration);
            this.tabPage1.Controls.Add(this.abcPreview);
            this.tabPage1.Location = new System.Drawing.Point(12, 238);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.SelectedIndex = 0;
            this.tabPage1.Size = new System.Drawing.Size(773, 241);
            this.tabPage1.TabIndex = 1;
            // 
            // abcRegistration
            // 
            this.abcRegistration.BackgroundImage = global::WindowsFormsApplication45.Properties.Resources.Tulips;
            this.abcRegistration.Controls.Add(this.pictureBox1);
            this.abcRegistration.Controls.Add(this.abcUpload);
            this.abcRegistration.Location = new System.Drawing.Point(4, 22);
            this.abcRegistration.Name = "abcRegistration";
            this.abcRegistration.Padding = new System.Windows.Forms.Padding(3);
            this.abcRegistration.Size = new System.Drawing.Size(765, 215);
            this.abcRegistration.TabIndex = 0;
            this.abcRegistration.Text = "Registration";
            this.abcRegistration.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Location = new System.Drawing.Point(21, 6);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(273, 193);
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // abcPreview
            // 
            this.abcPreview.Location = new System.Drawing.Point(4, 22);
            this.abcPreview.Name = "abcPreview";
            this.abcPreview.Padding = new System.Windows.Forms.Padding(3);
            this.abcPreview.Size = new System.Drawing.Size(765, 215);
            this.abcPreview.TabIndex = 1;
            this.abcPreview.Text = "Preview";
            this.abcPreview.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(833, 487);
            this.Controls.Add(this.tabPage1);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.abcRegistration.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Button abcUpload;
        private System.Windows.Forms.Button abcSave;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label abcDepartment;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label abcID;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label abcName;
        private System.Windows.Forms.TabControl tabPage1;
        private System.Windows.Forms.TabPage abcRegistration;
        private System.Windows.Forms.TabPage abcPreview;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

