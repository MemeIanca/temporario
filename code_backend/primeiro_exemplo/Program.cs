using primeiro_exemplo;

namespace primeiro_exemplo
{
    public class Pessoa
    {
        // Atributos (caracteristicas)
        public string Nome;
        public int Idade;

        // Método (ação/comportamento)
        public void Apresentar()
        {
            Console.WriteLine($"Olá! Meu nome é {Nome} e tenho {Idade} anos");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"hello world");
            Pessoa p = new Pessoa();
            p.Idade = 30;
            p.Nome = "Odirlei";
            p.Apresentar();
        }
    }

}

