namespace WinFormsApp18
{
    partial class dasboard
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
            btnregisterstudent = new Button();
            btnsudentlist = new Button();
            SuspendLayout();
            // 
            // btnregisterstudent
            // 
            btnregisterstudent.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnregisterstudent.Location = new Point(105, 182);
            btnregisterstudent.Name = "btnregisterstudent";
            btnregisterstudent.Size = new Size(291, 87);
            btnregisterstudent.TabIndex = 0;
            btnregisterstudent.Text = "REGISTER STUDENT";
            btnregisterstudent.UseVisualStyleBackColor = true;
            // 
            // btnsudentlist
            // 
            btnsudentlist.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnsudentlist.Location = new Point(541, 182);
            btnsudentlist.Name = "btnsudentlist";
            btnsudentlist.Size = new Size(291, 87);
            btnsudentlist.TabIndex = 1;
            btnsudentlist.Text = "STUDENT LIST";
            btnsudentlist.UseVisualStyleBackColor = true;
            // 
            // dasboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 488);
            Controls.Add(btnsudentlist);
            Controls.Add(btnregisterstudent);
            Name = "dasboard";
            Text = "dasboard";
            ResumeLayout(false);
        }

        #endregion

        private Button btnregisterstudent;
        private Button btnsudentlist;
    }
}