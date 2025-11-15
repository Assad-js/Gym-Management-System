using Guna.UI2.WinForms;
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
    public partial class FormPaymentProccess : Form
    {
        private int memberId;
        private string memberName;
        private bool isMembershipActivation = false;
        public bool _isSuccessfullPayment { get; private set; } = false;
       
        public FormPaymentProccess(int MemberID, string name,bool activation)
        {
            InitializeComponent();
            this.ShowInTaskbar = false;
            this.memberId = MemberID;
            this.memberName = name;
            this.isMembershipActivation = activation;

            lbl_id.Text = memberId.ToString();
            lbl_name.Text = name;

            this.DoubleBuffered = true;

            string imagePath = Path.Combine(Application.StartupPath, "Images", "bg6.jpg");

            if(File.Exists(imagePath) )
            {
                this.BackgroundImage = Image.FromFile(imagePath);
            }
        }

        private void btnPAY_Click(object sender, EventArgs e)
        {

            clsMembershipBusinessLogic membership = new clsMembershipBusinessLogic(this.memberId);
            membership.LoadMembershipBy_MemberID();

            if (!isMembershipActivation && membership.MembershipStatus == 0)
            {
                MessageBox.Show("المرجو تفعيل العضوية اولا", "Amigos Gym",
                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            

            if ( string.IsNullOrEmpty(lbl_name.Text)|| string.IsNullOrEmpty(txt_PaymentAmount.Text))
            {
                MessageBox.Show("المرجو ادخال جميع المعلومات", "Amigos Gym",
                    MessageBoxButtons.OK,MessageBoxIcon.Error);
                return;
            }

            if (!NewMember.isValidPayment(txt_PaymentAmount.Text))
            {
                MessageBox.Show("المبلغ المدفوع غير صحيح", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

           if( MessageBox.Show("هل انت متاكد من اجراء هذه العملية?","Amigos Gym",MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
              
                clsMembershipBusinessLogic MembershipData = new clsMembershipBusinessLogic(this.memberId);

                // Load membership data...
                if (MembershipData.LoadMembershipBy_MemberID())
                {
                    // update membership info...
                    MembershipData.LastPaymentAt = DateTime.Now;
                    MembershipData.PaymentAmount = Convert.ToInt32(txt_PaymentAmount.Text);
                    MembershipData.NextPaymentAt = clsMembershipBusinessLogic.
                                    CalculateNextPaymentDate(MembershipData.PaymentAmount);     
                    MembershipData.PaymentStatus = "Active";

                    MembershipData._Mode = clsMembershipBusinessLogic.enMode.Update;

                    if (isMembershipActivation)
                    {
                        MembershipData.MembershipStatus = 1;
                    }

                    // save() In DB...
                    if (MembershipData.Save())
                    {
                        // new payment record...
                        clsPaymentBusinessLogic newPaymentRecord = new 
                            clsPaymentBusinessLogic(MembershipData.MembershipID,DateTime.Now,MembershipData.PaymentAmount);

                        if (newPaymentRecord.Save())
                        {
                            MessageBox.Show("تم الدفع بنجاح.", "Amigos Gym", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _isSuccessfullPayment = true;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("فشل في إنشاء سجل الدفع", "Amigos Gym",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("فشل في تحديث العضوية", "Amigos Gym",
                             MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("فشل في تحميل بيانات العضوية", "Amigos Gym",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
