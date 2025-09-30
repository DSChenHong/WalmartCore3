using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Net;
using System.Threading.Tasks;
using WalmartCore3.Domain.Entities;
using WalmartCore3.Exceptions;
using WalmartCore3.FaultHanding;
using WalmartCore3.Common;
using System.Text;

namespace WalmartCore3
{
    public abstract class ClientBase
    {
        //配置
        public readonly Configuration Configuration;

        public static readonly JsonSerializerSettings SerializerSettings;


        public ILogger ApiStateLogger = new LoggerFactory().CreateLogger("WalmartCore3 Api State");

        public RetryPolicy RetryPolicy = RetryPolicy.RetryOnApiLimit;

        public int ApiLimitRemaining { get; set; }

        public int LimitResetSeconds { get; set; }

        public int ApiLimit
        {
            get
            {
                return Configuration.ApiLimit;
            }
            set
            {
                Configuration.ApiLimit = value;
            }
        }

        protected string BaseResource { get; set; } = "";

        //注入配置
        public ClientBase(Configuration configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentNullException("configuration");
            }

            configuration.AreConfigurationSet();
            Configuration = configuration;
            LimitResetSeconds = 60;
            ApiLimitRemaining = Configuration.ApiLimit;
        }

        //Get
        protected async Task<T> GetDataAsync<T>()
        {
            return (await RetryPolicy.ExecuteAction(delegate
            {
                RestRequest request = new RestRequest(Method.GET);
                return ExecuteRequest<T>(request, false);
            }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        }

        //Get
        protected async Task<TResponse> GetDataAsync<TRequest, TResponse>(TRequest data)
        {
            return (await RetryPolicy.ExecuteAction(delegate
            {
                RestRequest restRequest = new RestRequest(Method.GET);
                string text = JsonConvert.SerializeObject(data, SerializerSettings);
                if (data != null)
                {
                    restRequest.AddObject(data);
                }

                return ExecuteRequest<TResponse>(restRequest, false);
            }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        }


        //Post
        protected async Task<TResponse> PostDataAsync<TRequest, TResponse>(TRequest data)
        {
            return (await RetryPolicy.ExecuteAction(delegate
            {
                RestRequest restRequest = new RestRequest(Method.POST);
                string text = JsonConvert.SerializeObject(data, SerializerSettings);
                if (data != null)
                {
                    restRequest.AddJsonBody(data);
                }

                return ExecuteRequest<TResponse>(restRequest, false);
            }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        }



        /// <summary>
        /// 发送请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="isGetToken"></param>
        /// <returns></returns>
        private async Task<IRestResponse<T>> ExecuteRequest<T>(RestRequest request, bool? isGetToken = false)
        {
            try
            {
                _ = DateTime.UtcNow;
                RestClient client = new RestClient((isGetToken == false) ? (Configuration.BaseUri + BaseResource) : (Configuration.AuthUri ?? ""));
                if (isGetToken == false)
                {
                    //授权head头部分
                    string AuthorizationCode = Configuration.GetAuthorizationCode();
                    request.AddHeader("content-type", "application/json");
                    request.AddHeader("Authorization", "Basic " + AuthorizationCode);
                    //获取token
                    request.AddHeader("WM_SEC.ACCESS_TOKEN", (await new AuthToken(Configuration).GetToken()) ?? "");
                    request.AddHeader("WM_QOS.CORRELATION_ID", Guid.NewGuid().ToString());
                    request.AddHeader("WM_SVC.NAME", "XDRL");
                }

                IRestResponse httpResponse = client.Execute(request);
                NLogHelper.Debug(string.Concat(str3: ((request.Body == null) ? "" : request.Body!.Value)?.ToString(), str0: "Request Url:", str1: client.BaseUrl?.ToString(), str2: "\nRequest Body:"));
                string headerString = "";
                foreach (Parameter header in httpResponse.Headers)
                {
                    headerString += $"{header.Name}: {header.Value}\n";
                }

                string json = httpResponse.Content;
                ApiStateLogger.LogDebug(headerString + json);
                Console.WriteLine(headerString);
                Console.WriteLine(json);
                NLogHelper.Debug("Response Result:" + headerString + json);
                if (!httpResponse.IsSuccessful)
                {
                    object body = ((request.Body == null) ? "" : request.Body!.Value);
                    Console.WriteLine($"Body:{body}");
                    Console.WriteLine("Method:Method");
                    Console.WriteLine($"Url:{client.BaseUrl}");
                }

                T responseData = JsonConvert.DeserializeObject<T>(json, SerializerSettings);
                return new RestResponse<T>
                {
                    Data = responseData
                };
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// 获取token
        /// </summary>
        /// <returns></returns>
        protected async Task<TokenEntity> GetTokenAsync()
        {
            return (await RetryPolicy.ExecuteAction(delegate
            {
                RestRequest restRequest = new RestRequest(Method.POST);
                string AuthorizationCode = Configuration.GetAuthorizationCode();
                restRequest.AddHeader("WM_QOS.CORRELATION_ID", Guid.NewGuid().ToString());
                restRequest.AddHeader("Accept", "application/json");
                restRequest.AddHeader("WM_SVC.NAME", "XDRL");
                restRequest.AddHeader("WM_SVC.VERSION", "1.0.1");
                restRequest.AddHeader("Authorization", "Basic " + AuthorizationCode);
                restRequest.AddHeader("content-type", "application/x-www-form-urlencoded");
                Parameter p = new Parameter("grant_type", "client_credentials", "application/x-www-form-urlencoded", ParameterType.QueryString);
                restRequest.AddParameter(p);
                return ExecuteRequest<TokenEntity>(restRequest, true);
            }).ConfigureAwait(continueOnCapturedContext: false)).Data;
        }

        private void handleFailedResponse(IRestResponse response)
        {
            switch (response.StatusCode)
            {
                case HttpStatusCode.BadRequest:
                    throw new BadRequestException(response.ErrorMessage, response);
                case HttpStatusCode.Unauthorized:
                    throw new NotAuthorizedException(response.ErrorMessage, response);
                case HttpStatusCode.NotFound:
                    throw new NotFoundException(response.ErrorMessage, response);
                case HttpStatusCode.MethodNotAllowed:
                    throw new MethodNotAllowedException(response.ErrorMessage, response);
                case HttpStatusCode.TooManyRequests:
                    throw new ApiLimitReachedException($"{response.ErrorMessage}\nThere are {LimitResetSeconds} seconds remaning until a request reset.", response, ApiLimitRemaining, LimitResetSeconds);
                case HttpStatusCode.InternalServerError:
                    {
                        string content = response.Content;
                        throw new InternalServerErrorException("WalmartCore3 Error " + content, response);
                    }
                default:
                    throw new InternalServerErrorException($"WalmartCore3 Error {response.StatusCode}", response);
            }
        }
    }

}
