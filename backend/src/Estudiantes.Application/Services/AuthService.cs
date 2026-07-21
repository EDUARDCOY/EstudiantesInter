using Estudiantes.Application.Common.Exceptions;
using Estudiantes.Application.DTOs.Auth;
using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Application.Interfaces.Security;
using Estudiantes.Application.Interfaces.Services;

namespace Estudiantes.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioSistemaRepository _usuarioSistemaRepository;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly ITokenService _tokenService;

    public AuthService(
        IUsuarioSistemaRepository usuarioSistemaRepository,
        IPasswordHasherService passwordHasherService,
        ITokenService tokenService)
    {
        _usuarioSistemaRepository = usuarioSistemaRepository;
        _passwordHasherService = passwordHasherService;
        _tokenService = tokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var userNameOrEmail = request.UserName?.Trim() ?? string.Empty;
        var password = request.Password ?? string.Empty;

        if (string.IsNullOrWhiteSpace(userNameOrEmail) || string.IsNullOrWhiteSpace(password))
        {
            throw new AppException("Usuario y contraseña son obligatorios.", 400);
        }

        var usuario = await _usuarioSistemaRepository.GetByUserNameOrEmailAsync(userNameOrEmail, cancellationToken);
        if (usuario is null || !usuario.Activo)
        {
            throw new AppException("Credenciales inválidas.", 401);
        }

        if (!_passwordHasherService.VerifyPassword(usuario, password))
        {
            throw new AppException("Credenciales inválidas.", 401);
        }

        var tokenInfo = _tokenService.GenerateToken(usuario);

        return new LoginResponseDto
        {
            AccessToken = tokenInfo.Token,
            ExpiresAtUtc = tokenInfo.ExpiresAtUtc,
            UserName = usuario.UserName,
            NombreCompleto = usuario.NombreCompleto,
            Rol = usuario.Rol,
            EstudianteId = usuario.EstudianteId
        };
    }
}
