using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities.WFS
{
    public class WFSInventoryEntity
    {
        public Headers headers { get; set; }
        public Payload payload { get; set; }
    }

    public class Headers
    {
        public int totalCount { get; set; }
        public int limit { get; set; }
        public int offset { get; set; }
    }

    public class Payload
    {
        public Inventory[] inventory { get; set; }
    }

    public class Inventory
    {
        public string sku { get; set; }
        public Shipnode[] shipNodes { get; set; }
    }

    public class Shipnode
    {
        public string modifiedDate { get; set; }
        public int availToSellQty { get; set; }
        public int onHandQty { get; set; }
        public string shipNodeType { get; set; }
    }

}
