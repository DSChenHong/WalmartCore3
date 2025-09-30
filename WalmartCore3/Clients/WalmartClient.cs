using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Clients
{
    public class WalmartClient
    {
        protected readonly Configuration Configuration;

        public WalmartClient(Configuration configuration) { 
            Configuration = configuration;
        }

       

        private Order _Order;

        public Order Order
        {
            get
            {
                if (_Order == null)
                {
                    _Order = new Order(Configuration);
                }

                return _Order;
            }
        }



        private Item _Item;

        public Item Item
        {
            get
            {
                if (_Item == null)
                {
                    _Item = new Item(Configuration);
                }

                return _Item;
            }
        }


        private Refund _Refund;

        public Refund Refund
        {
            get
            {
                if (_Refund == null)
                {
                    _Refund = new Refund(Configuration);
                }

                return _Refund;
            }
        }

        private Ship _Ship;

        public Ship Ship
        {
            get
            {
                if (_Ship == null)
                {
                    _Ship = new Ship(Configuration);
                }

                return _Ship;
            }
        }

        private Fulfillment _Fulfillment;

        public Fulfillment Fulfillment
        {
            get
            {
                if (_Fulfillment == null)
                {
                    _Fulfillment = new Fulfillment(Configuration);
                }

                return _Fulfillment;
            }
        }
        private Inventory _Inventory;
        public Inventory Inventory
        {
            get
            {
                if (_Inventory == null)
                {
                    _Inventory = new Inventory(Configuration);
                }

                return _Inventory;
            }
        }


    }
}
