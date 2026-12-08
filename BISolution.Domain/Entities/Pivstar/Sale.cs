using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Pivstar
{
    [RowRange(8,1)]
    public class Sale : IEntity
    {
        [ColumnValue(1)]
        public string Id { get; set; }
        [ColumnValue(2)]
        public string Nomenclature { get; set; }

        //Значения в рублях
        [ColumnValue(4)]
        public float PlannedMoney { get; set; }
        [ColumnValue(5)]
        public float RealMoney { get; set; }
        [ColumnValue(6)]
        public float DeltaMoney { get; set; }

        //Значения в единицах
        [ColumnValue(12)]
        public float PlannedCount { get; set; }
        [ColumnValue(13)]
        public float RealCount { get; set; }
        [ColumnValue(14)]
        public float DeltaCount { get; set; }

        //Значения наценки в рублях
        [ColumnValue(9)]
        public float MarkupPlanned { get; set; }
        [ColumnValue(10)]
        public float MarkupReal { get; set; }
        [ColumnValue(11)]
        public float MarkupDelta { get; set; }

        [ColumnValue(15)]
        public string Unit { get; set; }
        [ColumnValue(3)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
