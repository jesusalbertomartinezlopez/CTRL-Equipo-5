using Frutas.Application.Interfaces;
using Frutas.Application.Models.Requests;
using Frutas.Application.Models.Responses;
using Frutas.Domain.Interfaces;
using Frutas.Domain.Services; 
using Frutas.Domain.Errors;

namespace Frutas.Application.UseCases
{
    using FluentValidation;

    public class LoginUseCase : ILoginUseCase
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IValidator<LoginRequest> _validator;

        public LoginUseCase(IUserRepository userRepository, IJwtTokenService jwtTokenService, IValidator<LoginRequest> validator)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
            _validator = validator;
        }

        public async Task<Result<AuthResponse>> ExecuteAsync(LoginRequest request)
        {
            // Validación de request usando FluentValidation
            var validationResult = await _validator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<AuthResponse>.Failure(errors);
            }

            // 1. Obtener usuario
            var user = await _userRepository.GetByUsernameAsync(request.Username);

            if (user == null)
            {
                var errors = ErrorList.NotFound("Usuario no encontrado.");
                return Result<AuthResponse>.Failure(errors);
            }

            // 2. Verificar Hash de Contraseña
            var passwordMatch = PasswordHasher.VerifyPassword(request.Password, user.PasswordHash);

            if (!passwordMatch)
            {
                var errors = ErrorList.Unauthorized("Credenciales inválidas.");
                return Result<AuthResponse>.Failure(errors);
            }

            // 3. Generar JWT
            var token = _jwtTokenService.GenerateToken(user);

            var response = new AuthResponse(token, user.Username, user.Role);
            return Result<AuthResponse>.Success(response);
        }
    }
}