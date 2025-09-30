using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities;
using WalmartCore3.Common;

namespace WalmartCore3
{
    public class AuthToken : ClientBase
    {

        public AuthToken(Configuration configuration) : base(configuration)
        {
        }


        /// <summary>
        /// 获取token主方法
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetToken()
        {

            try
            {
                TokenEntity token = null;
                if (Configuration.FromCache == false)
                {
                    ClearTokenCache();
                    token = await GetTokenAsync();
                    SetTokenCache(token);
                }
                else
                {
                    token = GetTokenCache();
                    if (token == null || isTokenExpired(token))
                    {
                        token = await GetTokenAsync();
                        SetTokenCache(token);
                    }
                }

                return token.access_token;
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 从redis缓存获取clientId的对应token
        /// </summary>
        /// <returns></returns>
        private TokenEntity GetTokenCache()
        {
            try
            {
                var _redis = CSredisClient.CreateInstance();
                string redisKey = Configuration.Cache_Key_Walmart_Token;
                string redisValue = _redis.Get(redisKey);
                if (string.IsNullOrWhiteSpace(redisValue))
                {
                    return null;
                }
                Console.WriteLine("WalmartCore3 token字符串:" + redisValue);
                TokenEntity token = JsonConvert.DeserializeObject<TokenEntity>(redisValue);
                return token;
            }
            catch (Exception)
            {
                throw;
            }
        }


        /// <summary>
        /// 判断token是否过期
        /// </summary>
        /// <returns></returns>
        private bool isTokenExpired(TokenEntity token)
        {
            try
            {
                DateTime now = DateTime.UtcNow;
                return now >= token.expiresTime ? true : false;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 将clientId的对应token保存到存储redis
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private void SetTokenCache(TokenEntity token)
        {
            try
            {
                var _redis = CSredisClient.CreateInstance();
                token.expiresTime = DateTime.UtcNow.AddSeconds(token.expires_in - 600);
                string redisKey = Configuration.Cache_Key_Walmart_Token;
                _redis.Set(redisKey, token, token.expires_in);
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// 将Redis中clientId的对应token清空
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private void ClearTokenCache()
        {
            try
            {
                var _redis = CSredisClient.CreateInstance();
                string redisKey = Configuration.Cache_Key_Walmart_Token;
                bool rs = _redis.Exists(redisKey);
                if (rs == true)
                {
                    _redis.Del(redisKey);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }

}
