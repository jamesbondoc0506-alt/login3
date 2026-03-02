namespace WinFormsApp18
{
    partial class login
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            txtusername = new Label();
            txtpassword = new Label();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(419, 241);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(297, 29);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(419, 290);
            textBox2.Margin = new Padding(4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(297, 29);
            textBox2.TabIndex = 1;
            // 
            // txtusername
            // 
            txtusername.AutoSize = true;
            txtusername.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtusername.Location = new Point(320, 244);
            txtusername.Margin = new Padding(4, 0, 4, 0);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(91, 21);
            txtusername.TabIndex = 2;
            txtusername.Text = "Username:";
            txtusername.Click += username_Click;
            // 
            // txtpassword
            // 
            txtpassword.AutoSize = true;
            txtpassword.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtpassword.Location = new Point(320, 298);
            txtpassword.Margin = new Padding(4, 0, 4, 0);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(86, 21);
            txtpassword.TabIndex = 3;
            txtpassword.Text = "Password:";
            txtpassword.Click += password_Click;
            // 
            // btnlogin
            // 
            btnlogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnlogin.Location = new Point(419, 342);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(297, 48);
            btnlogin.TabIndex = 4;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1084, 662);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "login";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Label txtusername;
        private Label txtpassword;
        private Button btnlogin;
    }
}