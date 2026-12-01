using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Equipment_Borrowing_Management_System
{
    public class Equipment_Class
    {
        public int equipment_id { get; set; }
        public string equipment_name{ get; set; }
        public string category{ get; set; }
        public int total_quantity{ get; set; }
        public int  available_quantity { get; set; }


    }
    public class RecordCheckerEquipment
    {
        public int MaxID { get; set; }
    }

    public class InstantiateEquipment
    {
        public static Equipment_Class equipmentClass = new Equipment_Class();
        public static RecordChecker recordChecker = new RecordChecker();
    }
}
