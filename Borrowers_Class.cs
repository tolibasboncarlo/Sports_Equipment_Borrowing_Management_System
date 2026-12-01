using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Equipment_Borrowing_Management_System
{
    public class Borrowers_Class
    {
        public int Borrower_Id { get; set; }
        public string Student_Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Course { get; set; }
        public string Year_Level { get ; set; }
        public string Contact_No { get; set; }


    }
    public class RecordChecker
    {
        public int MaxID { get; set; }
    }

    public class Instantiate
    {
        public static Borrowers_Class borrowersClass= new Borrowers_Class();
        public static RecordChecker recordChecker = new RecordChecker();
    }
}
