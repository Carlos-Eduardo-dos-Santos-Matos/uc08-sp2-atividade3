namespace SistemaEstacionamento
{
    public class PagamentoCartao : IPagamento
    {
        public string Modalidade { get; set; }

        public PagamentoCartao(string modalidade)
        {
            Modalidade = modalidade;
        }

        public void FinalizarPagamento(decimal valorTotal)
        {
            decimal taxa = valorTotal * 0.02m;
            decimal totalComTaxa = valorTotal + taxa;

            Console.WriteLine($"\n--- Pagamento via Cartão ({Modalidade}) ---");
            Console.WriteLine($"Valor original: R$ {valorTotal:F2}");
            Console.WriteLine($"Taxa administrativa (2%): R$ {taxa:F2}");
            Console.WriteLine($"Total cobrado no cartão: R$ {totalComTaxa:F2}");
            Console.WriteLine("Transação aprovada!");
        }
    }
}