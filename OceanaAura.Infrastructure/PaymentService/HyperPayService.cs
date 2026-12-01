using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OceanaAura.Application.Contracts.PaymentService;
using OceanaAura.Application.Features.Order.Commands.CreateOrder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace OceanaAura.Infrastructure.PaymentService
{
    public class HyperPayService : IHyperPayService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public HyperPayService(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClient = httpClientFactory.CreateClient();
        }

        public async Task<Dictionary<string, dynamic>> RequestCheckoutIdAsync(decimal amount, OrderDto order, int orderId)
        {
            var url = $"{_config["HyperPay:BaseUrl"]}/v1/checkouts";
            var entityId = _config["HyperPay:EntityId"];
            var accessToken = _config["HyperPay:AccessToken"];

            var data = new StringBuilder();
            data.Append($"entityId={WebUtility.UrlEncode(entityId)}");
            data.Append($"&amount={amount.ToString("F2", CultureInfo.InvariantCulture)}");
            data.Append("&currency=AED");
            data.Append("&paymentType=DB");
            data.Append($"&merchantTransactionId=ORDER{orderId}");
            data.Append($"&customer.email={WebUtility.UrlEncode(order.Email ?? "")}");
            data.Append($"&customer.givenName={WebUtility.UrlEncode(order.FirstName ?? "")}");
            data.Append($"&customer.phone={WebUtility.UrlEncode(order.PhoneNumber ?? "")}");
            data.Append($"&customer.surname={WebUtility.UrlEncode(order.LastName ?? "")}");
            data.Append($"&billing.street1={WebUtility.UrlEncode(order.Address ?? "")}");
            data.Append($"&billing.city={WebUtility.UrlEncode(order.City ?? "")}");
            var country = order.RegionId == 100 && order.Region == "Jordan" ? "JO" : "AE";
            data.Append($"&billing.country={country}");
            data.Append($"&billing.postcode={WebUtility.UrlEncode(order.PostalCode ?? "00000")}");
            data.Append($"&billing.state={WebUtility.UrlEncode(order.City ?? "")}");

            var request = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(data.ToString(), Encoding.UTF8, "application/x-www-form-urlencoded")
            };
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", ""));

            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);
        }

        public async Task<Dictionary<string, dynamic>> RequestPaymentResultAsync(string resourcePath)
        {
            var entityId = _config["HyperPay:EntityId"];
            var accessToken = _config["HyperPay:AccessToken"];
            var url = $"{_config["HyperPay:BaseUrl"]}{resourcePath}?entityId={WebUtility.UrlEncode(entityId)}";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken.Replace("Bearer ", ""));

            var response = await _httpClient.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(json);
        }
    }
}
