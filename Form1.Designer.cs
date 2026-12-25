namespace School_Management_System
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
            this.txtpass = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.btnlogin = new System.Windows.Forms.Button();
            this.link = new System.Windows.Forms.LinkLabel();
            this.lbPass = new System.Windows.Forms.Label();
            this.lbname = new System.Windows.Forms.Label();
            this.lbename = new System.Windows.Forms.Label();
            this.lbepass = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtpass
            // 
            this.txtpass.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpass.Location = new System.Drawing.Point(465, 280);
            this.txtpass.Name = "txtpass";
            this.txtpass.PasswordChar = '*';
            this.txtpass.Size = new System.Drawing.Size(174, 33);
            this.txtpass.TabIndex = 12;
            // 
            // txtname
            // 
            this.txtname.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtname.Location = new System.Drawing.Point(465, 233);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(174, 34);
            this.txtname.TabIndex = 11;
            // 
            // btnlogin
            // 
            this.btnlogin.BackColor = System.Drawing.SystemColors.Info;
            this.btnlogin.Font = new System.Drawing.Font("Perpetua Titling MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.ForeColor = System.Drawing.Color.Brown;
            this.btnlogin.Location = new System.Drawing.Point(613, 329);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(113, 50);
            this.btnlogin.TabIndex = 10;
            this.btnlogin.Text = "Login";
            this.btnlogin.UseVisualStyleBackColor = false;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // link
            // 
            this.link.AutoSize = true;
            this.link.BackColor = System.Drawing.Color.Transparent;
            this.link.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.link.Location = new System.Drawing.Point(476, 349);
            this.link.Name = "link";
            this.link.Size = new System.Drawing.Size(74, 16);
            this.link.TabIndex = 9;
            this.link.TabStop = true;
            this.link.Text = "Or sign up?";
            this.link.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.link_LinkClicked);
            // 
            // lbPass
            // 
            this.lbPass.AutoSize = true;
            this.lbPass.BackColor = System.Drawing.Color.Transparent;
            this.lbPass.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbPass.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lbPass.Location = new System.Drawing.Point(317, 288);
            this.lbPass.Name = "lbPass";
            this.lbPass.Size = new System.Drawing.Size(141, 27);
            this.lbPass.TabIndex = 8;
            this.lbPass.Text = "PASSWORD :";
            // 
            // lbname
            // 
            this.lbname.AutoSize = true;
            this.lbname.BackColor = System.Drawing.Color.Transparent;
            this.lbname.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbname.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lbname.Location = new System.Drawing.Point(317, 241);
            this.lbname.Name = "lbname";
            this.lbname.Size = new System.Drawing.Size(87, 27);
            this.lbname.TabIndex = 7;
            this.lbname.Text = "NAME :";
            // 
            // lbename
            // 
            this.lbename.AutoSize = true;
            this.lbename.BackColor = System.Drawing.Color.Transparent;
            this.lbename.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbename.ForeColor = System.Drawing.Color.IndianRed;
            this.lbename.Location = new System.Drawing.Point(698, 246);
            this.lbename.Name = "lbename";
            this.lbename.Size = new System.Drawing.Size(86, 16);
            this.lbename.TabIndex = 49;
            this.lbename.Text = "Error Name";
            // 
            // lbepass
            // 
            this.lbepass.AutoSize = true;
            this.lbepass.BackColor = System.Drawing.Color.Transparent;
            this.lbepass.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbepass.ForeColor = System.Drawing.Color.IndianRed;
            this.lbepass.Location = new System.Drawing.Point(698, 289);
            this.lbepass.Name = "lbepass";
            this.lbepass.Size = new System.Drawing.Size(113, 16);
            this.lbepass.TabIndex = 50;
            this.lbepass.Text = "Error Password";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::School_Management_System.Properties.Resources.WhatsApp_Image_2026_12_24_at_10_02_34_PM;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.lbepass);
            this.Controls.Add(this.lbename);
            this.Controls.Add(this.txtpass);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.link);
            this.Controls.Add(this.lbPass);
            this.Controls.Add(this.lbname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtpass;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.LinkLabel link;
        private System.Windows.Forms.Label lbPass;
        private System.Windows.Forms.Label lbname;
        private System.Windows.Forms.Label lbename;
        private System.Windows.Forms.Label lbepass;
    }
}

