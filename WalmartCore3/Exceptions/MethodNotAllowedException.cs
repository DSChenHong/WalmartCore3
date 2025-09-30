using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Exceptions
{
    public class MethodNotAllowedException : WalmartException
    {
        public IRestResponse Response { get; set; }

        public MethodNotAllowedException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }

}
