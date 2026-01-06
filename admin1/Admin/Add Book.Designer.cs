namespace admin1
{
    partial class addbook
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
            this.lblbooktitle = new System.Windows.Forms.Label();
            this.lblauthor = new System.Windows.Forms.Label();
            this.lblpublisher = new System.Windows.Forms.Label();
            this.lblcategory = new System.Windows.Forms.Label();
            this.lblquantity = new System.Windows.Forms.Label();
            this.txtbooktitle = new System.Windows.Forms.TextBox();
            this.txtauthor = new System.Windows.Forms.TextBox();
            this.txtpublisher = new System.Windows.Forms.TextBox();
            this.txtquantity = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnback = new System.Windows.Forms.Button();
            this.cmbcategory = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblbooktitle
            // 
            this.lblbooktitle.AutoSize = true;
            this.lblbooktitle.Location = new System.Drawing.Point(110, 87);
            this.lblbooktitle.Name = "lblbooktitle";
            this.lblbooktitle.Size = new System.Drawing.Size(58, 13);
            this.lblbooktitle.TabIndex = 0;
            this.lblbooktitle.Text = "Book Title:";
            this.lblbooktitle.Click += new System.EventHandler(this.lblbooktitle_Click);
            // 
            // lblauthor
            // 
            this.lblauthor.AutoSize = true;
            this.lblauthor.Location = new System.Drawing.Point(110, 131);
            this.lblauthor.Name = "lblauthor";
            this.lblauthor.Size = new System.Drawing.Size(41, 13);
            this.lblauthor.TabIndex = 1;
            this.lblauthor.Text = "Author:";
            // 
            // lblpublisher
            // 
            this.lblpublisher.AutoSize = true;
            this.lblpublisher.Location = new System.Drawing.Point(110, 172);
            this.lblpublisher.Name = "lblpublisher";
            this.lblpublisher.Size = new System.Drawing.Size(53, 13);
            this.lblpublisher.TabIndex = 2;
            this.lblpublisher.Text = "Publisher:";
            // 
            // lblcategory
            // 
            this.lblcategory.AutoSize = true;
            this.lblcategory.Location = new System.Drawing.Point(110, 224);
            this.lblcategory.Name = "lblcategory";
            this.lblcategory.Size = new System.Drawing.Size(52, 13);
            this.lblcategory.TabIndex = 3;
            this.lblcategory.Text = "Category:";
            // 
            // lblquantity
            // 
            this.lblquantity.AutoSize = true;
            this.lblquantity.Location = new System.Drawing.Point(110, 269);
            this.lblquantity.Name = "lblquantity";
            this.lblquantity.Size = new System.Drawing.Size(49, 13);
            this.lblquantity.TabIndex = 4;
            this.lblquantity.Text = "Quantity:";
            // 
            // txtbooktitle
            // 
            this.txtbooktitle.Location = new System.Drawing.Point(213, 87);
            this.txtbooktitle.Name = "txtbooktitle";
            this.txtbooktitle.Size = new System.Drawing.Size(100, 20);
            this.txtbooktitle.TabIndex = 5;
            // 
            // txtauthor
            // 
            this.txtauthor.Location = new System.Drawing.Point(213, 131);
            this.txtauthor.Name = "txtauthor";
            this.txtauthor.Size = new System.Drawing.Size(100, 20);
            this.txtauthor.TabIndex = 6;
            // 
            // txtpublisher
            // 
            this.txtpublisher.Location = new System.Drawing.Point(213, 172);
            this.txtpublisher.Name = "txtpublisher";
            this.txtpublisher.Size = new System.Drawing.Size(100, 20);
            this.txtpublisher.TabIndex = 7;
            // 
            // txtquantity
            // 
            this.txtquantity.Location = new System.Drawing.Point(213, 269);
            this.txtquantity.Name = "txtquantity";
            this.txtquantity.Size = new System.Drawing.Size(100, 20);
            this.txtquantity.TabIndex = 9;
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(182, 356);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(75, 23);
            this.btnsave.TabIndex = 10;
            this.btnsave.Text = "Save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnback
            // 
            this.btnback.Location = new System.Drawing.Point(364, 356);
            this.btnback.Name = "btnback";
            this.btnback.Size = new System.Drawing.Size(75, 23);
            this.btnback.TabIndex = 11;
            this.btnback.Text = "Back";
            this.btnback.UseVisualStyleBackColor = true;
            this.btnback.Click += new System.EventHandler(this.btnback_Click);
            // 
            // cmbcategory
            // 
            this.cmbcategory.FormattingEnabled = true;
            this.cmbcategory.Location = new System.Drawing.Point(213, 224);
            this.cmbcategory.Name = "cmbcategory";
            this.cmbcategory.Size = new System.Drawing.Size(121, 21);
            this.cmbcategory.TabIndex = 12;
            // 
            // addbook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbcategory);
            this.Controls.Add(this.btnback);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtquantity);
            this.Controls.Add(this.txtpublisher);
            this.Controls.Add(this.txtauthor);
            this.Controls.Add(this.txtbooktitle);
            this.Controls.Add(this.lblquantity);
            this.Controls.Add(this.lblcategory);
            this.Controls.Add(this.lblpublisher);
            this.Controls.Add(this.lblauthor);
            this.Controls.Add(this.lblbooktitle);
            this.Name = "addbook";
            this.Text = "Add Book";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblbooktitle;
        private System.Windows.Forms.Label lblauthor;
        private System.Windows.Forms.Label lblpublisher;
        private System.Windows.Forms.Label lblcategory;
        private System.Windows.Forms.Label lblquantity;
        private System.Windows.Forms.TextBox txtbooktitle;
        private System.Windows.Forms.TextBox txtauthor;
        private System.Windows.Forms.TextBox txtpublisher;
        private System.Windows.Forms.TextBox txtquantity;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btnback;
        private System.Windows.Forms.ComboBox cmbcategory;
    }
}