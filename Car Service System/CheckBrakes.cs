using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Service_System
{
    public  class CheckBrakes:IServiceTask
    {
        public void Execute()
        {
            Console.WriteLine("Eylec sistemi yoxlanildi");
        }
        public void CheckBrakes1()
        {
            Execute ();
        }
        
        
    }
}
