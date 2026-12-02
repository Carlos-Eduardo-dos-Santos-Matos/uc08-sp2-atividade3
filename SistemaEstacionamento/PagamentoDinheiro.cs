namespace SistemaEstacionamento
{
    public class PagamentoDinheiro : IPagamento
    {
        public void FinalizarPagamento(decimal valorTotal)
        {
            Console.WriteLine($"\n--- Pagamento em Dinheiro ---");
            Console.WriteLine($"Total a pagar: R$ {valorTotal:F2}");
            Console.Write("Informe o valor entregue pelo cliente (R$): ");
            decimal valorEntregue = decimal.Parse(Console.ReadLine());

            if (valorEntregue >= valorTotal)
            {
                decimal troco = valorEntregue - valorTotal;
                Console.WriteLine($"Pagamento confirmado! Troco devido: R$ {troco:F2}");
            }
            else
            {
                Console.WriteLine($"Valor insuficiente! Faltam R$ {(valorTotal - valorEntregue):F2}.");
            }
        }
    }
}