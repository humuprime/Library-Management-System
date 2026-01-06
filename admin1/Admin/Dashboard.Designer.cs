namespace admin1
{
    partial class Dashboard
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
            this.lbldashboard = new System.Windows.Forms.Label();
            this.btnaddbook = new System.Windows.Forms.Button();
            this.btnupdatebook = new System.Windows.Forms.Button();
            this.btndeletebook = new System.Windows.Forms.Button();
            this.btnmanagecategories = new System.Windows.Forms.Button();
            this.btnadduser = new System.Windows.Forms.Button();
            this.btnupdateuser = new System.Windows.Forms.Button();
            this.btndeleteuser = new System.Windows.Forms.Button();
            this.btnissuedbook = new System.Windows.Forms.Button();
            this.btnviewreports = new System.Windows.Forms.Button();
            this.btnsystemsetting = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbldashboard
            // 
            this.lbldashboard.AutoSize = true;
            this.lbldashboard.Location = new System.Drawing.Point(374, 50);
            this.lbldashboard.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbldashboard.Name = "lbldashboard";
            this.lbldashboard.Size = new System.Drawing.Size(124, 20);
            this.lbldashboard.TabIndex = 0;
            this.lbldashboard.Text = "Welcome Admin";
            // 
            // btnaddbook
            // 
            this.btnaddbook.Location = new System.Drawing.Point(75, 151);
            this.btnaddbook.Name = "btnaddbook";
            this.btnaddbook.Size = new System.Drawing.Size(137, 32);
            this.btnaddbook.TabIndex = 1;
            this.btnaddbook.Text = "Add Book";
            this.btnaddbook.UseVisualStyleBackColor = true;
            this.btnaddbook.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnupdatebook
            // 
            this.btnupdatebook.Location = new System.Drawing.Point(284, 151);
            this.btnupdatebook.Name = "btnupdatebook";
            this.btnupdatebook.Size = new System.Drawing.Size(142, 32);
            this.btnupdatebook.TabIndex = 2;
            this.btnupdatebook.Text = "Update Book";
            this.btnupdatebook.UseVisualStyleBackColor = true;
            this.btnupdatebook.Click += new System.EventHandler(this.btnupdatebook_Click);
            // 
            // btndeletebook
            // 
            this.btndeletebook.Location = new System.Drawing.Point(501, 151);
            this.btndeletebook.Name = "btndeletebook";
            this.btndeletebook.Size = new System.Drawing.Size(118, 32);
            this.btndeletebook.TabIndex = 3;
            this.btndeletebook.Text = "Delete Book";
            this.btndeletebook.UseVisualStyleBackColor = true;
            this.btndeletebook.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnmanagecategories
            // 
            this.btnmanagecategories.Location = new System.Drawing.Point(75, 249);
            this.btnmanagecategories.Name = "btnmanagecategories";
            this.btnmanagecategories.Size = new System.Drawing.Size(166, 35);
            this.btnmanagecategories.TabIndex = 4;
            this.btnmanagecategories.Text = "Manage Categories";
            this.btnmanagecategories.UseVisualStyleBackColor = true;
            this.btnmanagecategories.Click += new System.EventHandler(this.btnmanagecategories_Click);
            // 
            // btnadduser
            // 
            this.btnadduser.Location = new System.Drawing.Point(284, 249);
            this.btnadduser.Name = "btnadduser";
            this.btnadduser.Size = new System.Drawing.Size(142, 35);
            this.btnadduser.TabIndex = 5;
            this.btnadduser.Text = "Add User";
            this.btnadduser.UseVisualStyleBackColor = true;
            // 
            // btnupdateuser
            // 
            this.btnupdateuser.Location = new System.Drawing.Point(501, 246);
            this.btnupdateuser.Name = "btnupdateuser";
            this.btnupdateuser.Size = new System.Drawing.Size(118, 38);
            this.btnupdateuser.TabIndex = 6;
            this.btnupdateuser.Text = "Update User";
            this.btnupdateuser.UseVisualStyleBackColor = true;
            // 
            // btndeleteuser
            // 
            this.btndeleteuser.Location = new System.Drawing.Point(75, 343);
            this.btndeleteuser.Name = "btndeleteuser";
            this.btndeleteuser.Size = new System.Drawing.Size(137, 33);
            this.btndeleteuser.TabIndex = 7;
            this.btndeleteuser.Text = "Delete User";
            this.btndeleteuser.UseVisualStyleBackColor = true;
            // 
            // btnissuedbook
            // 
            this.btnissuedbook.Location = new System.Drawing.Point(284, 343);
            this.btnissuedbook.Name = "btnissuedbook";
            this.btnissuedbook.Size = new System.Drawing.Size(156, 33);
            this.btnissuedbook.TabIndex = 8;
            this.btnissuedbook.Text = "View Issued Books";
            this.btnissuedbook.UseVisualStyleBackColor = true;
            // 
            // btnviewreports
            // 
            this.btnviewreports.Location = new System.Drawing.Point(501, 343);
            this.btnviewreports.Name = "btnviewreports";
            this.btnviewreports.Size = new System.Drawing.Size(118, 33);
            this.btnviewreports.TabIndex = 9;
            this.btnviewreports.Text = "View Reports";
            this.btnviewreports.UseVisualStyleBackColor = true;
            // 
            // btnsystemsetting
            // 
            this.btnsystemsetting.Location = new System.Drawing.Point(75, 423);
            this.btnsystemsetting.Name = "btnsystemsetting";
            this.btnsystemsetting.Size = new System.Drawing.Size(137, 36);
            this.btnsystemsetting.TabIndex = 10;
            this.btnsystemsetting.Text = "System Setting";
            this.btnsystemsetting.UseVisualStyleBackColor = true;
            // 
            // btnlogout
            // 
            this.btnlogout.Location = new System.Drawing.Point(284, 423);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(156, 36);
            this.btnlogout.TabIndex = 11;
            this.btnlogout.Text = "logout";
            this.btnlogout.UseVisualStyleBackColor = true;
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.btnsystemsetting);
            this.Controls.Add(this.btnviewreports);
            this.Controls.Add(this.btnissuedbook);
            this.Controls.Add(this.btndeleteuser);
            this.Controls.Add(this.btnupdateuser);
            this.Controls.Add(this.btnadduser);
            this.Controls.Add(this.btnmanagecategories);
            this.Controls.Add(this.btndeletebook);
            this.Controls.Add(this.btnupdatebook);
            this.Controls.Add(this.btnaddbook);
            this.Controls.Add(this.lbldashboard);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Dashboard";
            this.Text = "Dashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbldashboard;
        private System.Windows.Forms.Button btnaddbook;
        private System.Windows.Forms.Button btnupdatebook;
        private System.Windows.Forms.Button btndeletebook;
        private System.Windows.Forms.Button btnmanagecategories;
        private System.Windows.Forms.Button btnadduser;
        private System.Windows.Forms.Button btnupdateuser;
        private System.Windows.Forms.Button btndeleteuser;
        private System.Windows.Forms.Button btnissuedbook;
        private System.Windows.Forms.Button btnviewreports;
        private System.Windows.Forms.Button btnsystemsetting;
        private System.Windows.Forms.Button btnlogout;
    }
}