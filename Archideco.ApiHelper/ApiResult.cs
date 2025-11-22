using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.ApiHelper
{
    public class ApiResult
    {
        public int Code { get; set; }
        public bool Status { get; set; }
        public string? Message { get; set; }
        public string? Response { get; set; }

        public static ApiResult SendPostRequestFromBody(string _url, List<ServiceParameterObject> _params)
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(30);
                var content = new StringContent(JsonConvert.SerializeObject(_params), Encoding.UTF8, "application/json");
                var result = client.PostAsync(_url, content).Result;
                string resultContent = result.Content.ReadAsStringAsync().Result;

                return JsonConvert.DeserializeObject<ApiResult>(resultContent)!;
            }
        }

    }

}
