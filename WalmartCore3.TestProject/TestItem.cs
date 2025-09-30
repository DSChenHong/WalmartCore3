using System;
using System.Collections.Generic;
using System.Text;
using WalmartCore3.Domain.Args;
using WalmartCore3.Domain.Entities;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestItem : TestBase
    {
        [Fact]
        public async void TestGetList()
        {
            ItemArg orderArg = new ItemArg()
            {
                sku = "HG61T0648"
            };

            var rs = await Client.Item.GetListAsync(orderArg);
            Assert.NotNull(rs);
        }



        

    }
}
