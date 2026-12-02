using SistemaEstacionamento;

Console.WriteLine("=== SISTEMA DE GESTÃO DE ESTACIONAMENTO ===");
Console.Write("Tipo de veículo (1 - Carro | 2 - Moto): ");
int tipoVeiculo = int.Parse(Console.ReadLine());

Console.Write("Placa: ");
string placa = Console.ReadLine();

Console.Write("Marca: ");
string marca = Console.ReadLine();

Console.Write("Modelo: ");
string modelo = Console.ReadLine();

Console.Write("Hora de entrada (ex: 14:00): ");
DateTime entrada = DateTime.Parse(Console.ReadLine());

Console.Write("Hora de saída (ex: 17:30): ");
DateTime saida = DateTime.Parse(Console.ReadLine());

Veiculo veiculo;

if (tipoVeiculo == 1)
{
    veiculo = new Carro(placa, marca, modelo, entrada, saida);
}
else
{
    veiculo = new Moto(placa, marca, modelo, entrada, saida);
}

decimal valorTotal = veiculo.CalcularValorEstacionamento();

Console.WriteLine("\n--- Resumo da Permanência ---");
Console.WriteLine($"Veículo: {veiculo.Marca} {veiculo.Modelo} | Placa: {veiculo.Placa}");
Console.WriteLine($"Valor total a pagar: R$ {valorTotal:F2}");

Console.WriteLine("\nEscolha a forma de pagamento:");
Console.WriteLine("1 - Cartão de Débito");
Console.WriteLine("2 - Cartão de Crédito");
Console.WriteLine("3 - Dinheiro");
Console.WriteLine("4 - PIX");
Console.Write("Opção: ");
int opcaoPagamento = int.Parse(Console.ReadLine());

IPagamento pagamento;

switch (opcaoPagamento)
{
    case 1:
        pagamento = new PagamentoCartao("Débito");
        break;
    case 2:
        pagamento = new PagamentoCartao("Crédito");
        break;
    case 3:
        pagamento = new PagamentoDinheiro();
        break;
    case 4:
        pagamento = new PagamentoPix();
        break;
    default:
        Console.WriteLine("Opção inválida. Finalizando como Dinheiro.");
        pagamento = new PagamentoDinheiro();
        break;
}

pagamento.FinalizarPagamento(valorTotal);