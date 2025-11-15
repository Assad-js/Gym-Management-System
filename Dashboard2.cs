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
    public partial class Dashboard2 : Form
    {
        public Dashboard2()
        {
            InitializeComponent();
            this.ShowInTaskbar = false;

            btn_allmembers.HoverState.BorderColor = Color.DeepSkyBlue;
            btnAddNewMember.HoverState.BorderColor = Color.DeepSkyBlue;
            //btnSettings.HoverState.BorderColor = Color.DeepSkyBlue;
            btnPayments.HoverState.BorderColor = Color.DeepSkyBlue;

            btn_allmembers.HoverState.FillColor = btnAddNewMember.FillColor;
            btnAddNewMember.HoverState.FillColor = btnAddNewMember.FillColor;
           // btnSettings.HoverState.FillColor = btnSettings.FillColor;
            btnPayments.HoverState.FillColor = btnPayments.FillColor;


            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath, "Images", "bg12.jpg");

            if(File.Exists(ImagePath) )
            {
                this.BackgroundImage = Image.FromFile(ImagePath);
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnAddNewMember_Click(object sender, EventArgs e)
        {
            NewMember newMember = new NewMember();
            newMember.ShowDialog();
            
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            DataTable testData = clsMemberBusinessLogic.MembersWithOverDuePaymentStatus();
            if(testData == null || testData.Rows.Count < 1)
            {
               MessageBox.Show("لا يوجد مشتركين بدون اداء", "Amigos Gym",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Payments item = new Payments();
            item.ShowDialog();
        }
        
       

        private void Dashboard2_Load(object sender, EventArgs e)
        {
            UpdatDashboard();
        }



        private void UpdatDashboard()
        {
            label_MembersCount.Text = clsMemberBusinessLogic.Count_AllMembers().ToString();
            label_AllMembersHaveToPay.Text = clsMemberBusinessLogic.Count_AllMembersHaveToPay().ToString();
            label_MembersHaveToPayToday.Text = clsMemberBusinessLogic.Count_AllMembersHaveToPayToday().ToString();

            label_NewMembersCount.Text = clsMemberBusinessLogic.Count_NewMembersThisMonth().ToString();
             
            label_MensCount.Text = clsMemberBusinessLogic.Count_ByGender("Male").ToString();
            label_WomensCount.Text = clsMemberBusinessLogic.Count_ByGender("Female").ToString();
        }

        private void Dashboard2_Activated(object sender, EventArgs e)
        {
            UpdatDashboard();
            
        }

        private void btn_allmembers_Click(object sender, EventArgs e)
        {
            OverDuePayments item = new OverDuePayments();
            item.ShowDialog();
        }

    }
}
