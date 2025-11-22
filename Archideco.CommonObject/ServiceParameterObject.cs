namespace Archideco.CommonObject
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
