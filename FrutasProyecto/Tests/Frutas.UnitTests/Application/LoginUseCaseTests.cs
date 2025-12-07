using Xunit;
using Moq;
using Frutas.Application.Interfaces;
using Frutas.Application.UseCases;
using Frutas.Application.Models.Requests;
using Frutas.Domain.Interfaces;
using Frutas.Domain.Entities;
using Frutas.Domain.Services; // Para usar PasswordHasher
using System.Threading.Tasks;

namespace Frutas.UnitTests.Application
{
    public class LoginUseCaseTests
    {
        // Campos para las dependencias simuladas (Mocks)
        private readonly Mock<IUserRepository> _mockUserRepository;
        private readonly Mock<IJwtTokenService> _mockJwtTokenService;
        
        // La instancia real de la clase que vamos a probar
        private readonly ILoginUseCase _loginUseCase;

        // Constructor que se ejecuta antes de cada prueba (Setup)
        public LoginUseCaseTests()
        {
            _mockUserRepository = new Mock<IUserRepository>();
            _mockJwtTokenService = new Mock<IJwtTokenService>();
            
            // Creamos la instancia real, inyectando los mocks
            _loginUseCase = new LoginUseCase(_mockUserRepository.Object, _mockJwtTokenService.Object);
        }

        // --------------------------------------------------------------------
        // PRUEBA 1: Login Exitoso
        // --------------------------------------------------------------------
        [Fact]
        public async Task ExecuteAsync_ShouldReturnToken_WhenCredentialsAreValid()
        {
            // Arrange (Preparación)
            var testUsername = "test_user";
            var testPassword = "Password123";
            var testToken = "fake.jwt.token";
            
            // 1. Simular un usuario válido (el hash DEBE coincidir con el hash de 'Password123')
            var testUser = new User 
            { 
                Id = 1, 
                Username = testUsername, 
                PasswordHash = PasswordHasher.HashPassword(testPassword), 
                Role = "User" 
            };
            
            var request = new LoginRequest(testUsername, testPassword);

            // 2. Configurar el mock del Repositorio: simular que encuentra al usuario
            _mockUserRepository.Setup(r => r.GetByUsernameAsync(testUsername))
                .ReturnsAsync(testUser);

            // 3. Configurar el mock del Servicio JWT: simular que genera el token
            _mockJwtTokenService.Setup(s => s.GenerateToken(It.IsAny<User>()))
                .Returns(testToken);

            // Act (Ejecución)
            var result = await _loginUseCase.ExecuteAsync(request);

            // Assert (Verificación)
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(testToken, result.Value.Token);
            
            // Verificar que el repositorio fue llamado exactamente una vez
            _mockUserRepository.Verify(r => r.GetByUsernameAsync(testUsername), Times.Once);
        }
        
        // --------------------------------------------------------------------
        // PRUEBA 2: Login Fallido (Contraseña Incorrecta)
        // --------------------------------------------------------------------
        [Fact]
        public async Task ExecuteAsync_ShouldReturnFailure_WhenPasswordIsInvalid()
        {
            // Arrange (Preparación)
            var testUsername = "test_user";
            var request = new LoginRequest(testUsername, "WrongPassword");
            
            // Simular un usuario con un hash REAL
            var testUser = new User 
            { 
                Id = 1, 
                Username = testUsername, 
                PasswordHash = PasswordHasher.HashPassword("CorrectPassword123"), 
                Role = "User" 
            };
            
            // 1. Configurar el mock del Repositorio: simular que encuentra al usuario
            _mockUserRepository.Setup(r => r.GetByUsernameAsync(testUsername))
                .ReturnsAsync(testUser);

            // Act (Ejecución)
            var result = await _loginUseCase.ExecuteAsync(request);

            // Assert (Verificación)
            Assert.False(result.IsSuccess);
            Assert.Contains("Credenciales inválidas.", result.Errors);
            
            // Verificar que el servicio JWT NO fue llamado (buena práctica)
            _mockJwtTokenService.Verify(s => s.GenerateToken(It.IsAny<User>()), Times.Never);
        }
    }
}