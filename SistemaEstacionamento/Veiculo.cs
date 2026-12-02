namespace SistemaEstacionamento
{
    public abstract class Veiculo
    {
        private string placa;
        private string marca;
        private string modelo;

        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }

        public string Marca
        {
            get { return marca; }
            set { marca = value; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value; }
        }

        public DateTime HoraEntrada { get; set; }
        public DateTime HoraSaida { get; set; }

        public Veiculo(string placa, string marca, string modelo, DateTime entrada, DateTime saida)
        {
            Placa = placa;
            Marca = marca;
            Modelo = modelo;
            HoraEntrada = entrada;
            HoraSaida = saida;
        }

        protected int CalcularHorasPermanencia()
        {
            TimeSpan duracao = HoraSaida - HoraEntrada;
            int horas = (int)Math.Ceiling(duracao.TotalHours);
            return horas < 1 ? 1 : horas;
        }

        public abstract decimal CalcularValorEstacionamento();
    }
}