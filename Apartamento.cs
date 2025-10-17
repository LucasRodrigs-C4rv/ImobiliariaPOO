namespace Imobiliaria
{
    public class Apartamento : Imovel
    {
        public Apartamento(string endereco, int numero, Proprietario proprietario)
            : base(endereco, numero, proprietario)
        {
        }

        public override int CalcularAluguel(int dias)
        {
            int valorPorDia = 200;
            return valorPorDia * dias;
        }

        public override string EstaAlugadoMensagem()
        {
            return EstaAlugado()
                ? $"O apartamento nº {GetNumero()} está alugado."
                : $"O apartamento nº {GetNumero()} está disponível.";
        }
    }
}
