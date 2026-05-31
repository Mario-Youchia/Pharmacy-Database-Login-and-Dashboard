using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI_Implementation
{
    public partial class ClosingConnectionError: Form
    {
        private bool Drag = false;
        private Point StartPoint = new Point(0, 0);

        public ClosingConnectionError()
        {
            InitializeComponent();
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

        private void button1_MouseClick(object sender, MouseEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            this.Close();
        }

        private void button1_MouseHover(object sender, EventArgs e)
        {
            button1.Font = new Font(button1.Font, FontStyle.Bold);
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.Font = new Font(button1.Font, FontStyle.Regular);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
