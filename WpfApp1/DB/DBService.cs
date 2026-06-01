using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Models;

namespace WpfApp1.DB
{
    public class DBService
    {
       private DBService()
        {
            context = new TestContext();
        }
        private static DBService instance;

        public static DBService Instance
        {
            get
            {
                if (instance == null)
                    instance = new DBService();
                return instance;
            }
        }
        private TestContext context;

        public TestContext Context => context;
    }
}
