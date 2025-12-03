namespace PageStation
{
    partial class anggota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(anggota));
            this.pictureRegister = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupRegister = new System.Windows.Forms.GroupBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.lblNama = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureRegister)).BeginInit();
            this.groupRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureRegister
            // 
            this.pictureRegister.BackColor = System.Drawing.Color.Transparent;
            this.pictureRegister.Image = ((System.Drawing.Image)(resources.GetObject("pictureRegister.Image")));
            this.pictureRegister.Location = new System.Drawing.Point(51, 41);
            this.pictureRegister.Name = "pictureRegister";
            this.pictureRegister.Size = new System.Drawing.Size(108, 100);
            this.pictureRegister.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureRegister.TabIndex = 0;
            this.pictureRegister.TabStop = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("News706 BT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(187, 78);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(330, 34);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "REGISTER ACCOUNT";
            // 
            // groupRegister
            // 
            this.groupRegister.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupRegister.Controls.Add(this.txtPassword);
            this.groupRegister.Controls.Add(this.txtUsername);
            this.groupRegister.Controls.Add(this.txtNama);
            this.groupRegister.Controls.Add(this.btnBack);
            this.groupRegister.Controls.Add(this.btnRegister);
            this.groupRegister.Controls.Add(this.lblNama);
            this.groupRegister.Controls.Add(this.lblPassword);
            this.groupRegister.Controls.Add(this.lblUsername);
            this.groupRegister.Font = new System.Drawing.Font("News706 BT", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupRegister.Location = new System.Drawing.Point(51, 202);
            this.groupRegister.Name = "groupRegister";
            this.groupRegister.Size = new System.Drawing.Size(485, 353);
            this.groupRegister.TabIndex = 2;
            this.groupRegister.TabStop = false;
            this.groupRegister.Text = "Create New Account";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(257, 186);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(180, 34);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(257, 127);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(180, 34);
            this.txtUsername.TabIndex = 6;
            // 
            // txtNama
            // 
            this.txtNama.Location = new System.Drawing.Point(257, 66);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(180, 34);
            this.txtNama.TabIndex = 5;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(294, 265);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(160, 38);
            this.btnBack.TabIndex = 4;
            this.btnBack.Text = "Back to login";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(33, 265);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(130, 38);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblNama
            // 
            this.lblNama.AutoSize = true;
            this.lblNama.Font = new System.Drawing.Font("News706 BT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNama.Location = new System.Drawing.Point(66, 71);
            this.lblNama.Name = "lblNama";
            this.lblNama.Size = new System.Drawing.Size(77, 24);
            this.lblNama.TabIndex = 2;
            this.lblNama.Text = "Nama :";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("News706 BT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPassword.Location = new System.Drawing.Point(66, 196);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new System.Drawing.Size(115, 24);
            this.lblPassword.TabIndex = 1;
            this.lblPassword.Text = "Password :";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("News706 BT", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.Location = new System.Drawing.Point(62, 132);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(119, 24);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Username :";
            // 
            // anggota
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(597, 608);
            this.Controls.Add(this.groupRegister);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pictureRegister);
            this.Name = "anggota";
            this.Text = "anggota";
            ((System.ComponentModel.ISupportInitialize)(this.pictureRegister)).EndInit();
            this.groupRegister.ResumeLayout(false);
            this.groupRegister.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureRegister;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupRegister;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnRegister;
    }
}