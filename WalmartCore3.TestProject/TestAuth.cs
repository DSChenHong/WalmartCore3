using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace WalmartCore3.TestProject
{
    public class TestAuth : TestBase
    {
        [Fact]
        public async void TestToken()
        {
            var rs = await authToken.GetToken();
            Assert.NotNull(rs);
        }


    }
}
