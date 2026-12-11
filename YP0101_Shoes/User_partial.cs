using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YP0101_Shoes
{
    public partial class User
    {
        public static User currentUser {  get; set; }

        public bool IsAdmin
        {
            get {  return RoleID == 1; }
        }
    }
}
