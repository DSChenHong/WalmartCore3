using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace WalmartCore3.Exceptions
{

    public class InternalServerErrorException : WalmartException
    {
        public IRestResponse Response { get; set; }

        public InternalServerErrorException(string message, IRestResponse response) : base(message)
        {
            Response = response;
        }
    }
}
