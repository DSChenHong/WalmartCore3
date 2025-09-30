using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Args.Shipment;
using WalmartCore3.Domain.Entities;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestShip : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            //var json = @"{""orderShipment"":{""processMode"":""PARTIAL_UPDATE"",""orderLines"":{""orderLine"":[{""lineNumber"":""1"",""intentToCancelOverride"":false,""sellerOrderId"":""7074921265485713408"",""orderLineStatuses"":{""orderLineStatus"":[{""status"":""Shipped"",""asn"":{""packageASN"":""TH17W092870750424275597189122080427802"",""palletASN"":null},""statusQuantity"":{""unitOfMeasurement"":""EACH"",""amount"":""1""},""trackingInfo"":{""shipDateTime"":1686799478868,""carrierName"":{""otherCarrier"":null,""carrier"":""FedEx""},""methodCode"":""Standard"",""trackingNumber"":""399655361533"",""trackingURL"":null},""currentTrackingInfo"":{""trackingNumber"":""399654099808""},""returnCenterAddress"":null}]},""sellerOrderNo"":null}]}}}";
            //var json = @"{""orderShipment"":{""processMode"":null,""orderLines"":{""orderLine"":[{""lineNumber"":""1"",""intentToCancelOverride"":false,""sellerOrderId"":""7075268535813017600"",""orderLineStatuses"":{""orderLineStatus"":[{""status"":""Shipped"",""asn"":{""packageASN"":""CW12X0520-W0270754057091224657922080427802"",""palletASN"":null},""statusQuantity"":{""unitOfMeasurement"":""EACH"",""amount"":""1""},""trackingInfo"":{""shipDateTime"":1686879591764,""carrierName"":{""otherCarrier"":null,""carrier"":""FedEx""},""methodCode"":""Standard"",""trackingNumber"":""399704530715"",""trackingURL"":null},""currentTrackingInfo"":null,""returnCenterAddress"":null},{""status"":""Shipped"",""asn"":{""packageASN"":""CW12X0520-W0270754057091224657922080427802"",""palletASN"":null},""statusQuantity"":{""unitOfMeasurement"":""EACH"",""amount"":""1""},""trackingInfo"":{""shipDateTime"":1686879598515,""carrierName"":{""otherCarrier"":null,""carrier"":""FedEx""},""methodCode"":""Standard"",""trackingNumber"":""399704530715"",""trackingURL"":null},""currentTrackingInfo"":null,""returnCenterAddress"":null}]},""sellerOrderNo"":null}]}}}";
            var json = @"{
  ""orderShipment"": {
    ""processMode"": null,
    ""orderLines"": {
      ""orderLine"": [
        {
          ""lineNumber"": ""1"",
          ""intentToCancelOverride"": false,
          ""sellerOrderId"": ""7076703136745918464"",
          ""orderLineStatuses"": {
            ""orderLineStatus"": [
              {
                ""status"": ""Shipped"",
                ""asn"": {
                  ""packageASN"": ""TH17A078770768545821729546242080427802"",
                  ""palletASN"": null
                },
                ""statusQuantity"": {
                  ""unitOfMeasurement"": ""EACH"",
                  ""amount"": ""1""
                },
                ""trackingInfo"": {
                  ""shipDateTime"": 1687231418795,
                  ""carrierName"": {
                    ""otherCarrier"": null,
                    ""carrier"": ""FedEx""
                  },
                  ""methodCode"": ""Standard"",
                  ""trackingNumber"": ""780088611719"",
                  ""trackingURL"": null
                },
                ""currentTrackingInfo"": {
                  ""trackingNumber"": null
                },
                ""returnCenterAddress"": null
              }
            ]
          },
          ""sellerOrderNo"": null
        }
      ]
    }
  }
}";

            var shipmentArg = Newtonsoft.Json.JsonConvert.DeserializeObject<ShipmentArg>(json);
            DateTime dt = DateTime.Now;
            long timeStamp = new DateTimeOffset(dt).ToUnixTimeMilliseconds();
            shipmentArg.orderShipment.orderLines.orderLine[0].orderLineStatuses.orderLineStatus[0].trackingInfo.shipDateTime = timeStamp;
            //多产号码
            var rs = await Client.Ship.CreateAsync("108817185602279", shipmentArg);
           
            Assert.NotNull(rs);
        }



        

    }
}
