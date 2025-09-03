namespace Quality.BpoRh.Domain.Financeiro
{
    public class Endereco
    {
        public string Logradouro { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty; // 2 letras
        public string Cep { get; set; } = string.Empty;
    }
}
