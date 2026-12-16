using System.Text.Json;
using System.Text.Json.Serialization;

namespace WelcomeMat.IntegrationTests.TestSupport;

public static class TestJson
{
    public static readonly JsonSerializerOptions DefaultOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) }
    };
}
