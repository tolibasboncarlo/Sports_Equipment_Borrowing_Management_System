using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Equipment_Borrowing_Management_System
{
    public class Bridge
    {
        public static void OpenForm(Form currentForm, Form nextForm)
        {
            nextForm.Show();
            currentForm.Hide();
        }

    }
}
