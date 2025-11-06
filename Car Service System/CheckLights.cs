using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Car_Service_System
{
    public  class CheckLights:IServiceTask 
    {
        public void Execute()
        {
            Console.WriteLine("Ishiq sistemi yoxlanildi");
        }
        public void CheckLights1()
        {
            Execute ();
        }
    }
}
