using System.Text.Json;

namespace TechStore.Web.Services;

public class CartService(IHttpContextAccessor accessor)
{
    private const string SessionKey = "TechStore.Cart.v1";

    public Dictionary<int, int> GetItems()
    {
        var json = accessor.HttpContext?.Session.GetString(SessionKey);
        if (string.IsNullOrWhiteSpace(json)) return new Dictionary<int, int>();

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }
        catch (JsonException)
        {
            return new Dictionary<int, int>();
        }
    }

    public void Save(Dictionary<int, int> items)
    {
        accessor.HttpContext?.Session.SetString(SessionKey, JsonSerializer.Serialize(items));
    }

    public void Clear() => accessor.HttpContext?.Session.Remove(SessionKey);
}
