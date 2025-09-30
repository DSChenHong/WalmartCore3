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
    public class Item : ClientBase, IItem
    {
        private const string RESOURCE = "v3/items";

        public Item(Configuration configuration)
            : base(configuration)
        {
        }

        /// <summary>
        /// 获取订单
        /// </summary>
        /// <param name="orderArg"></param>
        /// <returns></returns>
        public async Task<WalmartItem> GetListAsync(ItemArg arg = null)
        {
            try
            {
               
                base.BaseResource = $"v3/items";
                return await GetDataAsync<ItemArg, WalmartItem>(arg);
            }
            catch (Exception)
            {
                throw;
            }
        }

    }
}

