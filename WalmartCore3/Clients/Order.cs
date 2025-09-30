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
    public class Order : ClientBase, IOrder
    {
        private const string RESOURCE = "v3/orders";

        public Order(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<OrderEntity> GetListAsync(OrderArg orderArg = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(orderArg?.limit) && Convert.ToInt64(orderArg?.limit) > 200)
                {
                    throw new DataException("Walmart OpenAPI最多允许一次性拉取200条数据");
                }

                if (orderArg != null)
                {
                    orderArg.shipNodeType = (string.IsNullOrEmpty(orderArg.shipNodeType) ? "WFSFulfilled" : orderArg.shipNodeType);
                    //强制将条件调整为已经出货或者已经送达
                    orderArg.status = "Shipped,Delivered";
                }
                else
                {
                    orderArg = new OrderArg
                    {
                        shipNodeType = "WFSFulfilled",
                        //强制将条件调整为已经出货或者已经送达
                        status = "Shipped,Delivered"
                    };
                }

                base.BaseResource = "v3/orders";
                return await GetDataAsync<OrderArg, OrderEntity>(orderArg);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据偏移量，继续获取
        /// </summary>
        /// <param name="orderQuery"></param>
        /// <returns></returns>
        public async Task<OrderEntity> GetListAsync(string orderQuery)
        {
            try
            {
                base.BaseResource = "v3/orders" + orderQuery;
                return await GetDataAsync<OrderArg, OrderEntity>(null);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

