using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace WalmartCore3.Clients.Interfaces
{
    public interface IOrder
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<Domain.Entities.OrderEntity> GetListAsync(OrderArg orderArg);


        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="orderCodeArr"></param>
        /// <returns></returns>
        public Task<Domain.Entities.OrderEntity> GetListAsync(string orderQuery);
        

    }
}
