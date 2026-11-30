namespace Airen.Admin.Web.Services;

public interface IGeminiAPI
{
    Task<string> CorrigirOrtografiaAsync(string texto);
}
