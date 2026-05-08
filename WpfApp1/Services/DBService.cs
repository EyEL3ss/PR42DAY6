using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WpfApp1.Models;

namespace WpfApp1.Services
{
    public class DBService
    {
        private DBService()
        {
            context = new Pr42day6Context();
        }

        private static DBService? instance;
        public static DBService Instance
        {
            get
            {
                if (instance == null)
                    instance = new DBService();
                return instance;
            }
        }

        private Pr42day6Context context;
        public Pr42day6Context Context => context;
    }
}
