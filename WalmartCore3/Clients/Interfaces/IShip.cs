using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Args.Shipment;

namespace WalmartCore3.Clients.Interfaces
{
    public interface IShip
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<Domain.Entities.Ship.ShipEntity> CreateAsync(string purchaseOrderId,ShipmentArg arg);



    }
}
