using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace WalmartCore3.Clients.Interfaces
{
    public interface IFulfillment
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<Domain.Entities.WFSFulfillment.FulfillmentEntity> GetFulfillmentAsync(string shipmentId);



    }
}
