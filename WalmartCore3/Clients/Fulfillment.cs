using WalmartCore3.Clients.Interfaces;
using WalmartCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities;

namespace WalmartCore3.Clients
{
    public class Fulfillment : ClientBase, IFulfillment
    {
        private const string RESOURCE = "v3/fulfillment";

        public Fulfillment(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取物流单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<Domain.Entities.WFSFulfillment.FulfillmentEntity> GetFulfillmentAsync(string shipmentId)
        {
            try
            {
                base.BaseResource = $"v3/fulfillment/inbound-shipments?shipmentId={shipmentId}";
                return await GetDataAsync<Domain.Entities.WFSFulfillment.FulfillmentEntity>();
            }
            catch (Exception)
            {
                throw;
            }
        }



        /// <summary>
        /// 获取物流单item
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<Domain.Entities.WFSFulfillment.FulfillmentItemEntity.FulfillmentItemEntity> GetFulfillmentItemAsync(string shipmentId)
        {
            try
            {
                base.BaseResource = $"v3/fulfillment/inbound-shipment-items?shipmentId={shipmentId}";
                return await GetDataAsync<Domain.Entities.WFSFulfillment.FulfillmentItemEntity.FulfillmentItemEntity>();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

