using AbarrotesRS.DTO;
using AbarrotesRS.Models;

namespace AbarrotesRS.Services.Interface
{
    public interface ILoginService
    {
        Task<UsuarioEntity> LoginAsync(LoginDTO dto);
    }
}
