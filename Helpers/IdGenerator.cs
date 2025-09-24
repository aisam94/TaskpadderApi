namespace TaskpadderApi.Helpers;

public static class IdGenerator
{
    public static string GenerateRefId(string prefix = "ID")
    {
        string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        string randomPart = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
        return $"{prefix}-{timestamp}-{randomPart}";
    }
}