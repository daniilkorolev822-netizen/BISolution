using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Nestle
{
    [RowRange(2,0)]
    public class Report08 : IEntity
    {
        [ColumnValue(3)]
        public string Id { get; set; }
        [ColumnValue(57)]
        public string DocumentNumber { get; set; }
        [ColumnValue(67)]
        public float DocumentSum { get; set; }
        [ColumnValue(60)]
        public string DocumentDate { get; set; }
        [ColumnValue(61)]
        public string DeliveryDate { get; set; }
        public DateTime EntryDate { get; set; } = DateTime.Now;
        public int PeriodId => 0;
    }
}
