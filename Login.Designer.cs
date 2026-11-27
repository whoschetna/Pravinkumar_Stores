namespace Pravinkumar_Stores
{
    partial class Login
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
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_pswrd = new System.Windows.Forms.Label();
            this.tb_username = new System.Windows.Forms.TextBox();
            this.tb_pswrd = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_username.Location = new System.Drawing.Point(125, 126);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(145, 29);
            this.lbl_username.TabIndex = 20;
            this.lbl_username.Text = "Username:-";
            this.lbl_username.Click += new System.EventHandler(this.lbl_sup_Click);
            // 
            // lbl_pswrd
            // 
            this.lbl_pswrd.AutoSize = true;
            this.lbl_pswrd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pswrd.Location = new System.Drawing.Point(131, 211);
            this.lbl_pswrd.Name = "lbl_pswrd";
            this.lbl_pswrd.Size = new System.Drawing.Size(139, 29);
            this.lbl_pswrd.TabIndex = 21;
            this.lbl_pswrd.Text = "Password:-";
            // 
            // tb_username
            // 
            this.tb_username.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_username.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_username.Location = new System.Drawing.Point(276, 123);
            this.tb_username.Name = "tb_username";
            this.tb_username.Size = new System.Drawing.Size(295, 36);
            this.tb_username.TabIndex = 1;
            // 
            // tb_pswrd
            // 
            this.tb_pswrd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tb_pswrd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_pswrd.Location = new System.Drawing.Point(276, 208);
            this.tb_pswrd.Name = "tb_pswrd";
            this.tb_pswrd.PasswordChar = '*';
            this.tb_pswrd.Size = new System.Drawing.Size(295, 36);
            this.tb_pswrd.TabIndex = 2;
            // 
            // btn_login
            // 
            this.btn_login.BackColor = System.Drawing.Color.WhiteSmoke;
            this.btn_login.FlatAppearance.BorderSize = 3;
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_login.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_login.Location = new System.Drawing.Point(276, 306);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(147, 49);
            this.btn_login.TabIndex = 3;
            this.btn_login.Text = "Login";
            this.btn_login.UseVisualStyleBackColor = false;
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(730, 472);
            this.Controls.Add(this.btn_login);
            this.Controls.Add(this.tb_pswrd);
            this.Controls.Add(this.tb_username);
            this.Controls.Add(this.lbl_pswrd);
            this.Controls.Add(this.lbl_username);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.Login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.Label lbl_pswrd;
        private System.Windows.Forms.TextBox tb_username;
        private System.Windows.Forms.TextBox tb_pswrd;
        private System.Windows.Forms.Button btn_login;
    }
}