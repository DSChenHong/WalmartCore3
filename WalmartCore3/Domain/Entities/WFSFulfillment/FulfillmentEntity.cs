using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities.WFSFulfillment
{
    public class FulfillmentEntity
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
        public Shiptoaddress shipToAddress { get; set; }
        public Returnaddress returnAddress { get; set; }
        public string status { get; set; }
        public DateTime createdDate { get; set; }
        public int shipmentUnits { get; set; }
        public int receivedUnits { get; set; }
        public DateTime expectedDeliveryDate { get; set; }
        public DateTime updatedExpectedDeliveryDate { get; set; }
        public string[] trackingNo { get; set; }
        public string carrierName { get; set; }
        public string movedShipmentId { get; set; }
    }

    public class Shiptoaddress
    {
        public string fcName { get; set; }
        public string addressLine1 { get; set; }
        public string city { get; set; }
        public string stateCode { get; set; }
        public string countryCode { get; set; }
        public string postalCode { get; set; }
    }

    public class Returnaddress
    {
        public string addressLine1 { get; set; }
        public string city { get; set; }
        public string stateCode { get; set; }
        public string countryCode { get; set; }
        public string postalCode { get; set; }
    }

}
