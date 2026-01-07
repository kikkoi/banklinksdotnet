using System.Text.Json;

namespace BanklinksDotNet
{
    public static class Serializer
    {
        public static string ObjectToJson(object obj)
        {
            return JsonSerializer.Serialize(obj);
        }
    }
}
