using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Data.Enums
{
    public enum OrderStatus
    {
        New = 1,          // Новый
        InProgress = 2,   // Выполняется
        Completed = 3     // Выполнен
    }
}
