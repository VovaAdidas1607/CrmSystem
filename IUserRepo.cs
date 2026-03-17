using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IUserRepo
    {
        public Client GetUserById(int userid);
    }
}
