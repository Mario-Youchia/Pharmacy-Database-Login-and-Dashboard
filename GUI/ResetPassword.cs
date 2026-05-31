using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Media;

namespace GUI_Implementation
{
    public partial class ResestPassword : Form
    {
        private bool Drag = false;
        private Point StartPoint = new Point(0, 0);
        Controller controller = new Controller();
        public static string Username = "";
        private bool isMissingField = false;

        public ResestPassword()
        {
            InitializeComponent();
            DateTimePickerDateOfBirth.FontColor = Brushes.Gray;
            HideWarnings();
        }

        private void HideWarnings() 
        {
            panelID.Visible = false;
            panelUsername.Visible = false;
            panelFirstName.Visible = false;
            panelLastName.Visible = false;
            panelPhoneNumber.Visible = false;
            panelEmailAddress.Visible = false;
            panelPosition.Visible = false;
            panelDateOfBirth.Visible = false;
            panelNationalID.Visible = false;
            panelSalary.Visible = false;
            panelGender.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button4_MouseDown(object sender, MouseEventArgs e)
        {
            Drag = true;
            StartPoint = new Point(e.X, e.Y);
        }

        private void button4_MouseUp(object sender, MouseEventArgs e)
        {
            Drag = false;
        }

        private void button4_MouseMove(object sender, MouseEventArgs e)
        {
            if (Drag)
            {
                Point P = PointToScreen(e.Location);
                Location = new Point(P.X - this.StartPoint.X, P.Y - StartPoint.Y);
            }
        }

        private void textBoxID_Enter(object sender, EventArgs e)
        {
            if (textBoxID.Text == "ID")
            {
                textBoxID.Text = "";
                textBoxID.ForeColor = Color.Black;
            }
            labelID.Visible = true;
        }

        private void textBoxID_Leave(object sender, EventArgs e)
        {
            if (textBoxID.Text == "")
            {
                textBoxID.Text = "ID";
                textBoxID.ForeColor = Color.Gray;
            }
            labelID.Visible = false;
        }
        
        private void textBoxUsername_Enter(object sender, EventArgs e)
        {
            if (textBoxUsername.Text == "Username")
            {
                textBoxUsername.Text = "";
                textBoxUsername.ForeColor = Color.Black;
            }
            labelUsername.Visible = true;
        }

        private void textBoxUsername_Leave(object sender, EventArgs e)
        {
            if (textBoxUsername.Text == "")
            {
                textBoxUsername.Text = "Username";
                textBoxUsername.ForeColor = Color.Gray;
            }
            labelUsername.Visible = false;
        }

        private void textBoxFirstName_Enter(object sender, EventArgs e)
        {
            if (textBoxFirstName.Text == "First Name")
            {
                textBoxFirstName.Text = "";
                textBoxFirstName.ForeColor = Color.Black;
            }
            labelFirstName.Visible = true;
        }

        private void textBoxFirstName_Leave(object sender, EventArgs e)
        {
            if (textBoxFirstName.Text == "")
            {
                textBoxFirstName.Text = "First Name";
                textBoxFirstName.ForeColor = Color.Gray;
            }
            labelFirstName.Visible = false;
        }

        private void textBoxLastName_Enter(object sender, EventArgs e)
        {
            if (textBoxLastName.Text == "Last Name")
            {
                textBoxLastName.Text = "";
                textBoxLastName.ForeColor = Color.Black;
            }
            labelLastName.Visible = true;
        }

        private void textBoxLastName_Leave(object sender, EventArgs e)
        {
            if (textBoxLastName.Text == "")
            {
                textBoxLastName.Text = "Last Name";
                textBoxLastName.ForeColor = Color.Gray;
            }
            labelLastName.Visible = false;
        }

        private void textBoxPhoneNumber_Enter(object sender, EventArgs e)
        {
            if (textBoxPhoneNumber.Text == "Phone Number")
            {    
                textBoxPhoneNumber.Text = "";
                textBoxPhoneNumber.ForeColor = Color.Black;
            }
            labelPhoneNumber.Visible = true;
        }

        private void textBoxPhoneNumber_Leave(object sender, EventArgs e)
        {
            if (textBoxPhoneNumber.Text == "")
            {
                textBoxPhoneNumber.Text = "Phone Number";
                textBoxPhoneNumber.ForeColor = Color.Gray;
            }
            labelPhoneNumber.Visible = false;
        }

        private void textBoxEmailAddress_Enter(object sender, EventArgs e)
        {
            if (textBoxEmailAddress.Text == "Email Address")
            {
                textBoxEmailAddress.Text = "";
                textBoxEmailAddress.ForeColor = Color.Black;
            }
            labelEmailAddress.Visible = true;
        }

        private void textBoxEmailAddress_Leave(object sender, EventArgs e)
        {
            if (textBoxEmailAddress.Text == "")
            {
                textBoxEmailAddress.Text = "Email Address";
                textBoxEmailAddress.ForeColor = Color.Gray;
            }
            labelEmailAddress.Visible = false;
        }

        private void textBoxNationalID_Enter(object sender, EventArgs e)
        {
            if (textBoxNationalID.Text == "National ID")
            {
                textBoxNationalID.Text = "";
                textBoxNationalID.ForeColor = Color.Black;
            }
            labelNationalID.Visible = true;
        }

        private void textBoxNationalID_Leave(object sender, EventArgs e)
        {
            if (textBoxNationalID.Text == "")
            {
                textBoxNationalID.Text = "National ID";
                textBoxNationalID.ForeColor = Color.Gray;
            }
            labelNationalID.Visible = false;
        }

        private void textBoxSalary_Enter(object sender, EventArgs e)
        {
            if (textBoxSalary.Text == "Salary")
            {
                textBoxSalary.Text = "";
                textBoxSalary.ForeColor = Color.Black;
            }
            labelSalary.Visible = true;
        }

        private void textBoxSalary_Leave(object sender, EventArgs e)
        {
            if (textBoxSalary.Text == "")
            {
                textBoxSalary.Text = "Salary";
                textBoxSalary.ForeColor = Color.Gray;
            }
            labelSalary.Visible = false;
        }

        private void textBoxID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }

