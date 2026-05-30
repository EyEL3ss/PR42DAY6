using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Models;

namespace Test
{
    public class DBService
    {
      public DBService()
        {
            context = new Pr42day6secondContext();
        }
        private static DBService? instance;
        public static DBService? Instance
        {
            get
            {
                if (instance == null)
                    instance = new DBService();
                return instance;
            }
        }
        private Pr42day6secondContext context;
        public Pr42day6secondContext Context => context;
    }
}
