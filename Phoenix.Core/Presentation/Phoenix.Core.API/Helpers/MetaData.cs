using Grpc.Core;

namespace Phoenix.Core.API.Helpers;

public static class MetaData
{
    public static Guid GetIdFromContext(ServerCallContext context)
    {
        var entry = context.RequestHeaders.Get("phoenix-user-id");
        return Guid.TryParse(entry?.Value, out  var result) ? result : Guid.Empty;
    }
}