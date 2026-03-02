namespace WinFormsApp18
{
    partial class RegisterStudent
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
            REGSTUDENTINFO = new Label();
            firstname = new Label();
            lastname = new Label();
            course = new Label();
            section = new Label();
            age = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox3 = new TextBox();
            btnsaverecord = new Button();
            SuspendLayout();
            // 
            // REGSTUDENTINFO
            // 
            REGSTUDENTINFO.AutoSize = true;
            REGSTUDENTINFO.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            REGSTUDENTINFO.Location = new Point(233, 52);
            REGSTUDENTINFO.Name = "REGSTUDENTINFO";
            REGSTUDENTINFO.Size = new Size(317, 25);
            REGSTUDENTINFO.TabIndex = 0;
            REGSTUDENTINFO.Text = "REGISTER STUDENT INFORMATION";
            // 
            // firstname
            // 
            firstname.AutoSize = true;
            firstname.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            firstname.Location = new Point(233, 122);
            firstname.Name = "firstname";
            firstname.Size = new Size(96, 21);
            firstname.TabIndex = 1;
            firstname.Text = "First Name:";
            firstname.Click += firstname_Click;
            // 
            // lastname
            // 
            lastname.AutoSize = true;
            lastname.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lastname.Location = new Point(233, 178);
            lastname.Name = "lastname";
            lastname.Size = new Size(94, 21);
            lastname.TabIndex = 2;
            lastname.Text = "Last Name:";
            lastname.Click += label1_Click;
            // 
            // course
            // 
            course.AutoSize = true;
            course.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            course.Location = new Point(231, 223);
            course.Name = "course";
            course.Size = new Size(66, 21);
            course.TabIndex = 3;
            course.Text = "Course:";
            // 
            // section
            // 
            section.AutoSize = true;
            section.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            section.Location = new Point(231, 276);
            section.Name = "section";
            section.Size = new Size(71, 21);
            section.TabIndex = 4;
            section.Text = "Section:";
            // 
            // age
            // 
            age.AutoSize = true;
            age.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            age.Location = new Point(233, 323);
            age.Name = "age";
            age.Size = new Size(44, 21);
            age.TabIndex = 5;
            age.Text = "Age:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(339, 118);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(172, 25);
            textBox1.TabIndex = 6;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(339, 178);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(172, 25);
            textBox2.TabIndex = 7;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 10F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(339, 223);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(172, 25);
            comboBox1.TabIndex = 8;
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 10F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(339, 276);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(172, 25);
            comboBox2.TabIndex = 9;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 10F);
            textBox3.Location = new Point(339, 319);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(172, 25);
            textBox3.TabIndex = 10;
            // 
            // btnsaverecord
            // 
            btnsaverecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnsaverecord.Location = new Point(339, 364);
            btnsaverecord.Name = "btnsaverecord";
            btnsaverecord.Size = new Size(151, 31);
            btnsaverecord.TabIndex = 11;
            btnsaverecord.Text = "SAVE RECORD";
            btnsaverecord.UseVisualStyleBackColor = true;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnsaverecord);
            Controls.Add(textBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(age);
            Controls.Add(section);
            Controls.Add(course);
            Controls.Add(lastname);
            Controls.Add(firstname);
            Controls.Add(REGSTUDENTINFO);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label REGSTUDENTINFO;
        private Label firstname;
        private Label lastname;
        private Label course;
        private Label section;
        private Label age;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox3;
        private Button btnsaverecord;
    }
}