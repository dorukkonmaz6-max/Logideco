using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.ApiHelper
{
    public class ServiceParameterObject
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public ServiceParameterObject(string key, string value)
        {
            this.Key = key;
            this.Value = value;
        }
    }
}
