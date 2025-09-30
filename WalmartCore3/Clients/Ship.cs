using WalmartCore3.Clients.Interfaces;
using WalmartCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities;
using WalmartCore3.Domain.Entities.Ship;
using WalmartCore3.Domain.Args.Shipment;

namespace WalmartCore3.Clients
{
    public class Ship : ClientBase, IShip
    {
        private const string RESOURCE = "v3/orders";

        public Ship(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<ShipEntity> CreateAsync(string purchaseOrderId,ShipmentArg arg = null)
        {
            try
            {
                base.BaseResource = $"v3/orders/{purchaseOrderId}/shipping";
                return await PostDataAsync<ShipmentArg, ShipEntity>(arg);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}

