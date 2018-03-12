using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reskilling_Panel
{
    class ImportDataEventArgs
    {
        public string Message { get; }

        public ImportDataEventArgs(string mes)
        {
            Message = mes;
        }
    }
}
