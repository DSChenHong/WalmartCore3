using CSRedis;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Common
{
    public class CSredisClient
    {
        private static CSRedisClient _redisClient = null;
        private static object Singleton_Lock = new object();
        private readonly IConfiguration _configuration;

        public CSredisClient(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public static CSRedisClient CreateInstance()
        {
            if (_redisClient == null)
            {
                lock (Singleton_Lock)
                {
                    if (_redisClient == null)
                    {
                        _redisClient = new CSRedisClient(ConfigHelper.GetSectionValue("Redis"));
                    }
                }
            }
            return _redisClient;
        }
    }

}