        private void textBoxPhoneNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }

        private void textBoxSalary_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }

        private void buttonReset_MouseClick(object sender, MouseEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            HideWarnings();
            isMissingField = false;
            if(textBoxID.Text == "ID")
            {
                isMissingField = true;
                panelID.Visible = true;
            }
            if (textBoxUsername.Text == "Username")
            {
                isMissingField = true;
                panelUsername.Visible = true;
            }
            if (textBoxFirstName.Text == "First Name")
            {
                isMissingField = true;
                panelFirstName.Visible = true;
            }
            if (textBoxLastName.Text == "Last Name")
            {
                isMissingField = true;
                panelLastName.Visible = true;
            }
            if (textBoxPhoneNumber.Text == "Phone Number")
            {
                isMissingField = true;
                panelPhoneNumber.Visible = true;
            }
            if (textBoxEmailAddress.Text == "Email Address")
            {
                isMissingField = true;
                panelEmailAddress.Visible = true;
            }
            if (comboBoxPosition.Text == "")
            {
                isMissingField = true;
                panelPosition.Visible = true;
            }
            if (DateTimePickerDateOfBirth.FontColor == Brushes.Gray)
            {
                isMissingField = true;
                panelDateOfBirth.Visible = true;
            }
            if (textBoxNationalID.Text == "National ID")
            {
                isMissingField = true;
                panelNationalID.Visible = true;
            }
            if (textBoxSalary.Text == "Salary")
            {
                isMissingField = true;
                panelSalary.Visible = true;
            }
            if (radioButtonMale.Checked == false && radioButtonFemale.Checked == false)
            {
                isMissingField = true;
                panelGender.Visible = true;
            }
            if (isMissingField == true)
                AppSounds.PlayError();
            else
            {
                DataTable Information = controller.ValidateInformation(textBoxID.Text);
                if (Information == null)
                {
                    AppSounds.PlayError();
                    ResestPasswordError error = new ResestPasswordError();
                    error.Show();
                }
                else
                {
                    if (textBoxUsername.Text == Information.Rows[0]["Username"].ToString() &&
                        textBoxFirstName.Text == Information.Rows[0]["FirstName"].ToString() &&
                        textBoxLastName.Text == Information.Rows[0]["LastName"].ToString() &&
                        textBoxPhoneNumber.Text == Information.Rows[0]["PhoneNumber"].ToString() &&
                        textBoxEmailAddress.Text == Information.Rows[0]["EmailAddress"].ToString() &&
                        comboBoxPosition.Text == Information.Rows[0]["Position"].ToString() &&
                        DateTimePickerDateOfBirth.Text == ((DateTime)Information.Rows[0]["Bdate"]).GetDateTimeFormats('d')[5] &&
                        textBoxNationalID.Text == Information.Rows[0]["NationalId"].ToString() &&
                        textBoxSalary.Text == Information.Rows[0]["Salary"].ToString() &&
                        (radioButtonMale.Checked != (bool)Information.Rows[0]["Gender"] || 
                        radioButtonFemale.Checked == (bool)Information.Rows[0]["Gender"]))
                    {
                        Username = textBoxUsername.Text;
                        NewPassword newPassword = new NewPassword();
                        newPassword.Show();
                    }
                    else
                    {
                        AppSounds.PlayError();
                        ResestPasswordError error = new ResestPasswordError();
                        error.Show();
                    }
                }
            }
        }

        private void buttonReset_MouseHover(object sender, EventArgs e)
        {
            buttonReset.Font = new Font(buttonReset.Font, FontStyle.Bold);
        }

        private void buttonReset_MouseLeave(object sender, EventArgs e)
        {
            buttonReset.Font = new Font(buttonReset.Font, FontStyle.Regular);
        }

        private void comboBoxPosition_Enter(object sender, EventArgs e)
        {
            comboBoxPosition.ForeColor = Color.Gray;
            labelPosition.Visible = true;
            label_Position.Visible = false;
        }

        private void comboBoxPosition_Leave(object sender, EventArgs e)
        {
            if (comboBoxPosition.Text != "")
            {
                comboBoxPosition.ForeColor = Color.Black;
                labelPosition.Visible = false;
            }
            else
                label_Position.Visible = true;
        }

        private void DateTimePickerDateOfBirth_Enter(object sender, EventArgs e)
        {
            labelDOB.Visible = true;

        }

        private void DateTimePickerDateOfBirth_Leave(object sender, EventArgs e)
        {
            labelDOB.Visible = false;
        }

        private void textBoxFirstName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }

        private void textBoxLastName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }

        private void textBoxNationalID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(Char.IsDigit(e.KeyChar) || (e.KeyChar == (char)Keys.Back)))
            {
                e.Handled = true;
                AppSounds.PlayError();
            }
        }
    }
}
