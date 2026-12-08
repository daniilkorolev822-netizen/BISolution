using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.UseCases.Common
{
    public class EmailConfiguration
    {
        public string Server { get; set; }
        public int Port { get; set; }
        public bool SSL { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public List<string> Destinations { get; set; }
    }
}
