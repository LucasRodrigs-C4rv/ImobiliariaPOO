namespace Imobiliaria
{
    public class Casa : Imovel
    {
        public Casa(string endereco, int numero, Proprietario proprietario)
            : base(endereco, numero, proprietario)
        {
        }

        public override int CalcularAluguel(int dias)
        {
            int valorPorDia = 150;
            return valorPorDia * dias;
        }

        public override string EstaAlugadoMensagem()
        {
            return EstaAlugado()
                ? "A casa está alugada."
                : "A casa está disponível.";
        }
    }
}
