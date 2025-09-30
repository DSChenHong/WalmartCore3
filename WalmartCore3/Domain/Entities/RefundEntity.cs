using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities.Refund
{


    public class RefundEntity
    {
        public Meta meta { get; set; }
        public Returnorder[] returnOrders { get; set; }
    }

    public class Meta
    {
        public int totalCount { get; set; }
        public int limit { get; set; }
        public string nextCursor { get; set; }
    }

    public class Returnorder
    {
        public string returnOrderId { get; set; }
        public string customerEmailId { get; set; }
        public Customername customerName { get; set; }
        public string customerOrderId { get; set; }
        public DateTime returnOrderDate { get; set; }
        public DateTime returnByDate { get; set; }
        public string refundMode { get; set; }
        public Totalrefundamount totalRefundAmount { get; set; }
        public Returnlinegroup[] returnLineGroups { get; set; }
        public Returnorderline[] returnOrderLines { get; set; }
        public Returnchannel returnChannel { get; set; }
    }

    public class Customername
    {
        public string firstName { get; set; }
        public string lastName { get; set; }
    }

    public class Totalrefundamount
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Returnchannel
    {
        public string channelName { get; set; }
    }

    public class Returnlinegroup
    {
        public int groupNo { get; set; }
        public Returnline[] returnLines { get; set; }
        public Label[] labels { get; set; }
        public bool returnExpectedFlag { get; set; }
    }

    public class Returnline
    {
        public int returnOrderLineNumber { get; set; }
    }

    public class Label
    {
        public string labelImageURL { get; set; }
        public Carrierinfolist[] carrierInfoList { get; set; }
    }

    public class Carrierinfolist
    {
        public string carrierId { get; set; }
        public string carrierName { get; set; }
        public string serviceType { get; set; }
        public string trackingNo { get; set; }
    }

    public class Returnorderline
    {
        public int returnOrderLineNumber { get; set; }
        public int salesOrderLineNumber { get; set; }
        public string returnReason { get; set; }
        public string purchaseOrderId { get; set; }
        public int purchaseOrderLineNumber { get; set; }
        public bool isReturnForException { get; set; }
        public Item item { get; set; }
        public Charge[] charges { get; set; }
        public Unitprice unitPrice { get; set; }
        public object[] itemReturnSettings { get; set; }
        public Chargetotal[] chargeTotals { get; set; }
        public int cancellableQty { get; set; }
        public Quantity quantity { get; set; }
        public bool returnExpectedFlag { get; set; }
        public bool isFastReplacement { get; set; }
        public bool isKeepIt { get; set; }
        public bool lastItem { get; set; }
        public float refundedQty { get; set; }
        public float rechargeableQty { get; set; }
        public Returntrackingdetail[] returnTrackingDetail { get; set; }
        public string status { get; set; }
        public DateTime statusTime { get; set; }
        public string currentDeliveryStatus { get; set; }
        public string currentRefundStatus { get; set; }
        public Currenttrackingstatus[] currentTrackingStatuses { get; set; }
        public string refundChannel { get; set; }
        public Refundchannel[] refundChannels { get; set; }
    }

    public class Item
    {
        public string sku { get; set; }
        public string productName { get; set; }
        public Itemweight itemWeight { get; set; }
    }

    public class Itemweight
    {
        public string unitOfMeasure { get; set; }
        public float measurementValue { get; set; }
    }

    public class Unitprice
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Quantity
    {
        public string unitOfMeasure { get; set; }
        public float measurementValue { get; set; }
    }

    public class Charge
    {
        public string chargeCategory { get; set; }
        public string chargeName { get; set; }
        public Chargeperunit chargePerUnit { get; set; }
        public bool isDiscount { get; set; }
        public bool isBillable { get; set; }
        public Tax[] tax { get; set; }
        public Reference[] references { get; set; }
        public Excesscharge excessCharge { get; set; }
    }

    public class Chargeperunit
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Excesscharge
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Tax
    {
        public string taxName { get; set; }
        public Excesstax excessTax { get; set; }
        public Taxperunit taxPerUnit { get; set; }
    }

    public class Excesstax
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Taxperunit
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Reference
    {
        public string name { get; set; }
        public string value { get; set; }
    }

    public class Chargetotal
    {
        public string name { get; set; }
        public Value value { get; set; }
    }

    public class Value
    {
        public float currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Returntrackingdetail
    {
        public int sequenceNo { get; set; }
        public string eventTag { get; set; }
        public string eventDescription { get; set; }
        public DateTime eventTime { get; set; }
        public Reference1[] references { get; set; }
    }

    public class Reference1
    {
        public string name { get; set; }
        public object value { get; set; }
    }

    public class Currenttrackingstatus
    {
        public string status { get; set; }
        public DateTime statusTime { get; set; }
        public string currentRefundStatus { get; set; }
        public Quantity1 quantity { get; set; }
    }

    public class Quantity1
    {
        public string unitOfMeasure { get; set; }
        public float measurementValue { get; set; }
    }

    public class Refundchannel
    {
        public string refundChannelName { get; set; }
        public Quantity2 quantity { get; set; }
    }

    public class Quantity2
    {
        public float measurementValue { get; set; }
    }


}
