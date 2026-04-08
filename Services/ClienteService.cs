using DriveNow.API.Models;

namespace DriveNow.API.Services
{
    public class ClienteService
    {
        public List<string> ValidarCliente(Cliente cliente)
        {
            List<string> erros = new List<string>();

            if (cliente.Nome == null || cliente.Nome == "")
                erros.Add("O Nome é obrigatório.");


            if (cliente.Email == null || cliente.Email == "")
                erros.Add("O Email é obrigatório.");
            else if (!cliente.Email.Contains("@"))
                erros.Add("O Email deve ser um endereço de email válido.");

            if (cliente.Cpf == null || cliente.Cpf == "")
                erros.Add("O CPF é obrigatório.");
            else if (cliente.Cpf.Length != 11)
                erros.Add("O CPF deve ter 11 caracteres.");

            return erros;
        }
    }
}
