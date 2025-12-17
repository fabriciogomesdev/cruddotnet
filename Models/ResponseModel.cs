using Crud_Dotnet_Estudo.Migrations;

namespace Crud_Dotnet_Estudo.Models
{
    public class ResponseModel<T>
    {
        public T? Dados {get; set; }
        public string Mensagem { get; set; } = string.Empty;
        public bool Status { get; set; } = true;
    }
}
