using apiAutenticacao.Data;
using apiAutenticacao.Models;
using apiAutenticacao.Models.DTO;
using apiAutenticacao.Models.Response;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;
using static BCrypt.Net.BCrypt;

namespace apiAutenticacao.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly string _mensagemSucesso;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            // Mensagem do appsettings (fallback se não existir)
            _mensagemSucesso = _configuration["Mensagens:AlterarSenhaSucesso"]
                               ?? "Senha alterada com sucesso!";
        }

        public async Task<ResponseLogin> AlterarSenhaAsync(AlterarSenhaDTO dados)
        {
            try
            {
                // Passo 1: buscar usuário pelo e-mail
                Usuario? usuarioEncontrado = await _context.Usuarios
                    .FirstOrDefaultAsync(u => u.Email == dados.Email);

                // Passo 2: verificar existência
                if (usuarioEncontrado == null)
                {
                    return new ResponseLogin
                    {
                        Erro = true,
                        Message = "Usuário não encontrado."
                    };
                }

                // Passo 3: verificação de segurança — comparar senha atual
                bool senhaConfere = Verify(dados.SenhaAtual, usuarioEncontrado.Senha);

                if (!senhaConfere)
                {
                    // 401 é apropriado quando usuário/credenciais inválidas
                    return new ResponseLogin
                    {
                        Erro = true,
                        Message = "Senha atual incorreta."
                    };
                }

                // Passo 4: gerar hash da nova senha
                usuarioEncontrado.Senha = HashPassword(dados.NovaSenha);
                usuarioEncontrado.ConfirmarSenha = HashPassword(dados.ConfirmarNovaSenha);

                // Passo 5: atualizar no banco
                _context.Usuarios.Update(usuarioEncontrado);
                await _context.SaveChangesAsync();

                return new ResponseLogin
                {
                    Erro = false,
                    Message = _mensagemSucesso,
                    Usuario = new Usuario
                    {
                        Nome = usuarioEncontrado.Nome,
                        Email = usuarioEncontrado.Email
                    }
                };
            }
            catch (Exception ex)
            {
                // Não vaze detalhes sensíveis em produção — aqui é OK para desenvolvimento
                return new ResponseLogin
                {
                    Erro = true,
                    Message = "Erro ao alterar senha: " + ex.Message
                };
            }
        }

        // (outros métodos como Login e Cadastrar permanecem aqui)
    }
}
