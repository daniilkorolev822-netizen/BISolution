using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.UseCases.Common
{
    public interface IStoragesPair
    {
        public void Synchronize();
        public void SourcesExport(string path);
        public void TargetExport(string path);
    }
}
