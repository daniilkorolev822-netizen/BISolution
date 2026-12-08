using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Pivstar
{
    [RowRange(9,0)]
    public class Duty :  IEntity
    {
        [ColumnValue(2)]
        public string Id { get; set; }
        [ColumnValue(3)]
        public string Agent { get; set; }
        [ColumnValue(4)]
        public string Project { get; set; }
        [ColumnValue(5)]
        public string Tier { get; set; }
        [ColumnValue(6)]
        public string Chain { get; set; }
        [ColumnValue(7)]
        public string TaxpayerId { get; set; }
        [ColumnValue(8)]
        public string Code { get; set; }
        [ColumnValue(9)]
        public string Folder { get; set; }
        [ColumnValue(10)]
        public float Value { get; set; }
        [ColumnValue(11)]
        public float Overdue { get; set; }
        [ColumnValue(16)]
        public float Receipts { get; set; }
        [ColumnValue(17)]
        public float Sales { get; set; }
        [ColumnValue(18)]
        public float ThresholdSeven { get; set; }
        [ColumnValue(19)]
        public float ThresholdTwenty { get; set; }
        [ColumnValue(20)]
        public float ThresholdFourty { get; set; }
        [ColumnValue(21)]
        public float ThresholdInfinity { get; set; }
        [ColumnValue(1)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
