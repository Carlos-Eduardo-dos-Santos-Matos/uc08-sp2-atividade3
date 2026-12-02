namespace SistemaEstacionamento
{
    public interface IPagamento
    {
        void FinalizarPagamento(decimal valorTotal);
    }
}