using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Args
{
    public class RefundArg
    {
        /// <summary>
        /// Return order identifier of the return order object as part of array. This is the same as RMA number.
        /// </summary>
        public string returnOrderId { get; set; }
        /// <summary>
        /// 客户订单编号
        /// </summary>
        public string customerOrderId { get; set; }
        /// <summary>
        /// Status may be specified to query the returns with specific status.Valid statuses are: INITIATED, DELIVERED, COMPLETED
        /// </summary>
        public string status { get; set; }
        /// <summary>
        /// Provides additional attributes - replacementCustomerOrderID, returnType, rechargeReason, returnCancellationReason - related to Replacement return order, in response, if available. Allowed values are true or false.
        /// </summary>
        public string replacementInfo { get; set; }
        /// <summary>
        /// Specifies if the return order is a replacement return or a regular (refund) return. Possible values are REPLACEMENT or REFUND.
        /// </summary>
        public string returnType { get; set; }
        /// <summary>
        /// Start Date for querying all return orders that were created after that date. Use one of the following formats, based on UTC, ISO 8601. Date example: '2013-08-16' Timestamp example: '2013-08-16T10:30:15Z'
        /// </summary>
        public string returnCreationStartDate { get; set; }
        /// <summary>
        /// Limits the query to the return orders that were created before this returnCreationEndDate. Use one of the following formats, based on ISO 8601, are allowed: UTC date or timestamp. Examples: '2016-08-16T10:30:30.155Z' or '2016-08-16'
        /// </summary>
        public string returnCreationEndDate { get; set; }
        /// <summary>
        /// Start Date for querying all return orders that were modified after that date. Use one of the following formats, based on UTC, ISO 8601. Date example: '2013-08-16' Timestamp example: '2013-08-16T10:30:15Z'.In case of dates with timezone, use format '2020-04-17T10:42:41.000+0000' and follow encode '+' with %20
        /// </summary>
        public string returnLastModifiedStartDate { get; set; }
        /// <summary>
        /// Limits the query to the return orders that were modified before this date. Use one of the following formats, based on UTC, ISO 8601. Date example: '2013-08-16' Timestamp example: '2013-08-18T10:30:15Z'.In case of dates with timezone, use format '2020-04-18T10:42:41.000+0000' and follow encode '+' with %20
        /// </summary>
        public string returnLastModifiedEndDate { get; set; }
        /// <summary>
        /// 默认值： “100”,返回的订单数量不能大于 200。
        /// </summary>
        public string limit { get; set; }
    }

}
