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
    public partial class Login : Form
    {
        private bool Drag = false;
        private Point StartPoint = new Point(0, 0);
        Controller controller = new Controller();
        public static string Username = "";
        public static string Password = "";
        public static object ReferenceToThisForm;
        public static DateTime login = new DateTime();
        public Login()
        {
            InitializeComponent();
            timer1.Start();
            ReferenceToThisForm = this;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            controller.TerminateConnection();
        }

        private void textBox5_Enter(object sender, EventArgs e)
        {
            if (textBox5.Text == "Username")
            {
                textBox5.Text = "";
                textBox5.ForeColor = Color.Black;
            }
            label4.Visible = true;
        }

        private void textBox5_Leave(object sender, EventArgs e)
        {
            if (textBox5.Text == "")
            {
                textBox5.Text = "Username";
                textBox5.ForeColor = Color.Gray;
            }
            label4.Visible = false;
        }
        private void textBox3_Enter(object sender, EventArgs e)
        {
            if (textBox3.Text == "**********")
            {
                textBox3.Text = "";
                textBox3.ForeColor = Color.Black;
            }
            label5.Visible = true;
        }

        private void textBox3_Leave(object sender, EventArgs e)
        {
            if (textBox3.Text == "")
            {
                textBox3.Text = "**********";
                textBox3.ForeColor = Color.Gray;
            }
            label5.Visible = false;
        }

        private void button3_MouseHover(object sender, EventArgs e)
        {
            button3.Font = new Font(button3.Font, FontStyle.Bold);
        }

        private void button3_MouseLeave(object sender, EventArgs e)
        {
            button3.Font = new Font(button3.Font, FontStyle.Regular);
        }

        private void button3_MouseClick(object sender, MouseEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (textBox5.Text == "Username" && textBox3.Text == "**********")
            {
                AppSounds.PlayError();
                LoginError1 Error1 = new LoginError1();
                Error1.Show();
            }
            else
            {
                if (controller.Login(textBox5.Text, textBox3.Text) != null)
                {
                    string Position = (controller.Login(textBox5.Text, textBox3.Text)).ToString();
                    Username = textBox5.Text;
                    Password = textBox3.Text;
                    if (Position == "Manager")
                    {
                        ManagerDashboard manager = new ManagerDashboard();
                        manager.Show();
                        this.Hide();
                    }
                    else if (Position == "Pharmacist")
                    {
                        MessageBox.Show("Pharmacist", "", MessageBoxButtons.OK);
                        //Show Pharmacist form...
                        //this.Close();
                    }
                    login = DateTime.Now;
                }
                else
                {
                    LoginError2 error = new LoginError2();
                    error.Show();
                    AppSounds.PlayError();
                    textBox5.Text = "Username";
                    textBox3.Text = "**********";
                    textBox5.ForeColor = Color.Gray;
                    textBox3.ForeColor = Color.Gray;
                }
            }
            textBox5.Text = "Username";
            textBox5.ForeColor = Color.Gray;
            textBox3.Text = "**********";
            textBox3.ForeColor = Color.Gray;
        }

        private void pictureBox5_MouseClick(object sender, MouseEventArgs e)
        {
            textBox3.PasswordChar = '\0';
            pictureBox5.Visible = false;
            pictureBox6.Visible = true;
        }

        private void pictureBox6_MouseClick(object sender, MouseEventArgs e)
        {
            textBox3.PasswordChar = '*';
            pictureBox6.Visible = false;
            pictureBox5.Visible = true;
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            label2.Text = DateTime.Now.ToLongDateString();
            label3.Text = DateTime.Now.ToLongTimeString();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            ResestPassword resetPassword = new ResestPassword();
            resetPassword.Show();
        }
    }
}
