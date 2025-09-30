using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities.Refund;

namespace WalmartCore3.Clients.Interfaces
{
    public interface IRefund
    {
        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="RefundCodeArr"></param>
        /// <returns></returns>
        public Task<RefundEntity> GetListAsync(RefundArg RefundArg);


        /// <summary>
        /// 查询订单信息
        /// </summary>
        /// <param name="RefundCodeArr"></param>
        /// <returns></returns>
        public Task<RefundEntity> GetListAsync(string RefundQuery);
        

    }
}
