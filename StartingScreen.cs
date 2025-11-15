using Guna.UI2.WinForms;
using LogicTier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AmigosGymProject
{
    public partial class StartingScreen : Form
    {
        public StartingScreen()
        {
            InitializeComponent();
            
            this.DoubleBuffered = true;

            string ImagePath = Path.Combine(Application.StartupPath,"Images", "handCover.jpg");

            if (File.Exists(ImagePath))
                this.BackgroundImage = Image.FromFile(ImagePath);
            else
                MessageBox.Show("Can't Find The BG.");
        }

        private void StartingScreen_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("المرجو ادخال الاسم و الرقم السري", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsMemberBusinessLogic.IsCorrectCredentials(txtUsername.Text, txtPassword.Text))
            {
                Dashboard2 dashboard = new Dashboard2();
                dashboard.ShowDialog();
            }
            else
            {
                MessageBox.Show("هذا المستخدم غير موجود", "Amigos Gym", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
