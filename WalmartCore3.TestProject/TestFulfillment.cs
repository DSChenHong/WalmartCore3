using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json.Linq;
using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestFulfillment : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            //var FulfillmentmentArg = Newtonsoft.Json.JsonConvert.DeserializeObject<FulfillmentmentArg>(json);
            //DateTime dt = DateTime.Now;
            //long timeStamp = new DateTimeOffset(dt).ToUnixTimeMilliseconds();
            //FulfillmentmentArg.orderFulfillmentment.orderLines.orderLine[0].orderLineStatuses.orderLineStatus[0].trackingInfo.FulfillmentDateTime = timeStamp;
            var rs = await Client.Fulfillment.GetFulfillmentAsync("4759088GDM");
           
            Assert.NotNull(rs);
        }

        [Fact]
        public async void TestGetItem()
        {
            //var FulfillmentmentArg = Newtonsoft.Json.JsonConvert.DeserializeObject<FulfillmentmentArg>(json);
            //DateTime dt = DateTime.Now;
            //long timeStamp = new DateTimeOffset(dt).ToUnixTimeMilliseconds();
            //FulfillmentmentArg.orderFulfillmentment.orderLines.orderLine[0].orderLineStatuses.orderLineStatus[0].trackingInfo.FulfillmentDateTime = timeStamp;
            var rs = await Client.Fulfillment.GetFulfillmentItemAsync("0677043GDM");

            Assert.NotNull(rs);
        }





    }
}
