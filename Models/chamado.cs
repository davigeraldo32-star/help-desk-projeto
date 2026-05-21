using System;

namespace HelpDeskMvc.Models
{
    public class Chamado
    {
        public int Id { get; set; }
        public string Titulo { get; set; }        // Nome do Produto
        public string Descricao { get; set; }     // Detalhes extras se necessário
        public decimal Preco { get; set; }         // Preço numérico
        public int Quantidade { get; set; }       // Quantidade inteira
        public string Fornecedores { get; set; }   // Fornecedor real
        public string Categoria { get; set; }      // Categoria real
        public string Status { get; set; }         
        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
    }
}
