namespace SistemaEstacionamento
{
    public class Carro : Veiculo
    {
        public Carro(string placa, string marca, string modelo, DateTime entrada, DateTime saida)
            : base(placa, marca, modelo, entrada, saida)
        {
        }

        public override decimal CalcularValorEstacionamento()
        {
            int horas = CalcularHorasPermanencia();
            decimal valor = 12.00m;

            if (horas > 1)
            {
                valor += (horas - 1) * 3.00m;
            }

            return valor;
        }
    }
}