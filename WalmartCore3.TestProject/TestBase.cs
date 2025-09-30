using Newtonsoft.Json;
using System.IO;
using WalmartCore3;
using WalmartCore3.Clients;

namespace WalmartCore3.TestProject
{
    public class TestBase
    {
        protected readonly Configuration Configuration;
        protected AuthToken authToken;
        protected WalmartClient Client;
        public TestBase()
        {
            authToken = new AuthToken(GetConfigurationFromFile());
            Client = new WalmartClient(GetConfigurationFromFile());
        }

        protected Configuration GetConfigurationFromFile()
        {
            var rs= JsonConvert.DeserializeObject<Configuration>(File.ReadAllText("configuration.json"));
            return rs;
        }
    }

}
