using apiAutenticacao.Models.DTO;
using apiAutenticacao.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace apiAutenticacao.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AuthService _authService;

        public UsuariosController(AuthService authService)
        {
            _authService = authService;
        }

        // PATCH api/usuarios/alterar-senha
        [HttpPatch("alterar-senha")]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDTO dados)
        {
            // 1) Validação automática do DTO via DataAnnotations
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // 2) Chama o serviço (a lógica fica toda lá)
            var resultado = await _authService.AlterarSenhaAsync(dados);

            // 3) Interpreta o resultado para retornar códigos HTTP adequados
            if (resultado == null)
                return StatusCode(500, "Resposta inesperada do serviço.");

            if (resultado.Erro)
            {
                // se mensagem for "Senha atual incorreta" retornamos 401
                if (resultado.Message?.Contains("Senha atual", System.StringComparison.OrdinalIgnoreCase) == true)
                    return Unauthorized(resultado);

                // caso usuário não encontrado — 404
                if (resultado.Message?.Contains("não encontrado", System.StringComparison.OrdinalIgnoreCase) == true)
                    return NotFound(resultado);

                // erro genérico de validação/negócio
                return BadRequest(resultado);
            }

            // sucesso: 200 OK com a resposta
            return Ok(resultado);
        }
    }
}
