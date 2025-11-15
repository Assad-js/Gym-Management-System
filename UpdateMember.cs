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
    public partial class UpdateMember : Form
    {
        private int MemberID {  get; set; }
        private string FirstName { get; set; }
        private string LastName { get; set; }
        private string Gender { get; set; }
        private string PhoneNumber { get; set; }
        
        public UpdateMember(int MemberID, string Fname, string Lname,string gender, string Phone)
        {
            InitializeComponent();

            this.ShowInTaskbar = false;

            this.MemberID = MemberID;
            this.FirstName = Fname;
            this.LastName = Lname;  
            this.Gender = gender;
            this.PhoneNumber = Phone;

            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath, "Images", "bg12.jpg");

            if (File.Exists(ImagePath))
            {
                this.BackgroundImage = Image.FromFile(ImagePath);
            }
        }

        private void btnUpdateMember_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPhoneNumber.Text)) // full not emty
            {
                if (!NewMember.isValidPhoneNumber(txtPhoneNumber.Text))
                {
                    MessageBox.Show(".رقم الهاتف غير صحيح", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if(string.IsNullOrEmpty(txtFirstname.Text) || string.IsNullOrEmpty(txtLastName.Text)
                || ( cb_Gender.SelectedIndex != 0 && cb_Gender.SelectedIndex != 1))
            {
                MessageBox.Show("يرجى ملئ جميع المعلومات", "Amigos Gym",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (DialogResult.No == MessageBox.Show("هل انت متاكد من التغييرات", "Amigos Gym",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                return;
            }

            string _gender = "";
            if (cb_Gender.SelectedIndex == 0)
                _gender = "Male";
            if (cb_Gender.SelectedIndex == 1)
                _gender = "Female";

            clsMemberBusinessLogic MemberObj = new clsMemberBusinessLogic(this.MemberID,
                txtFirstname.Text, txtLastName.Text, _gender, txtPhoneNumber.Text,false);

            if (MemberObj.Save())
            {
                MessageBox.Show("تم الحفض بنجاح", "Amigos Gym",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("فشل في تحديث البيانات", "Amigos Gym",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateMember_Load(object sender, EventArgs e)
        {
            txtFirstname.Text = FirstName;
            txtLastName.Text = LastName;

            if (Gender == "Male")
                cb_Gender.SelectedIndex = 0;
            if(Gender == "Female")
                cb_Gender.SelectedIndex = 1;

            txtPhoneNumber.Text = PhoneNumber;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
