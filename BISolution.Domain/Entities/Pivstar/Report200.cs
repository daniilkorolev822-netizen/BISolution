using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.Domain.Entities.Pivstar
{
    [RowRange(5, 1)]
    public class Report200 : IEntity
    {
        [ColumnValue(3)]
        public string Id { get; set; }

        [ColumnValue(4)]
        public string Report { get; set; }
        [ColumnValue(5)]
        public string Agent { get; set; }
        [ColumnValue(6)]
        public string Counterparty { get; set; }
        [ColumnValue(7)]
        public string Tier { get; set; }
        [ColumnValue(8)]
        public string Point { get; set; }

        [ColumnValue(9)]
        public Dictionary<string, string> Attributes { get; set; }

        [ColumnValue(10)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
