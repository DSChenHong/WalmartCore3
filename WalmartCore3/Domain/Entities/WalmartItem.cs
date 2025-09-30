using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Domain.Entities
{
    public class WalmartItem
    {
        public Itemresponse[] ItemResponse { get; set; }
        public int totalItems { get; set; }
        public string nextCursor { get; set; }
    }

    public class Itemresponse
    {
        public string mart { get; set; }
        public string sku { get; set; }
        public string wpid { get; set; }
        public string upc { get; set; }
        public string gtin { get; set; }
        public string productName { get; set; }
        public string shelf { get; set; }
        public string productType { get; set; }
        public Price price { get; set; }
        public string publishedStatus { get; set; }
        public Unpublishedreasons unpublishedReasons { get; set; }
        public string lifecycleStatus { get; set; }
    }

    public class Price
    {
        public string currency { get; set; }
        public float amount { get; set; }
    }

    public class Unpublishedreasons
    {
        public string[] reason { get; set; }
    }

}
