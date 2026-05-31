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
    public partial class NewPassword : Form
    {
        private bool Drag = false;
        private Point StartPoint = new Point(0, 0);
        Controller controller = new Controller();
        private bool isMissingField = false;

        public NewPassword()
        {
            InitializeComponent();
            panelEnterPassword.Visible = false;
            panelConfirmPassword.Visible = false;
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

        private void buttonReset_MouseClick(object sender, MouseEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            isMissingField = false;
            panelEnterPassword.Visible = false;
            panelConfirmPassword.Visible = false;
            if (textBoxEnterPassword.Text == "**********")
            {
                isMissingField = true;
                panelEnterPassword.Visible = true;
            }
            if (textBoxConfirmPassword.Text == "**********")
            {
                isMissingField = true;
                panelConfirmPassword.Visible = true;
            }
            if (isMissingField == true)
                AppSounds.PlayError();
            else
            {
                if (textBoxEnterPassword.Text == textBoxConfirmPassword.Text)
                {
                    controller.ChangePassword(ResestPassword.Username,textBoxConfirmPassword.Text);
                    ChangedPassword changedPassword = new ChangedPassword();
                    changedPassword.Show();
                    AppSounds.PlayMessage();
                }
                else
                {
                    AppSounds.PlayError();
                    NewPasswordError newPasswordError = new NewPasswordError();
                    newPasswordError.Show();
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

        private void textBoxEnterPassword_Enter(object sender, EventArgs e)
        {
            if (textBoxEnterPassword.Text == "**********")
            {
                textBoxEnterPassword.Text = "";
                textBoxEnterPassword.ForeColor = Color.Black;
            }
            labelEnterPassword.Visible = true;
        }

        private void textBoxEnterPassword_Leave(object sender, EventArgs e)
        {
            if (textBoxEnterPassword.Text == "")
            {
                textBoxEnterPassword.Text = "**********";
                textBoxEnterPassword.ForeColor = Color.Gray;
            }
            labelEnterPassword.Visible = false;
        }

        private void textBoxConfirmPassword_Enter(object sender, EventArgs e)
        {
            if (textBoxConfirmPassword.Text == "**********")
            {
                textBoxConfirmPassword.Text = "";
                textBoxConfirmPassword.ForeColor = Color.Black;
            }
            labelConfirmPassword.Visible = true;
        }

        private void textBoxConfirmPassword_Leave(object sender, EventArgs e)
        {
            if (textBoxConfirmPassword.Text == "")
            {
                textBoxConfirmPassword.Text = "**********";
                textBoxConfirmPassword.ForeColor = Color.Gray;
            }
            labelConfirmPassword.Visible = false;
        }

        private void pictureBoxShowEnterPassword_Click(object sender, EventArgs e)
        {
            textBoxEnterPassword.PasswordChar = '\0';
            pictureBoxShowEnterPassword.Visible = false;
            pictureBoxHideEnterPassword.Visible = true;
        }

        private void pictureBoxHideEnterPassword_Click(object sender, EventArgs e)
        {
            textBoxEnterPassword.PasswordChar = '*';
            pictureBoxShowEnterPassword.Visible = true;
            pictureBoxHideEnterPassword.Visible = false;
        }

        private void pictureBoxShowConfirmPassword_Click(object sender, EventArgs e)
        {
            textBoxConfirmPassword.PasswordChar = '\0';
            pictureBoxShowConfirmPassword.Visible = false;
            pictureBoxHideConfirmPassword.Visible = true;
        }

        private void pictureBoxHideConfirmPassword_Click(object sender, EventArgs e)
        {
            textBoxConfirmPassword.PasswordChar = '*';
            pictureBoxShowConfirmPassword.Visible = true;
            pictureBoxHideConfirmPassword.Visible = false;
        }
    }
}
