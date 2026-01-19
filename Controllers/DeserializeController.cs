using System.Runtime.Serialization.Formatters.Binary;
using AcmeApi.Models;

namespace AcmeApi.Controllers;

public static class DeserializeController
{
    public static IResult Deserialize(DeserializeRequest body)
    {
        // INTENTIONAL: Insecure deserialization
        var bytes = Convert.FromBase64String(body.PayloadBase64 ?? "");
#pragma warning disable SYSLIB0011
        var bf = new BinaryFormatter();
        using var ms = new MemoryStream(bytes);
        var obj = bf.Deserialize(ms);
#pragma warning restore SYSLIB0011

        return Results.Ok(new { type = obj.GetType().FullName });
    }
}
