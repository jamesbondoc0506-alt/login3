using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp18
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void username_Click(object sender, EventArgs e)
        {

        }

        private void password_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            //Get username and password from the textboxes, remove extra space
            string username = txtusername.Text.Trim();
            string password = txtpassword.Text.Trim();
            //Check if username or password is empty
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return; //Stop the login process / program
            }
            //Create database connection
            DBConnect db = new DBConnect();

            try
            {
                db.Open(); //Open database
                           //SQL Query to count matching username and password
                string query = "SELECT COUNT(*) FROM user WHERE " +
                    "username=@username AND password=@password";
                //Create the SQL Command and store to the variable named cmd
                MySql.Data.MySqlClient.MySqlCommand cmd =
                 new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                //Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute cmd and get the result using the variable count
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                cmd.Dispose(); //Release command resources
                               //if 1 record found, successful login
                if (count == 1)
                {
                    //Success login
                    MessageBox.Show("login Successful");
                    //Open Dashboard
                    dasboard dasboard = new dasboard();
                    dasboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                //if error
                MessageBox.Show(ex.Message);

            }
            finally
            {
                db.Close();
            }
        }
    }
}
