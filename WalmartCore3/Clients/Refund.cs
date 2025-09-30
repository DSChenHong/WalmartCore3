using WalmartCore3.Clients.Interfaces;
using WalmartCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities;
using WalmartCore3.Domain.Entities.Refund;

namespace WalmartCore3.Clients
{
    public class Refund : ClientBase, IRefund
    {
        private const string RESOURCE = "v3/returns";

        public Refund(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="RefundArg"></param>
        /// <returns></returns>
        public async Task<RefundEntity> GetListAsync(RefundArg RefundArg = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(RefundArg?.limit) && Convert.ToInt64(RefundArg?.limit) > 200)
                {
                    throw new DataException("Walmart OpenAPI最多允许一次性拉取200条数据");
                }

                if (RefundArg != null)
                {
                    if (!string.IsNullOrEmpty(RefundArg.returnCreationStartDate) && string.IsNullOrEmpty(RefundArg.returnCreationEndDate))
                    {
                        RefundArg.returnCreationEndDate = DateTime.Now.AddDays(2).ToString("yyyy-MM-ddTHH:mm:ssZ");
                    }
                }
                else
                {
                   
                }

                base.BaseResource = "v3/returns";
                return await GetDataAsync<RefundArg, RefundEntity>(RefundArg);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 根据偏移量，继续获取
        /// </summary>
        /// <param name="RefundQuery"></param>
        /// <returns></returns>
        public async Task<RefundEntity> GetListAsync(string RefundQuery)
        {
            try
            {
                base.BaseResource = "v3/returns" + RefundQuery;
                return await GetDataAsync<RefundArg, RefundEntity>(null);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}

