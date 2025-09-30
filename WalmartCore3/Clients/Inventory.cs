using System;
using System.Data;
using System.Threading.Tasks;
using WalmartCore3.Clients.Interfaces;
using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using WalmartCore3.Domain.Entities.WFS;

namespace WalmartCore3.Clients
{
    public class Inventory : ClientBase, IInventory
    {
        private const string RESOURCE = "v3/inventory";

        private const string WFSRESOURCE = "v3/fulfillment/inventory";

        public Inventory(Configuration configuration)
            : base(configuration)
        {
        }

        public async Task<InventoryEntity> GetAsync(InventoryArg inventoryArg)
        {
            try
            {
                if (string.IsNullOrEmpty(inventoryArg?.sku))
                {
                    throw new DataException("sku必填，请填写项目的标识字段！");
                }

                base.BaseResource = "v3/inventory";
                return await GetDataAsync<InventoryArg, InventoryEntity>(inventoryArg);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取库存
        /// </summary>
        /// <param name="inventoryArg"></param>
        /// <returns></returns>
        public async Task<WFSInventoryEntity> GetListAsync(InventoryArg inventoryArg)
        {
            try
            {
                if (!string.IsNullOrEmpty(inventoryArg?.limit) && Convert.ToInt64(inventoryArg?.limit) > 300)
                {
                    throw new DataException("Walmart OpenAPI最多允许一次性拉取300条数据");
                }

                base.BaseResource = "v3/fulfillment/inventory";
                return await GetDataAsync<InventoryArg, WFSInventoryEntity>(inventoryArg);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<WFSInventoryEntity> GetListAsync(string invQuery)
        {
            try
            {
                base.BaseResource = "v3/fulfillment/inventory" + invQuery;
                return await GetDataAsync<InventoryArg, WFSInventoryEntity>(null);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}