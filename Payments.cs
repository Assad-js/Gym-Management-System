using LogicTier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmigosGymProject
{
    public partial class Payments : Form
    {
        public Payments()
        {
            InitializeComponent();

            this.ShowInTaskbar = false;

            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath, "Images", "bg13.jpg");

            if (File.Exists(ImagePath))
            {
                this.BackgroundImage = Image.FromFile(ImagePath);
            }
        }

        private DataTable paymentsTable;
        
        private void Payments_Load(object sender, EventArgs e)
        {
            
            paymentsTable = clsMemberBusinessLogic.MembersWithOverDuePaymentStatus();

            DataGridViewImageColumn StatusColumn = new DataGridViewImageColumn();
            StatusColumn.Name = "Status";
            StatusColumn.HeaderText = "Status";
            StatusColumn.Width = 60;
            StatusColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            DGV_OverDuePayments.Columns.Add(StatusColumn);

            //DGV_OverDuePayments.DataSource = table;
                
            DGV_OverDuePayments.DataSource = paymentsTable;
            
            DGV_OverDuePayments.CellFormatting += DGV_OverDuePayments_CellFormatting;
        }

        private void DGV_OverDuePayments_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Check if this is the Status column
            if (e.ColumnIndex == DGV_OverDuePayments.Columns["Status"].Index)
            {
                int memberID = Convert.ToInt32(DGV_OverDuePayments.Rows[e.RowIndex].Cells["MemberID"].Value);

                string paymentStatus = clsMemberBusinessLogic.GetMemberPaymentStatus(memberID);



                if (paymentStatus == "OverDue")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Redcercle.png");
                if (paymentStatus == "DueSoon")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Yellowcercle.png");
                if (paymentStatus == "Active")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Greencercle.png");

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void cms__MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void makeAPaymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            DataGridViewRow clickedRow = DGV_OverDuePayments.CurrentRow;
            int id = Convert.ToInt32(clickedRow.Cells["MemberID"].Value);
            string firstname = clickedRow.Cells["FirstName"].Value.ToString();
            
            FormPaymentProccess item = new FormPaymentProccess(id,firstname,false);
            item.ShowDialog();

            if (item._isSuccessfullPayment)
            {
                DataTable OverDueMembers = clsMemberBusinessLogic.MembersWithOverDuePaymentStatus();

                if(OverDueMembers != null && OverDueMembers.Rows.Count>0)
                    DGV_OverDuePayments.DataSource = OverDueMembers;
                else
                    this.Close();
            }
        }

        private void paymentsHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow clickedRow = DGV_OverDuePayments.CurrentRow;
            int memberID = Convert.ToInt16(clickedRow.Cells["MemberID"].Value);
            string firstname = clickedRow.Cells["FirstName"].Value.ToString();
            string lastname = clickedRow.Cells["LastName"].Value.ToString();

            PaymentHistory item = new PaymentHistory(memberID,firstname,lastname);
            item.ShowDialog();
        }
    }
}
