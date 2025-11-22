using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.CommonObject
{
    public class ApiOperation
    {

        public static ApiResult SendPostRequestFromBody(string _url, List<ServiceParameterObject> _parameters)
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromMinutes(30);
                var content = new StringContent(JsonConvert.SerializeObject(_parameters), Encoding.UTF8, "application/json");
                var result = client.PostAsync(_url, content).Result;
                var resultContent = result.Content.ReadAsStringAsync().Result;

                var apiResult = JsonConvert.DeserializeObject<ApiResult>(resultContent);
                return apiResult;

            }
        }

    }
}
