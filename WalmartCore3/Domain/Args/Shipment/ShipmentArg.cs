using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Args.Shipment
{
    public class ShipmentArg
    {
        public Ordershipment orderShipment { get; set; }
    }

    public class Ordershipment
    {
        public string processMode { get; set; }
        public Orderlines orderLines { get; set; }
    }

    public class Orderlines
    {
        public Orderline[] orderLine { get; set; }
    }

    public class Orderline
    {
        public string lineNumber { get; set; }
        public bool intentToCancelOverride { get; set; }
        public string sellerOrderId { get; set; }
        public Orderlinestatuses orderLineStatuses { get; set; }
        public string sellerOrderNo { get; set; }
    }

    public class Orderlinestatuses
    {
        public Orderlinestatu[] orderLineStatus { get; set; }
    }

    public class Orderlinestatu
    {
        public string status { get; set; }
        public Asn asn { get; set; }
        public Statusquantity statusQuantity { get; set; }
        public Trackinginfo trackingInfo { get; set; }
        public Currenttrackinginfo currentTrackingInfo { get; set; }
        public Returncenteraddress returnCenterAddress { get; set; }
    }

    public class Asn
    {
        public string packageASN { get; set; }
        public string palletASN { get; set; }
    }

    public class Statusquantity
    {
        public string unitOfMeasurement { get; set; }
        public string amount { get; set; }
    }

    public class Trackinginfo
    {
        public long shipDateTime { get; set; }
        public Carriername carrierName { get; set; }
        public string methodCode { get; set; }
        public string trackingNumber { get; set; }
        public string trackingURL { get; set; }
    }

    public class Carriername
    {
        public string otherCarrier { get; set; }
        public string carrier { get; set; }
    }

    public class Currenttrackinginfo
    {
        public string trackingNumber { get; set; }
    }

    public class Returncenteraddress
    {
        public string name { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }
        public string dayPhone { get; set; }
        public string emailId { get; set; }
    }

}
