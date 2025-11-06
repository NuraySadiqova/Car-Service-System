using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_Service_System
{
    public  class CarService
    {
        public delegate void ServiceDelegate();

        public ServiceDelegate ServiceChain;
        

        public void PerformService()
        {
            if (ServiceChain != null)
            {
                Console.WriteLine("Seçilmiş xidmətlər yerinə yetirilir");
                ServiceChain.Invoke();
            }
            else
            {
                Console.WriteLine("Hech bir xidmet sechilmeyib");
            }
            
                
        }
    }
}
