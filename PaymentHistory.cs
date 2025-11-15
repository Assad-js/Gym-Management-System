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
    public partial class PaymentHistory : Form
    {
        private int MemberID {  get; set; }
        private string FullName {  get; set; }
        
        public PaymentHistory(int id,string firstname,string lastname)
        {
            InitializeComponent();

            this.ShowInTaskbar = false;
            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath, "Images", "bg12.jpg");

            if (File.Exists(ImagePath))
            {
                this.BackgroundImage = Image.FromFile(ImagePath);
            }

            this.MemberID = id;
            this.FullName = firstname + " " + lastname;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PaymentHistory_Load(object sender, EventArgs e)
        {
            DateTime joinedAt = DateTime.Now;
            DateTime lastPayment = DateTime.Now;
            DateTime NextPayment = DateTime.Now;
       
            // Load payment history data by MemberID
            DataTable payments = clsPaymentBusinessLogic.
                LoadPaymentsHisory(this.MemberID);

            if(payments != null && payments.Rows.Count>0)
                DGV_paymentHistory.DataSource = payments;


            // Load the member Info...
            clsPaymentBusinessLogic.LoadMemberInfos(this.MemberID,ref joinedAt, ref lastPayment,
               ref NextPayment);

            lbl_ID.Text = this.MemberID.ToString();
            lbl_Fullname.Text = this.FullName.ToString();
            lbl_JoinedAt.Text = joinedAt.ToString("dd-MM-yyyy");       
            lbl_Lastpayment.Text = lastPayment.ToString("dd-MM-yyyy");
            lbl_Nextpayment.Text = NextPayment.ToString("dd-MM-yyyy");

            DateTime Next = NextPayment.Date;
            DateTime Today = DateTime.Today;

            int daysLeft = (Next - Today).Days;
            if (daysLeft < 0)
                lbl_daysLeftToNextPayment.ForeColor = Color.Red;

            lbl_daysLeftToNextPayment.Text = $"يوم      {daysLeft}";
        }
    }
}
