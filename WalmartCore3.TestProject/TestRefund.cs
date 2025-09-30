using System;
using System.Collections.Generic;
using System.Text;
using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestRefund : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            RefundArg RefundArg = new RefundArg()
            {
                //最大限制数目200个
                //limit = "5",
                //replacementInfo = "true"
                //customerOrderId = "200011058707599",
                limit = "200",
                //returnCreationStartDate = "2013-08-16T10:30:15Z"
                //customerRefundId = "200010221920592",
                //sku = "CW12H0275",
                //目标是已出库的订单(已经出货，已经送达)
                //status = "Shipped,Delivered",
                //shipNodeType = "WFSFulfilled",
                //createdStartDate = "2022-01-01"
            };
            RefundArg.status = "INITIATED,DELIVERED";
            RefundArg.returnCreationStartDate = DateTime.Now.AddDays(-30).ToString("yyyy-MM-ddTHH:mm:ssZ");
            var rs = await Client.Refund.GetListAsync(RefundArg);
            Assert.NotNull(rs);
        }



        [Fact]
        public async void TestQuery()
        {
            string query = "?limit=200&hasMoreElements=true&soIndex=5101&poIndex=200&partnerId=10000011519&sellerId=11525&createdStartDate=2022-01-01&createdEndDate=2022-08-24T06:13:41.945Z&shipNodeType=WFSFulfilled";            
            var rs = await Client.Refund.GetListAsync(query);
            Assert.NotNull(rs);
        }


        

    }
}
