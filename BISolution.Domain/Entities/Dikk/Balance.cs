using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Dikk
{
    [RowRange(2,0)]
    public class Balance : IEntity
    {
        [ColumnValue(2)]
        public string Id { get; set; }
        [ColumnValue(3)]
        public float Count { get; set; }
        [ColumnValue(4)]
        public float Money { get; set; }
        [ColumnValue(1)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
