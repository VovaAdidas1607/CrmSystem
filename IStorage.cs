using System;
using System.Collections.Generic;
using System.Text;

namespace crm
{
    public interface IStorage<T>
    {
        Task SaveAsync (List<T> items);
        List<T> Load ();
    }
}
