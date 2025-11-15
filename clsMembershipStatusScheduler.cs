using LogicTier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AmigosGymProject
{
    internal class clsMembershipStatusScheduler
    {
        private static DateTime _GetLastCheckDate()
        {
           string date= Properties.Settings.Default.MembershipLastCheck;

            return string.IsNullOrEmpty(date)  ? DateTime.MinValue : DateTime.Parse(date);
        }

        private static bool UpdateMembershipStatus()
        {
            return clsMembershipBusinessLogic.UpdateMembershipsStatus();
        }

        private static void SaveLastCheckTo(DateTime date)
        {
            Properties.Settings.Default.MembershipLastCheck = date.ToString();
            Properties.Settings.Default.Save();
        }

        public static void CheckMembershipStatus()
        {
            DateTime lastcheck = _GetLastCheckDate();
            DateTime Today = DateTime.Today;

            if((Today - lastcheck).Days >= 7)
            {
                if (UpdateMembershipStatus())
                {
                    SaveLastCheckTo(Today);
                }
            }
        }
    }
}
