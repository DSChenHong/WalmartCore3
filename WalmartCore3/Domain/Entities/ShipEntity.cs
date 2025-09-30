using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities.Ship
{

    public class ShipEntity
    {
        public Order order { get; set; }
        public Errors errors { get; set; }
    }




    public class Errors
    {
        public Error[] error { get; set; }
    }

    public class Error
    {
        public string code { get; set; }
        public string field { get; set; }
        public string description { get; set; }
        public string info { get; set; }
        public string severity { get; set; }
        public string category { get; set; }
        public Erroridentifiers errorIdentifiers { get; set; }
    }

    public class Erroridentifiers
    {
        public object[] entry { get; set; }
    }



    public class Order
    {
        public string purchaseOrderId { get; set; }
        public string customerOrderId { get; set; }
        public string customerEmailId { get; set; }
        public string orderType { get; set; }
        public string originalCustomerOrderID { get; set; }
        public long orderDate { get; set; }
        public string buyerId { get; set; }
        public string mart { get; set; }
        public bool isGuest { get; set; }
        public Shippinginfo shippingInfo { get; set; }
        public Orderlines orderLines { get; set; }
        public string[] paymentTypes { get; set; }
        public Ordersummary orderSummary { get; set; }
        public Pickupperson[] pickupPersons { get; set; }
        public Shipnode shipNode { get; set; }
    }

    public class Shippinginfo
    {
        public string phone { get; set; }
        public long estimatedDeliveryDate { get; set; }
        public long estimatedShipDate { get; set; }
        public string methodCode { get; set; }
        public Postaladdress postalAddress { get; set; }
    }

    public class Postaladdress
    {
        public string name { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string postalCode { get; set; }
        public string country { get; set; }
        public string addressType { get; set; }
    }

    public class Orderlines
    {
        public Orderline[] orderLine { get; set; }
    }

    public class Orderline
    {
        public string lineNumber { get; set; }
        public Item item { get; set; }
        public Charges charges { get; set; }
        public Orderlinequantity orderLineQuantity { get; set; }
        public long statusDate { get; set; }
        public Orderlinestatuses orderLineStatuses { get; set; }
        public string returnOrderId { get; set; }
        public Refund refund { get; set; }
        public string originalCarrierMethod { get; set; }
        public string referenceLineId { get; set; }
        public Fulfillment fulfillment { get; set; }
        public string intentToCancel { get; set; }
        public string configId { get; set; }
        public string sellerOrderId { get; set; }
    }

    public class Item
    {
        public string productName { get; set; }
        public string sku { get; set; }
        public string imageUrl { get; set; }
        public Weight weight { get; set; }
    }

    public class Weight
    {
        public string value { get; set; }
        public string unit { get; set; }
    }

    public class Charges
    {
        public Charge[] charge { get; set; }
    }

    public class Charge
    {
        public string chargeType { get; set; }
        public string chargeName { get; set; }
        public Chargeamount chargeAmount { get; set; }
        public Tax tax { get; set; }
    }

    public class Chargeamount
    {
        public string currency { get; set; }
        public decimal amount { get; set; }
    }

    public class Tax
    {
        public string taxName { get; set; }
        public Taxamount taxAmount { get; set; }
    }

    public class Taxamount
    {
    }

    public class Orderlinequantity
    {
        public string unitOfMeasurement { get; set; }
        public string amount { get; set; }
    }

    public class Orderlinestatuses
    {
        public Orderlinestatu[] orderLineStatus { get; set; }
    }

    public class Orderlinestatu
    {
        public string status { get; set; }
        public Statusquantity statusQuantity { get; set; }
        public string cancellationReason { get; set; }
        public Trackinginfo trackingInfo { get; set; }
        public Returncenteraddress returnCenterAddress { get; set; }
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

    public class Refund
    {
        public string refundId { get; set; }
        public string refundComments { get; set; }
        public Refundcharges refundCharges { get; set; }
    }

    public class Refundcharges
    {
        public Refundcharge[] refundCharge { get; set; }
    }

    public class Refundcharge
    {
        public string refundReason { get; set; }
        public Charge1 charge { get; set; }
    }

    public class Charge1
    {
    }

    public class Fulfillment
    {
        public string fulfillmentOption { get; set; }
        public string shipMethod { get; set; }
        public string storeId { get; set; }
        public long pickUpDateTime { get; set; }
        public string pickUpBy { get; set; }
        public string shippingProgramType { get; set; }
    }

    public class Ordersummary
    {
        public Totalamount totalAmount { get; set; }
        public Ordersubtotal[] orderSubTotals { get; set; }
    }

    public class Totalamount
    {
        public decimal currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Ordersubtotal
    {
        public string subTotalType { get; set; }
        public Totalamount1 totalAmount { get; set; }
    }

    public class Totalamount1
    {
        public decimal currencyAmount { get; set; }
        public string currencyUnit { get; set; }
    }

    public class Shipnode
    {
        public string type { get; set; }
        public string name { get; set; }
        public string id { get; set; }
    }

    public class Pickupperson
    {
        public Name name { get; set; }
        public Phone phone { get; set; }
    }

    public class Name
    {
        public string completeName { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public string generalSuffix { get; set; }
        public string maturitySuffix { get; set; }
        public string titleOfRespect { get; set; }
        public bool empty { get; set; }
    }

    public class Phone
    {
        public string id { get; set; }
        public string areaCode { get; set; }
        public string extension { get; set; }
        public string completeNumber { get; set; }
        public string type { get; set; }
        public string subscriberNumber { get; set; }
        public string countryCode { get; set; }
    }

}
