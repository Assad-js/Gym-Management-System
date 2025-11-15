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
    public partial class OverDuePayments : Form
    {
        private DataTable MembersData;

        private int MembershipID { get; set; }
        private int MemberID { get; set; }
        private DateTime JoinedAt { get; set; }
        private DateTime LastPaymentAt { get; set; }
        private DateTime NextPaymentAt { get; set; }
        private int PaymentAmount { get; set; }
        private int MembershipStatus { get; set; }
        private string PaymentStatus { get; set; }
        private bool isDeleted { get; set; }

        private bool _isFirstLoad = true;

        public OverDuePayments()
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

        

        private void DGV_Members_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Check if this is the Status column
            if (e.ColumnIndex == DGV_Members.Columns["Status"].Index)
            {
                int memberID = Convert.ToInt32(DGV_Members.Rows[e.RowIndex].Cells["MemberID"].Value);

                string paymentStatus = clsMemberBusinessLogic.GetMemberPaymentStatus(memberID);



                if (paymentStatus == "OverDue")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Redcercle.png");
                if (paymentStatus == "DueSoon")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Yellowcercle.png");
                if(paymentStatus == "Active")
                    e.Value = Image.FromFile(@"C:\Users\Pc\Desktop\AmigosGymProject\Images\Greencercle.png");

            }
        }

        private void OverDuePayments_Load(object sender, EventArgs e)
        {
            DataGridViewImageColumn StatusColumn = new DataGridViewImageColumn();
            StatusColumn.Name = "Status";
            StatusColumn.HeaderText = "Status";
            StatusColumn.Width = 60;
            StatusColumn.ImageLayout = DataGridViewImageCellLayout.Zoom;
            DGV_Members.Columns.Add(StatusColumn);
            
            MembersData = clsMemberBusinessLogic.GetAllMembers();

            if (MembersData != null && MembersData.Rows.Count>0)
                DGV_Members.DataSource = MembersData;

            _isFirstLoad = false;

            DGV_Members.CellFormatting += DGV_Members_CellFormatting;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(txtSearch.Text))
                txtSearch.Clear();

            if(MembersData != null)
            {
                MembersData.Clear();
            }

            DataTable filteredData = null;



            switch (cbFilter.SelectedIndex)
            {
                case 0:
                    filteredData = clsMemberBusinessLogic.GetAllMembers();
                    break;
                case 1:    
                    filteredData = clsMemberBusinessLogic.MembersWithOverDuePaymentStatus();
                    break;
                case 2:
                    filteredData = clsMemberBusinessLogic.Members_Mens();
                    break;
                case 3:
                    filteredData = clsMemberBusinessLogic.Members_Womens();
                    break;
                case 4:
                    filteredData = clsMemberBusinessLogic.NewMembers();
                    break;
                case 5:
                    filteredData = clsMemberBusinessLogic.AllMembersHaveToPayToday();
                    break;
                default:
                    filteredData = null;
                    break;
            }


            if (filteredData != null && filteredData.Rows.Count > 0)
            {
                MembersData = filteredData.Copy();       
            }
            else
            {
                MembersData.Clear();   
            }

            DGV_Members.DataSource = MembersData;

            DGV_Members.CellFormatting += DGV_Members_CellFormatting;

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                MessageBox.Show(".المرجو ادخال اسم المشترك", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataTable data = clsMemberBusinessLogic.GetMemberByFirstName(txtSearch.Text);

            
            if (data != null && data.Rows.Count>0)
            {

                MembersData = data.Copy();
                DGV_Members.DataSource = MembersData;
            }
            else
            {
                MessageBox.Show(" هذا المشترك غير موجود", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSearch.Clear();
            }
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow clickedrow = DGV_Members.CurrentRow;
            int id = Convert.ToInt32(clickedrow.Cells["MemberID"].Value);

            string fname = clickedrow.Cells["FirstName"].Value.ToString();
            string lname = clickedrow.Cells["LastName"].Value.ToString();
            string gender = clickedrow.Cells["Gender"].Value.ToString();
            string phone = clickedrow.Cells["PhoneNumber"].Value.ToString();

            UpdateMember item  = new UpdateMember(id,fname,lname,gender,phone);
            item.ShowDialog();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow clickedrow = DGV_Members.CurrentRow;
            int _MemberID = Convert.ToInt32(clickedrow.Cells["MemberID"].Value);


            if (DialogResult.No == MessageBox.Show("هل انت متاكد", "Amigos Gym", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                return;
            }
           
            clsMembershipBusinessLogic EmptyMembership = new clsMembershipBusinessLogic(MembershipID,
                _MemberID, JoinedAt, LastPaymentAt,
                NextPaymentAt, PaymentAmount, MembershipStatus, PaymentStatus, isDeleted);


            if (EmptyMembership.LoadMembershipBy_MemberID())
            {
                EmptyMembership.isDeleted = true;
                if (EmptyMembership.Save())
                {
                    // delete meber record ...
                    DataTable Member = clsMemberBusinessLogic.GetMemberByID(_MemberID);

                    string fname = Member.Rows[0]["FirstName"].ToString();
                    string Lname = Member.Rows[0]["LastName"].ToString();
                    string Gender = Member.Rows[0]["Gender"].ToString();
                    string PhoneNumber = Member.Rows[0]["PhoneNumber"].ToString();
                    bool isDeleted = (bool)Member.Rows[0]["isDeleted"];

                    clsMemberBusinessLogic memberObj = new clsMemberBusinessLogic(_MemberID,
                        fname, Lname, Gender, PhoneNumber, true);

                    if (memberObj.Save())
                    {
                        _RefreshTable();

                        MessageBox.Show("تم حذف المشترك بنجاح", "Amigos Gym", MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                }
                else
                {
                    MessageBox.Show("فشل في عملية الحذف", "Amigos Gym", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }

        }

        private void paymentHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DataGridViewRow clickedrow = DGV_Members.CurrentRow;
            int id = Convert.ToInt16(clickedrow.Cells["MemberID"].Value);
            string fname = clickedrow.Cells["FirstName"].Value.ToString();
            string lname = clickedrow.Cells["LastName"].Value.ToString();

            PaymentHistory item = new PaymentHistory(id, fname, lname);
            item.ShowDialog();
        }

        private void OverDuePayments_Activated(object sender, EventArgs e)
        {
            if(!_isFirstLoad)
                _RefreshTable();
        }

        private void _RefreshTable()
        {
            MembersData = clsMemberBusinessLogic.GetAllMembers();

            if (MembersData != null && MembersData.Rows.Count > 0)
                DGV_Members.DataSource = MembersData;
        }

        private void تفعيلالعضويةToolStripMenuItem_Click(object sender, EventArgs e)
        {
      
            DataGridViewRow clickedRow = DGV_Members.CurrentRow;
            int Memberid = Convert.ToInt16(clickedRow.Cells["MemberID"].Value);
            string name = clickedRow.Cells["FirstName"].Value.ToString();
            
            if (clsMembershipBusinessLogic.CheckMembership(Memberid))
            {
                MessageBox.Show("عضوية هذا المشترك مفعلة", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Make payment for the activated Membership...
            FormPaymentProccess item = new FormPaymentProccess(Memberid,name,true);
            item.ShowDialog();

            if (item._isSuccessfullPayment)
            {
                MessageBox.Show("تم تفعيل العضوية بنجاح", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
