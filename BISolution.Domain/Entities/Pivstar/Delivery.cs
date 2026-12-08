using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using System;

namespace BISolution.Domain.Entities.Pivstar
{
    [RowRange(3, 0)]
    public class Delivery : IEntity
    {
        [ColumnValue(2)]
        public string Id { get; set; }
        [ColumnValue(3)]
        public string Project { get; set; }
        [ColumnValue(4)]
        public string Tier { get; set; }
        [ColumnValue(5)]
        public string CrossDock { get; set; }
        [ColumnValue(6)]
        public string CauseName { get; set; }
        [ColumnValue(24)]
        public int CauseId { get; set; }
        [ColumnValue(8)]
        public float Received { get; set; }
        [ColumnValue(9)]
        public float ReceivedDal { get; set; }
        [ColumnValue(10)]
        public float ReceivedKor { get; set; }
        [ColumnValue(11)]
        public float ToDelivery { get; set; }
        [ColumnValue(12)]
        public float ToDeliveryDal { get; set; }
        [ColumnValue(13)]
        public float ToDeliveryKor { get; set; }
        [ColumnValue(14)]
        public float ToReturn { get; set; }
        [ColumnValue(15)]
        public float ToReturnDal { get; set; }
        [ColumnValue(16)]
        public float ToReturnKor { get; set; }
        [ColumnValue(21)]
        public float NotInStock { get; set; }
        [ColumnValue(22)]
        public float NotInStockDal { get; set; }
        [ColumnValue(23)]
        public float NotInStockKor{ get; set; }

        [ColumnValue(17)]
        public float DOTLevel { get; set; }
        [ColumnValue(18)]
        public float DOTOrderCount { get; set; }
        [ColumnValue(20)]
        public DateTime EntryDate { get; set; }
        public int PeriodId => int.Parse(EntryDate.ToString("yyyyMM"));
    }
}
