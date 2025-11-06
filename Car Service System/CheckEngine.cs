using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Service_System
{
    public class CheckEngine : IServiceTask
    {
        public void Execute()
        {
            Console.WriteLine("Muherrik veziyyeti yoxlanildi");
        } 
        public void CheckEngine1()
        {
            Execute ();
        }
    }
}
