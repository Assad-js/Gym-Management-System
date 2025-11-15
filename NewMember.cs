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
    public partial class NewMember : Form
    {

        public NewMember()
        {
            InitializeComponent();

            this.ShowInTaskbar = false;

            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath, "Images", "bg12.jpg");

            if (File.Exists(ImagePath))
            {
                this.BackgroundImage = Image.FromFile(ImagePath);
            }
        }

        private void resetForm()
        {
            txtFirstname.Clear();
            txtLastName.Clear();
            txtPhoneNumber.Clear();
            cb_Gender.Text = "";
            txt_PaymentAmount.Text = "";
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
        public static bool isValidPhoneNumber(string phone)
        {
            return  (phone.Length == 10) && phone.All(char.IsDigit);
        }

        public static bool isValidPayment(string payment)
        {
            if (payment.All(char.IsDigit))
            {
                int paymentNumber = Convert.ToInt32(payment);

                if (
                    paymentNumber <= 120 ||
                    paymentNumber == 270 ||
                    paymentNumber == 450 ||
                    paymentNumber == 800)
                        return true;
            }

            return false;
        }

        private void btnAddNewMember_Click(object sender, EventArgs e)
        {

            if(string.IsNullOrEmpty(txtFirstname.Text)|| string.IsNullOrEmpty(txtLastName.Text) || 
                (cb_Gender.SelectedIndex != 0 && cb_Gender.SelectedIndex != 1)
                 || string.IsNullOrEmpty(txt_PaymentAmount.Text) )
            {
                MessageBox.Show("المرجو ادخال جميع المعلومات", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (!isValidPayment(txt_PaymentAmount.Text))
                {
                    MessageBox.Show("المبلغ المدفوع غير صحيح", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                clsMemberBusinessLogic newMember = new clsMemberBusinessLogic();
                
                if(string.IsNullOrEmpty(txtPhoneNumber.Text) == true)
                    newMember.PhoneNumber = null;     
                else
                {
                    if(isValidPhoneNumber(txtPhoneNumber.Text))
                        newMember.PhoneNumber = txtPhoneNumber.Text;
                    else
                    {
                        MessageBox.Show(".رقم الهاتف غير صحيح", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                newMember.FirstName = txtFirstname.Text;
                newMember.LastName = txtLastName.Text;
                newMember.Gender = cb_Gender.Text;
               

                if (newMember.Save())
                {
                    label_ID.Text = newMember.MemberID.ToString();
                    label_fullname.Text = newMember.FirstName + " " + newMember.LastName;
                    if (newMember.Gender == "Male")
                        label_gender.Text = "ذكر";
                    else
                        label_gender.Text = "انثى";
                    
                    if (newMember.PhoneNumber != null)
                        label_number.Text = newMember.PhoneNumber;
                    else
                        label_number.Text = "هاتف رقم يوجد لا";
                    
                 // New Membership...

                    clsMembershipBusinessLogic newMembership = new clsMembershipBusinessLogic(newMember.MemberID);
                    
                    newMembership.PaymentAmount = Convert.ToInt32(txt_PaymentAmount.Text);
                    newMembership.NextPaymentAt = clsMembershipBusinessLogic.
                                CalculateNextPaymentDate(newMembership.PaymentAmount);

                    
                    if (newMembership.Save())
                    {
                          label_joinedAt.Text = newMembership.JoinedAt.ToString("yyyy-MM-dd");
                          label_nextPayment.Text = newMembership.NextPaymentAt.ToString("yyyy-MM-dd");
                          label_amount.Text = newMembership.PaymentAmount.ToString() + " DH";
                          label_isActive.Text = newMembership.PaymentStatus.ToString();

                        // first payment record
                        clsPaymentBusinessLogic paymentRecord = new
                            clsPaymentBusinessLogic(newMembership.MembershipID, DateTime.Now,
                            newMembership.PaymentAmount);

                        if (paymentRecord.Save())
                        {
                            resetForm();
                            MessageBox.Show(".تم تسجيل المشترك بنجاح", "Amigos Gym",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                            MessageBox.Show("فشل في تسجيل عملية الدفع", "Amigos Gym",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                        MessageBox.Show("فشل في إنشاء العضوية", "Amigos Gym", 
                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                    MessageBox.Show(".فشل في تسجيل المشترك", "Amigos Gym",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
