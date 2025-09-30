using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Args
{
    public class OrderArg
    {
        /// <summary>
        /// 标识号
        /// 卖家提供的产品 ID
        /// </summary>
        public string sku { get; set; }
        /// <summary>
        /// 客户订单编号
        /// </summary>
        public string customerOrderId { get; set; }
        /// <summary>
        /// 采购订单 ID。一位客户可能有多个采购订单
        /// </summary>
        public string purchaseOrderId { get; set; }
        /// <summary>
        /// 采购订单行的状态。有效状态为：已创建、已确认、已发货、已交付和已取消。
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// 获取在此日期之后创建的所有采购订单。默认为当前日期 - 7 天。使用 UTC 或 ISO 8601 格式。日期示例：'2020-03-16'(yyyy-MM-dd)。带有时间戳的日期示例：'2020-03-16T10:30:15Z'(yyyy-MM-dd'T'HH:mm:ssZ)。
        /// </summary>
        public string createdStartDate { get; set; }
        /// <summary>
        /// 获取在此日期之前创建的所有采购订单。默认为当前日期。使用 UTC 或 ISO 8601 格式。日期示例
        /// </summary>
        public string createdEndDate { get; set; }
        /// <summary>
        /// 获取具有在此日期之后的预期发货日期的订单行的所有采购订单。使用 UTC 或 ISO 8601 格式。日期示例：'2020-03-16'(yyyy-MM-dd)。带有时间戳的日期示例：'2020-03-16T10:30:15Z'(yyyy-MM-dd'T'HH:mm:ssZ)
        /// </summary>
        public string fromExpectedShipDate { get; set; }
        /// <summary>
        /// 获取具有在此日期之前的预期发货日期的订单行的所有采购订单。使用 UTC 或 ISO 8601 格式。日期示例：'2020-03-16'(yyyy-MM-dd)。带有时间戳的日期示例：'2020-03-16T10:30:15Z'(yyyy-MM-dd'T'HH:mm:ssZ)
        /// </summary>
        public string toExpectedShipDate { get; set; }
        /// <summary>
        /// 获取在此日期之后修改的所有采购订单。使用 UTC 或 ISO 8601 格式。日期示例：'2020-03-16'(yyyy-MM-dd)。带有时间戳的日期示例：'2020-03-16T10:30:15Z'(yyyy-MM-dd'T'HH:mm:ssZ)。
        /// </summary>
        public string lastModifiedStartDate { get; set; }
        /// <summary>
        /// 获取在此日期之前修改的所有采购订单。使用 UTC 或 ISO 8601 格式。日期示例：'2020-03-16'(yyyy-MM-dd)。带有时间戳的日期示例：'2020-03-16T10:30:15Z'(yyyy-MM-dd'T'HH:mm:ssZ)。
        /// </summary>
        public string lastModifiedEndDate { get; set; }
        /// <summary>
        /// 默认值： “100”,返回的订单数量不能大于 200。
        /// </summary>
        public string limit { get; set; }
        /// <summary>
        /// 默认值： false,提供图像 URL 和产品重量作为响应（如果有）。允许的值为ture或者false。
        /// </summary>
        public string productInfo { get; set; }
        /// <summary>
        /// 指定shipNode 的类型。允许的值为 SellerFulfilled、WFSFulfilled（程序中指定无法更改，已经出库） 和 3PLFulfilled
        /// </summary>
        public string shipNodeType { get; set; }

        public string shippingProgramType { get; set; }
        public string replacementInfo { get; set; }
        public string orderType { get; set; }

        public string storeId { get; set; }

    }

}
