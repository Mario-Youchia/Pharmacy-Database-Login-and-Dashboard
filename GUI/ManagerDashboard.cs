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
    public partial class ManagerDashboard : Form
    {
        private bool Drag = false;
        private Point StartPoint = new Point(0, 0);
        Controller controller = new Controller();
        private bool isCollapsed = true;
        private DateTime logout = new DateTime();

        private void LoadFunction()
        {
            string FirstName = controller.GetName(Login.Username, Login.Password).ToString();
            buttonAccNameDropDown.Text = FirstName;
            timer1.Start();
            CustomersAndPharmacistsLabels();
            NumOfCustomersAndPharmacists();
            ChartProducts();
            ChartSales();
        }

        private void NumOfCustomersAndPharmacists()
        {
            labelNumOfCustomers.Text = controller.CountCustomers().ToString();
            labelNumOfNewCustomers.Text = controller.CountNewCustomers().ToString();
            labelNumOfPharmacists.Text = controller.CountPharmacists().ToString();
        }

        private void CustomersAndPharmacistsLabels()
        {
            label4.Parent = pictureBox5;
            label4.BackColor = Color.Transparent;
            label6.Parent = pictureBox6;
            label6.BackColor = Color.Transparent;
            label8.Parent = pictureBox7;
            label8.BackColor = Color.Transparent;
        }

        private void ChartProducts()
        {
            chartProducts.Series[0].IsVisibleInLegend = false;
            chartProducts.Series[0].Points[0].IsVisibleInLegend = true;
            chartProducts.Series[0].Points[1].IsVisibleInLegend = true;
            chartProducts.Series[0].Points[2].IsVisibleInLegend = true;
            chartProducts.Series[0].Points[0].YValues[0] = controller.CountAvailableProducts();
            chartProducts.Series[0].Points[1].YValues[0] = controller.CountExpiredProducts();
            chartProducts.Series[0].Points[2].YValues[0] = controller.CountOutOfStockProducts();
        }

        private void ChartSales()
        {
            DataTable SalesData = controller.Sales();
            chartSales.Series[0].Points.Clear();
            chartSales.ChartAreas[0].AxisX.Interval = 1;
            chartSales.Series[0].BorderWidth = 2;
            chartSales.Series[0].Color = Color.Green;
            if (SalesData != null)
            {
                DateTime[] SaleDate = new DateTime[SalesData.Rows.Count];
                double[] SalesPerDay = new double[SalesData.Rows.Count];

                for (int i = 0; i < controller.Sales().Rows.Count; i++)
                {
                    SaleDate[i] = (DateTime)SalesData.Rows[i][0];
                    SalesPerDay[i] = (double)SalesData.Rows[i][1];
                }
                int j = 0;
                foreach (var Sales_Per_Day in SalesPerDay)
                {
                    chartSales.Series[0].Points.AddXY(SaleDate[j], Sales_Per_Day);
                    j++;
                }
            }
        }

        public ManagerDashboard()
        {
            InitializeComponent();
            LoadFunction();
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

        private void buttonDashboard_MouseHover(object sender, EventArgs e)
        {
            labelHoverDashboard.Visible = true;
            buttonDashboard.Font = new Font(buttonDashboard.Font, FontStyle.Bold);
        }

        private void buttonDashboard_MouseLeave(object sender, EventArgs e)
        {
            labelHoverDashboard.Visible = false;
            buttonDashboard.Font = new Font(buttonDashboard.Font, FontStyle.Regular);
        }

        private void buttonDashboard_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            LoadFunction();
        }

        private void buttonProducts_MouseHover(object sender, EventArgs e)
        {
            labelHoverProducts.Visible = true;
            buttonProducts.Font = new Font(buttonProducts.Font, FontStyle.Bold);
        }

        private void buttonProducts_MouseLeave(object sender, EventArgs e)
        {
            labelHoverProducts.Visible = false;
            buttonProducts.Font = new Font(buttonProducts.Font, FontStyle.Regular);
        }

        private void buttonProducts_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // To be continued;
        }

        private void buttonPharmacists_MouseHover(object sender, EventArgs e)
        {
            labelHoverPharmacists.Visible = true;
            buttonPharmacists.Font = new Font(buttonPharmacists.Font, FontStyle.Bold);
        }

        private void buttonPharmacists_MouseLeave(object sender, EventArgs e)
        {
            labelHoverPharmacists.Visible = false;
            buttonPharmacists.Font = new Font(buttonPharmacists.Font, FontStyle.Regular);
        }

        private void buttonPharmacists_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // To be continued;   
        }

        private void buttonSuppliers_MouseHover(object sender, EventArgs e)
        {
            labelHoverSuppliers.Visible = true;
            buttonSuppliers.Font = new Font(buttonSuppliers.Font, FontStyle.Bold);
        }

        private void buttonSuppliers_MouseLeave(object sender, EventArgs e)
        {
            labelHoverSuppliers.Visible = false;
            buttonSuppliers.Font = new Font(buttonSuppliers.Font, FontStyle.Regular);
        }

        private void buttonSuppliers_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // To be continued;
        }

        private void buttonReports_MouseHover(object sender, EventArgs e)
        {
            labelHoverReports.Visible = true;
            buttonReports.Font = new Font(buttonReports.Font, FontStyle.Bold);
        }

        private void buttonReports_MouseLeave(object sender, EventArgs e)
        {
            labelHoverReports.Visible = false;
            buttonReports.Font = new Font(buttonReports.Font, FontStyle.Regular);
        }

        private void buttonReports_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // To be continued;
        }

        private void pictureBoxExpand_MouseHover(object sender, EventArgs e)
        {
            pictureBoxExpand.BackColor = Color.FromArgb(168, 28, 7);
            pictureBoxExpandHover.Visible = true;
        }

        private void pictureBoxExpand_MouseLeave(object sender, EventArgs e)
        {
            pictureBoxExpand.BackColor = Color.FromArgb(0, 0, 0);
            pictureBoxExpandHover.Visible = false;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (isCollapsed)
            {
                panelAccount.Height += 15;
                if (panelAccount.Size == panelAccount.MaximumSize)
                {
                    timer2.Stop();
                    isCollapsed = false;
                }
                pictureBoxExpand.Visible = false;
                pictureBoxCollapse.Visible = true;

            }
            else
            {
                panelAccount.Height -= 15;
                if (panelAccount.Size == panelAccount.MinimumSize)
                {
                    timer2.Stop();
                    isCollapsed = true;
                }
                pictureBoxExpand.Visible = true;
                pictureBoxCollapse.Visible = false;
            }
        }

        private void pictureBoxExpand_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void pictureBoxCollapse_Click(object sender, EventArgs e)
        {
            timer2.Start();
        }

        private void ManagerDashboard_Click(object sender, EventArgs e)
        {
            if(!isCollapsed)
            {
                panelAccount.Size = panelAccount.MinimumSize;
                timer2.Stop();
                isCollapsed = true;
            }
            pictureBoxExpand.Visible = true;
            pictureBoxCollapse.Visible = false;
        }

        private void buttonProfile_MouseHover(object sender, EventArgs e)
        {
            buttonProfile.Font = new Font(buttonProfile.Font, FontStyle.Bold);
        }

        private void buttonProfile_MouseLeave(object sender, EventArgs e)
        {
            buttonProfile.Font = new Font(buttonProfile.Font, FontStyle.Regular);
        }

        private void buttonLogOut_MouseHover(object sender, EventArgs e)
        {
            buttonLogOut.Font = new Font(buttonLogOut.Font, FontStyle.Bold);
        }

        private void buttonLogOut_MouseLeave(object sender, EventArgs e)
        {
            buttonLogOut.Font = new Font(buttonLogOut.Font, FontStyle.Regular);
        }

        private void buttonLogOut_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            logout = DateTime.Now;
            this.Close();
            Login login = (Login)Login.ReferenceToThisForm;
            login.Show();
            controller.RegisterLoginHistory(Login.Username, Login.Password, Login.login, logout);
        }

        private void buttonProfile_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
        }
    }
}
