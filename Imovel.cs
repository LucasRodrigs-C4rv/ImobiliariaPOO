namespace Imobiliaria
{
    public abstract class Imovel
    {
        protected string endereco;
        protected int numero;
        protected bool alugado;
        protected Proprietario proprietario;

        protected Imovel(string endereco, int numero, Proprietario proprietario)
        {
            this.endereco = endereco;
            this.numero = numero;
            this.proprietario = proprietario;
            this.alugado = false;
        }

        public string GetEndereco() => endereco;
        public int GetNumero() => numero;
        public bool EstaAlugado() => alugado;
        public Proprietario GetProprietario() => proprietario;

        public void Alugar() => alugado = true;
        public void Disponibilizar() => alugado = false;

        public abstract int CalcularAluguel(int dias);
        public abstract string EstaAlugadoMensagem();
    }
}
