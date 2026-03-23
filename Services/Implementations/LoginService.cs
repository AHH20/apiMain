using AbarrotesRS.DTO;
using AbarrotesRS.Models;
using AbarrotesRS.Repositories.Interface;
using AbarrotesRS.Services.Interface;

namespace AbarrotesRS.Services.Implementations
{
    public class LoginService : ILoginService
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public LoginService(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        public async Task<UsuarioEntity> LoginAsync(LoginDTO dto)
        {
            // Buscar usuario por correo
            var usuario = await _usuarioRepo.GetByCorreoAsync(dto.CorreoElectronico.Trim().ToLowerInvariant());

            // Validaciones claras y directas
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Contrasena, usuario.Contrasena))
            {
                throw new UnauthorizedAccessException("El correo no existe o las credenciales son incorrectas");
            }

            return usuario;
        }
    }
}
