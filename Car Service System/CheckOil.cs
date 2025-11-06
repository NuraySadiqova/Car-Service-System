using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Service_System
{
    public  class CheckOil:IServiceTask
    {
        public void Execute()
        {
            Console.WriteLine("Yag seviyyesi yoxlanildi");
        }
        public void CheckOil1()
        {
            Execute();
        }
    }
}
