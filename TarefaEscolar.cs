using System;

namespace OrganizadorTarefas
{
    // Classe derivada que representa uma tarefa escolar
    public class TarefaEscolar : Tarefa
    {
        // Atributos específicos desta classe
        private string materia;
        private DateTime dataEntrega;

        // Propriedades públicas
        public string Materia
        {
            get { return materia; }
            set { materia = value; }
        }

        public DateTime DataEntrega
        {
            get { return dataEntrega; }
            set { dataEntrega = value; }
        }

        // Construtor que recebe descrição, matéria e data de entrega
        public TarefaEscolar(string descricao, string materia, DateTime dataEntrega) : base(descricao)
        {
            this.materia = materia;
            this.dataEntrega = dataEntrega;
        }

        // Sobrescrita do método ExibirDados (polimorfismo)
        public override void ExibirDados()
        {
            base.ExibirDados(); // chama o método da classe base
            Console.WriteLine($"Matéria: {Materia}");
            Console.WriteLine($"Data de Entrega: {DataEntrega:dd/MM/yyyy}");
        }
    }
}
