using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Pivstar
{
    [RowRange(2,0)]
    public class Expenditure : IEntity
    {
        [ColumnValue(2)]
        public string Id { get; set; }

        [ColumnValue(1)]
        public string Project { get; set; }

        //Значения в рублях
        [ColumnValue(4)]
        public float PlannedMoney { get; set; }
        [ColumnValue(5)]
        public float RealMoney { get; set; }
        [ColumnValue(6)]
        public float DeltaMoney { get; set; }

        [ColumnValue(3)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
