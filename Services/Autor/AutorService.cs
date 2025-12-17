using Crud_Dotnet_Estudo.Data;
using Crud_Dotnet_Estudo.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud_Dotnet_Estudo.Services.Autor
{
    public class AutorService : AutorInterface
    {
        private readonly AppDbContext _context;
        public AutorService(AppDbContext context) 
        {
            _context = context;
        }

        public async Task<ResponseModel<AutorModel>> BuscarAutorPorId(int idAutor)
        {
            ResponseModel<AutorModel> resposta = new ResponseModel<AutorModel>();

            try
            {
                var autor = await _context.Autores
                    .AsNoTracking() // ajuda a evitar efeito colateral de tracking
                    .FirstOrDefaultAsync(a => a.Id == idAutor);

                // 🔍 VALIDAÇÃO 1 — objeto realmente veio?
                if (autor == null)
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Autor não encontrado (objeto nulo).";
                    return resposta;
                }

                // 🔍 VALIDAÇÃO 2 — propriedades vieram materializadas?
                if (autor.Id == 0)
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Autor encontrado, mas Id não foi materializado.";
                    return resposta;
                }

                // Ajuste o nome conforme seu model real
                if (string.IsNullOrWhiteSpace(autor.Name)) // ou autor.Nome
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Autor encontrado, mas Name/Nome veio vazio. Verifique o mapeamento.";
                    return resposta;
                }

                // ✅ Se chegou aqui, o objeto está válido
                resposta.Dados = autor;
                resposta.Mensagem = "Autor encontrado com sucesso.";
                resposta.Status = true;

                return resposta;
            }
            catch (Exception ex)
            {
                resposta.Status = false;
                resposta.Mensagem = $"Erro inesperado: {ex.Message}";
                return resposta;
            }
        }


        public async Task<ResponseModel<AutorModel>> BuscarAutorPorIdLivro(int idAutor)
        {
            ResponseModel<AutorModel> resposta = new ResponseModel<AutorModel>();
            try
            {

                var autor = await _context.Autores.FirstOrDefaultAsync(autorBanco => autorBanco.Id == idAutor);

                if(autor == null)
                {
                    resposta.Status = false;
                    resposta.Mensagem = "Autor não encontrado.";
                    return resposta;
                }
                resposta.Dados = autor;
                resposta.Mensagem = "Autor encontrado com sucesso.";
                
                return resposta;
                
            }
            catch (Exception ex)
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }
        }

        public async Task<ResponseModel<List<AutorModel>>> ListarAutores()
        {
            ResponseModel<List<AutorModel>> resposta = new ResponseModel<List<AutorModel>>();
            try 
            {
                var autores = await _context.Autores.ToListAsync();
                resposta.Dados = autores;
                resposta.Mensagem = "Autores encontrados com sucesso.";
                return resposta;
            } 
            catch (Exception ex) 
            {
                resposta.Mensagem = ex.Message;
                resposta.Status = false;
                return resposta;
            }


        }
    }
}
