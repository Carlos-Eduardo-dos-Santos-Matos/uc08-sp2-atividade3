namespace SistemaEstacionamento
{
    public class PagamentoPix : IPagamento
    {
        public void FinalizarPagamento(decimal valorTotal)
        {
            string chaveAleatoria = Guid.NewGuid().ToString();

            Console.WriteLine($"\n--- Pagamento via PIX ---");
            Console.WriteLine($"Valor a pagar: R$ {valorTotal:F2}");
            Console.WriteLine($"Chave PIX aleatória gerada: {chaveAleatoria}");
            Console.WriteLine("Aguardando confirmação... Pagamento PIX concluído!");
        }
    }
}