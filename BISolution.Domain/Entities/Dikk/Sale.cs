using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;
using System.Collections.Generic;

namespace BISolution.Domain.Entities.Dikk
{
    [RowRange(2, 0)]
    public class Sale : IEntity
    {
        [ColumnValue(2)]
        public string Id { get; set; }
        [ColumnValue(3)]
        public string Nomenclature { get; set; }

        [ColumnValue(5)]
        public float PlannedMoney { get; set; }
        [ColumnValue(7)]
        public float RealMoney { get; set; }

        [ColumnValue(4)]
        public float PlannedCount { get; set; }
        [ColumnValue(6)]
        public float RealCount { get; set; }
        [ColumnValue(1)]
        public DateTime EntryDate { get; set; }

        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
