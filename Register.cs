using skeleton;
using System;
using System.IO;
using System.Windows.Forms;

namespace Register
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }
        string profilePath = "";
        private bool EmailIsValid(string email)
        {
            // Check if the email is valid using a for loop to check for the presence of an '@' symbol and a '.' symbol

            int atPos = email.IndexOf("@");
            if (atPos == -1)
            {
                return false;
            }
            int dotPos = email.IndexOf(".", atPos);
            if (dotPos == -1)
            {
                return false;
            }
            return true;


        }
        private bool ValidatePassword(string pass)
        {
            // Check if the password is the correct format and length
            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;
            bool hasSpecial = false;
            bool hasMinLength = false;
            bool hasMaxLength = false;
            if (pass == null)
            {
                return false;
            }
            if (pass.Length >= 8)
            {
                hasMinLength = true;
            }
            if (pass.Length <= 12)
            {
                hasMaxLength = true;
            }
            for (int i = 0; i < pass.Length; i++)

            {
                if (pass[i] >= 'A' && pass[i] <= 'Z')
                {
                    hasUpper = true;
                }
                else if (pass[i] >= 'a' && pass[i] <= 'z')
                {
                    hasLower = true;
                }
                else if (pass[i] >= '0' && pass[i] <= '9')
                {
                    hasDigit = true;
                }
                else
                {
                    hasSpecial = true;
                }
            }
            return hasUpper && hasLower && hasDigit && hasSpecial
             && hasMinLength && hasMaxLength;
        }

        private bool DuplicateCheck(string Username)


        {
            bool hasDup = false;
            StreamReader inputfile = null;
            //error handling
            try
            {
                // Open the file for reading
                inputfile = new StreamReader("UserInformation.txt");
                String inputLine = inputfile.ReadLine();

                while (inputLine != null)
                {
                    int commaPos = inputLine.IndexOf("#");
                    if (commaPos != -1)
                    {

                        String lineUsername = inputLine.Substring(0, commaPos);
                        if (lineUsername.ToUpper() == Username.ToUpper())
                        {
                            hasDup = true;
                            break;
                        }
                    }
                    inputLine = inputfile.ReadLine();
                }

            }
            catch (Exception ex)
            {
                if (ex is FileNotFoundException)
                {

                }
                else
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }

            }
            finally
            {
                if (inputfile != null)
                {
                    inputfile.Close();
                }
            }

            return hasDup;
        }

        private bool InputValidation(string username, string password, string name, string surname, string email, string confirmpassword)
        {
            // Check if any of the input fields are empty and display an error message if they are
            if (username.Contains("#") || password.Contains("#") || name.Contains("#") || surname.Contains("#") || email.Contains("#") || confirmpassword.Contains("#") || surname.Contains("#"))
            {
                MessageBox.Show("Please do not use the '#' character in any of the fields."); return false;
            }
            else if (string.IsNullOrWhiteSpace(username) || username.Length < 4 || username.Length > 16 || string.IsNullOrWhiteSpace(password) || password.Length < 4 || password.Length > 16 || string.IsNullOrWhiteSpace(name) || name.Length < 4 || name.Length > 16 || string.IsNullOrWhiteSpace(surname) || surname.Length < 4 || surname.Length > 16 || string.IsNullOrWhiteSpace(email) || email.Length < 4 || email.Length > 30 || string.IsNullOrWhiteSpace(confirmpassword) || confirmpassword.Length < 4 || confirmpassword.Length > 16)
            {
                MessageBox.Show("Please fill in all fields");
                return false;
            }
            else if (password != confirmpassword)
            {
                MessageBox.Show("Passwords do not match");
                return false;
            }
            return true;
        }


        private void btnSignUP_Click(object sender, EventArgs e)
        {

            // Get the input values from the text boxes and validate them
            if (InputValidation(txtusername.Text, txtPassword.Text, txtName.Text, txtSurname.Text, txtEmail.Text, txtConfirm_Pass.Text))
            {
                // error handling.
                try
                {
                    //Declare input variables and assign them to the values of the text boxes
                    string pass = txtPassword.Text;
                    string username = txtusername.Text;
                    string email = txtEmail.Text;
                    // Check if the password is valid
                    if (ValidatePassword(pass))
                    {

                        // Then check if the email is valid
                        if (EmailIsValid(email))
                        {
                            //check if the username is already taken
                            if (DuplicateCheck(username))
                            {
                                // If the username is already taken, show a message box and return
                                MessageBox.Show("Username already exists, please choose another username.");
                                return;
                            }
                            // If the username is not taken, write the user information to the file
                            else
                            {
                                string profileImagePath;
                                if (profilePath != "")
                                {
                                    int dot = profilePath.LastIndexOf(".");
                                    string extension = profilePath.Substring(dot);
                                    profileImagePath = username + extension;
                                    File.Copy(profilePath, profileImagePath, true);
                                }
                                else
                                {
                                    profileImagePath = "default.jpg";
                                }
                                StreamWriter userDatabase = new StreamWriter("UserInformation.txt", true);
                                userDatabase.WriteLine(txtusername.Text + "#" + txtName.Text + "#" + txtSurname.Text + "#" + txtEmail.Text + "#" + txtPassword.Text + "#" + profileImagePath);

                                userDatabase.Close();


                                frmLogin Loginform = new frmLogin();
                                Loginform.Show();
                                this.Hide();



                            }
                        }

                        else
                        {// If the email is not valid, show a message box and return
                            MessageBox.Show("Please enter a valid email address.");
                            return;
                        }


                    }

                    else
                    {
                        // If the password is not valid, show a message box and return
                        MessageBox.Show("Password is insecure, " +
                            "password must contain an uppercase letter, " +
                            "a lowercase letter, a digit, and" +
                            " a special character.AND BE >=8 Characters");
                    }
                }



                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }

            }






        }

        private void btnAddProfile_Click(object sender, EventArgs e)
        {

            if (ofdProfile.ShowDialog() == DialogResult.OK)
            {
                profilePath = ofdProfile.FileName;
                pbxProfile.ImageLocation = profilePath;
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            frmLogin Loginform = new frmLogin();
            Loginform.Show();
            this.Hide();
        }
    }

}