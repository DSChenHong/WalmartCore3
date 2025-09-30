using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities
{
    public class InventoryEntity
    {
        public string sku { get; set; }
        public Quantity quantity { get; set; }
    }

    public class Quantity
    {
        public string unit { get; set; }
        public int amount { get; set; }
    }

}
