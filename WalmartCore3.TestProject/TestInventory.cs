using System;
using System.Collections.Generic;
using System.Text;
using WalmartCore3.Domain.Args;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestInventory : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            InventoryArg inventoryArg = new InventoryArg()
            {
                limit = "300",
                offset = "300"
            };
            var rs = await Client.Inventory.GetListAsync(inventoryArg);
            Assert.NotNull(rs);
        }
    }
}
