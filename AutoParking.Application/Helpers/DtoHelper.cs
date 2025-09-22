using System.Reflection;

namespace AutoParking.Application.Helpers
{
    public static class DtoHelper
    {
        public static Dictionary<string, object> ToDictionary<T>(T obj)
        {
            var dict = new Dictionary<string, object>();

            foreach (var prop in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var value = prop.GetValue(obj);

                // Eğer değer null veya default ise atla
                if (value == null) continue;

                if (value is string str && string.IsNullOrWhiteSpace(str))
                    continue;

                dict[prop.Name] = value;
            }

            return dict;
        }
    }
    
}
