using WalmartCore3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3
{
    public class Configuration
    {
        public string BaseUri = "https://marketplace.walmartapis.com/";
        public string AuthUri = "https://marketplace.walmartapis.com/v3/token";

        public bool FromCache { get; set; } = true;

        public string ClientId { get; set; }
        public string SecretKey { get; set; }

        /// <summary>
        ///  token 缓存键
        /// </summary>
        public string Cache_Key_Walmart_Token { get; set; }


        public int ApiLimit { get; set; }
        public int RecordsPerPage { get; set; }

        //public string RedisConn { get; set; }

        public Configuration()
        {
            ApiLimit = 10;
            RecordsPerPage = 20;
        }

        internal void AreConfigurationSet()
        {
            if (string.IsNullOrWhiteSpace(ClientId))
            {
                throw new ArgumentNullException("ClientId", "ClientId cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(SecretKey))
            {
                throw new ArgumentNullException("SecretKey", "SecretKey cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(Cache_Key_Walmart_Token))
            {
                throw new ArgumentNullException("Cache_Key_Walmart_Token", "Cache_Key_Walmart_Token cannot be null.");
            }

            //GetAuthorizationCode();
        }

        //获取base64加密后的账号密码
        /// <summary>
        /// 获取base64加密后的账号密码（仅限US使用）
        /// </summary>
        /// <returns></returns>
        public string GetAuthorizationCode()
        {
            var base64code = Encoding.UTF8.GetBytes(ClientId + ":" + SecretKey);
            return Convert.ToBase64String(base64code);
        }
    }

}
