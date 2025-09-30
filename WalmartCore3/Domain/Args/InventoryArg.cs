using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Args
{
    public class InventoryArg
    {
        /// <summary>
        /// 库存标志
        /// 由卖家指定的任意字母数字唯一 ID，用于标识每件商品。卖家将在 XSD 文件中使用它来引用每件商品。sku中需要编码的特殊字符有：':'、'/'、'?'、'#'、'['、']'、'@'、'!'、'$'、'&'、" '", '(', ')', '*', '+', ',', ';', '=', ' ', '{', '}' 以及 '%' 本身sku 的一部分。确保使用 %20 对空间进行编码。其他字符不需要编码。
        /// </summary>
        public string sku { get; set; }

        /// <summary>
        /// 请求库存的 shipNode
        /// </summary>
        public string shipNode { get; set; }

        public string limit { get; set; }

        public string offset { get; set; }
    }
}
