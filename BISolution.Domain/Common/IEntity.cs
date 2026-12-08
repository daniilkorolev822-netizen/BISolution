using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.Domain.Common
{
    public interface IEntity
    {
        public string Id { get; set; }
        public DateTime EntryDate { get; set; }
        public int PeriodId { get; }
    }
}
