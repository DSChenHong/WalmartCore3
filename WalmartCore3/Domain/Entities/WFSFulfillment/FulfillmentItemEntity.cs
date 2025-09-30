using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities.WFSFulfillment.FulfillmentItemEntity
{
    public class FulfillmentItemEntity
    {
        public Headers headers { get; set; }
        public Payload[] payload { get; set; }
    }

    public class Headers
    {
        public int limit { get; set; }
        public int offset { get; set; }
        public int totalCount { get; set; }
    }

    public class Payload
    {
        public string inboundOrderId { get; set; }
        public string shipmentId { get; set; }
        public string gtin { get; set; }
        public string sku { get; set; }
        public string itemDesc { get; set; }
        public int itemQty { get; set; }
        public int vendorPackQty { get; set; }
        public int innerPackQty { get; set; }
        public int receivedQty { get; set; }
        public int damagedQty { get; set; }
        public decimal fillRate { get; set; }
        public DateTime expectedDeliveryDate { get; set; }
        public DateTime updatedExpectedDeliveryDate { get; set; }
    }

}
