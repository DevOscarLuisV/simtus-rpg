using System.Threading.Tasks;
using JuegoApi.DTOs.Response;

namespace JuegoApi.Servicios.Interfaces
{
    public interface IBotinSevices
    {
        Task<BotinResponse> GenerarBotinAsync(string clase);
    }
}
