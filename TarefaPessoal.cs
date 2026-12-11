using System;

namespace OrganizadorTarefas
{
    // Classe derivada que representa uma tarefa pessoal
    public class TarefaPessoal : Tarefa
    {
        // Atributo específico desta classe
        private string categoria;

        // Propriedade pública
        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        // Construtor que recebe descrição e categoria
        public TarefaPessoal(string descricao, string categoria) : base(descricao)
        {
            this.categoria = categoria;
        }

        // Sobrescrita do método ExibirDados (polimorfismo)
        public override void ExibirDados()
        {
            base.ExibirDados(); // chama o método da classe base
            Console.WriteLine($"Categoria: {Categoria}");
        }
    }
}
