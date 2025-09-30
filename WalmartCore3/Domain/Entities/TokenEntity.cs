using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities
{
    public class TokenEntity
    {
        /// <summary>
        /// 访问令牌
        /// </summary>
        public string access_token { get; set; }
        /// <summary>
        /// 以秒为单位的到期时间
        /// </summary>
        public int expires_in { get; set; }
        /// <summary>
        /// 令牌类型
        /// </summary>
        public string token_type { get; set; }
        /// <summary>
        /// 最终到期时间 UTC时间
        /// </summary>
        public DateTime expiresTime { get; set; }
    }
}
