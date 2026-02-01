using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementProject.API.ApiServices {
    public class ApiServiceBase {
        public static string BaseURL { get; set; } = "https://localhost:7138";
        public static string AcceptContentType { get; set; } = "application/json";
        public static string ContentType { get; set; } = "application/json";


        public T Post<T>(string endpoint, object value) {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage();
            request.Method = HttpMethod.Post;
            request.RequestUri = new Uri(endpoint);
            // OR
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,endpoint);
            request.Headers.Add("Accept", AcceptContentType);
            // To use JsonConvert class you have to download Newtonsoft.Json package
            request.Content = new StringContent(
                JsonConvert.SerializeObject(value),
                Encoding.UTF8,
                ContentType
            );

            HttpResponseMessage response = client.Send(request);
            string jsonResponseContent = response.Content.ReadAsStringAsync().Result;

            int statusCode = (int)response.StatusCode;
            if (statusCode < 200 || statusCode > 299) {
                throw new Exception(jsonResponseContent);
            }

            return JsonConvert.DeserializeObject<T>(jsonResponseContent);
        }

        public T Put<T>(string endpoint, object value) {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage();
            request.Method = HttpMethod.Put;
            request.RequestUri = new Uri(endpoint);
            // OR
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,endpoint);
            request.Headers.Add("Accept", AcceptContentType);
            // To use JsonConvert class you have to download Newtonsoft.Json package
            request.Content = new StringContent(
                JsonConvert.SerializeObject(value),
                Encoding.UTF8,
                ContentType
            );

            HttpResponseMessage response = client.Send(request);
            string jsonResponseContent = response.Content.ReadAsStringAsync().Result;

            int statusCode = (int)response.StatusCode;
            if (statusCode < 200 || statusCode > 299) {
                throw new Exception(jsonResponseContent);
            }

            return JsonConvert.DeserializeObject<T>(jsonResponseContent);
        }

        public T Delete<T>(string endpoint) {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage();
            request.Method = HttpMethod.Delete;
            request.RequestUri = new Uri(endpoint);
            // OR
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,endpoint);
            request.Headers.Add("Accept", AcceptContentType);


            HttpResponseMessage response = client.Send(request);
            string jsonResponseContent = response.Content.ReadAsStringAsync().Result;

            int statusCode = (int)response.StatusCode;
            if (statusCode < 200 || statusCode > 299) {
                throw new Exception(jsonResponseContent);
            }

            return JsonConvert.DeserializeObject<T>(jsonResponseContent);
        }

        public T Get<T>(string endpoint) {
            HttpClient client = new HttpClient();

            HttpRequestMessage request = new HttpRequestMessage();
            request.Method = HttpMethod.Get;
            request.RequestUri = new Uri(endpoint);
            // OR
            //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post,endpoint);
            request.Headers.Add("Accept", AcceptContentType);


            HttpResponseMessage response = client.Send(request);
            string jsonResponseContent = response.Content.ReadAsStringAsync().Result;

            int statusCode = (int)response.StatusCode;
            if (statusCode < 200 || statusCode > 299) {
                throw new Exception(jsonResponseContent);
            }

            return JsonConvert.DeserializeObject<T>(jsonResponseContent);
        }
    }
}
