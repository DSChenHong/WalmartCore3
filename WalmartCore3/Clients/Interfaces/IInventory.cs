using WalmartCore3.Domain.Args;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities.WFS;
using WalmartCore3.Domain.Entities;

namespace WalmartCore3.Clients.Interfaces
{
    /// <summary>
    /// 库存
    /// </summary>
    public  interface IInventory
    {
        /// <summary>
        /// 获取库存列表
        /// </summary>
        /// <returns></returns>
        public Task<InventoryEntity> GetAsync(InventoryArg inventoryArg);


        /// <summary>
        /// 获取WFS库存列表
        /// </summary>
        /// <returns></returns>
        public Task<WFSInventoryEntity> GetListAsync(InventoryArg inventoryArg);

        /// <summary>
        /// 获取WFS库存列表
        /// </summary>
        /// <returns></returns>
        public Task<WFSInventoryEntity> GetListAsync(string invQuery);
        

    }
}
