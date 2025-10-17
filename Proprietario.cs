namespace Imobiliaria
{
    public class Proprietario
    {
        private string nome;
        private string telefone;
        private string cpf;

        public Proprietario(string nome, string telefone, string cpf)
        {
            this.nome = nome;
            this.telefone = telefone;
            this.cpf = cpf;
        }

        public string Nome => nome;
        public string Telefone => telefone;
        public string Cpf => cpf;

        public override string ToString()
        {
            return $"{nome} (CPF: {cpf}, Tel: {telefone})";
        }
    }
}

