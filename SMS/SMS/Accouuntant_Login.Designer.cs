namespace SMS
{
    partial class Accouuntant_Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Accouuntant_Login));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtuname = new System.Windows.Forms.TextBox();
            this.txtpass = new System.Windows.Forms.TextBox();
            this.lvlerrormsg1 = new System.Windows.Forms.Label();
            this.lvlerrormsg2 = new System.Windows.Forms.Label();
            this.btnacclogin = new System.Windows.Forms.Button();
            this.linklvlforgotpass = new System.Windows.Forms.LinkLabel();
            this.linklvlbacktouser = new System.Windows.Forms.LinkLabel();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(564, 264);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "User Name :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(564, 318);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password :";
            // 
            // txtuname
            // 
            this.txtuname.Location = new System.Drawing.Point(663, 264);
            this.txtuname.Name = "txtuname";
            this.txtuname.Size = new System.Drawing.Size(286, 22);
            this.txtuname.TabIndex = 2;
            // 
            // txtpass
            // 
            this.txtpass.Location = new System.Drawing.Point(663, 318);
            this.txtpass.Name = "txtpass";
            this.txtpass.Size = new System.Drawing.Size(286, 22);
            this.txtpass.TabIndex = 3;
            // 
            // lvlerrormsg1
            // 
            this.lvlerrormsg1.AutoSize = true;
            this.lvlerrormsg1.ForeColor = System.Drawing.Color.Red;
            this.lvlerrormsg1.Location = new System.Drawing.Point(675, 289);
            this.lvlerrormsg1.Name = "lvlerrormsg1";
            this.lvlerrormsg1.Size = new System.Drawing.Size(0, 16);
            this.lvlerrormsg1.TabIndex = 4;
            // 
            // lvlerrormsg2
            // 
            this.lvlerrormsg2.AutoSize = true;
            this.lvlerrormsg2.ForeColor = System.Drawing.Color.Red;
            this.lvlerrormsg2.Location = new System.Drawing.Point(675, 343);
            this.lvlerrormsg2.Name = "lvlerrormsg2";
            this.lvlerrormsg2.Size = new System.Drawing.Size(0, 16);
            this.lvlerrormsg2.TabIndex = 5;
            // 
            // btnacclogin
            // 
            this.btnacclogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnacclogin.ForeColor = System.Drawing.Color.Black;
            this.btnacclogin.Location = new System.Drawing.Point(568, 423);
            this.btnacclogin.Name = "btnacclogin";
            this.btnacclogin.Size = new System.Drawing.Size(133, 47);
            this.btnacclogin.TabIndex = 6;
            this.btnacclogin.Text = "Login";
            this.btnacclogin.UseVisualStyleBackColor = false;
            this.btnacclogin.Click += new System.EventHandler(this.btnacclogin_Click);
            // 
            // linklvlforgotpass
            // 
            this.linklvlforgotpass.AutoSize = true;
            this.linklvlforgotpass.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklvlforgotpass.Location = new System.Drawing.Point(565, 386);
            this.linklvlforgotpass.Name = "linklvlforgotpass";
            this.linklvlforgotpass.Size = new System.Drawing.Size(111, 17);
            this.linklvlforgotpass.TabIndex = 7;
            this.linklvlforgotpass.TabStop = true;
            this.linklvlforgotpass.Text = "Forgot Password";
            // 
            // linklvlbacktouser
            // 
            this.linklvlbacktouser.AutoSize = true;
            this.linklvlbacktouser.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklvlbacktouser.Location = new System.Drawing.Point(772, 386);
            this.linklvlbacktouser.Name = "linklvlbacktouser";
            this.linklvlbacktouser.Size = new System.Drawing.Size(177, 17);
            this.linklvlbacktouser.TabIndex = 8;
            this.linklvlbacktouser.TabStop = true;
            this.linklvlbacktouser.Text = "Back To User Selection Page";
            this.linklvlbacktouser.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklvlbacktouser_LinkClicked);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(797, 423);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(152, 47);
            this.button2.TabIndex = 10;
            this.button2.Text = "Create a new Account";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Accouuntant_Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.linklvlbacktouser);
            this.Controls.Add(this.linklvlforgotpass);
            this.Controls.Add(this.btnacclogin);
            this.Controls.Add(this.lvlerrormsg2);
            this.Controls.Add(this.lvlerrormsg1);
            this.Controls.Add(this.txtpass);
            this.Controls.Add(this.txtuname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Accouuntant_Login";
            this.Text = "Accouuntant_Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtuname;
        private System.Windows.Forms.TextBox txtpass;
        private System.Windows.Forms.Label lvlerrormsg1;
        private System.Windows.Forms.Label lvlerrormsg2;
        private System.Windows.Forms.Button btnacclogin;
        private System.Windows.Forms.LinkLabel linklvlforgotpass;
        private System.Windows.Forms.LinkLabel linklvlbacktouser;
        private System.Windows.Forms.Button button2;
    }
}