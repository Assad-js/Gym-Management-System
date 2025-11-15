using LogicTier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmigosGymProject
{
    internal class clsPaymentScheduler
    {
        private static DateTime GetLastCheckDate()
        {
            string lascheck = Properties.Settings.Default.LastCheck;
            return string.IsNullOrEmpty(lascheck) ? DateTime.MinValue : DateTime.Parse(lascheck);
        }

        private static bool UpdatePaymentStatus()
        {
            return clsMembershipBusinessLogic.UpdatePaymentsStatus();
        }

        private static void SaveLastCheckTo(DateTime todayDate)
        {
            Properties.Settings.Default.LastCheck = todayDate.ToString("yyyy-MM-dd");
            Properties.Settings.Default.Save();
        }

        public static void CheckPaymentStatusIfOverDue()
        {
            DateTime lastCheck = GetLastCheckDate();
            DateTime Today = DateTime.Today;

          if ((Today - lastCheck).TotalHours >= 24)
           {
                if (UpdatePaymentStatus())
                {
                    SaveLastCheckTo(Today);
                }
           }
        }

    }
}
