using System;

namespace OrganizadorTarefas
{
    // Classe abstrata base que representa uma tarefa genérica
    public abstract class Tarefa
    {
        // Atributos privados (encapsulamento)
        private string descricao;
        private bool concluida;

        // Propriedades públicas para acessar os dados
        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        public bool Concluida
        {
            get { return concluida; }
            private set { concluida = value; } // só pode ser alterado internamente
        }

        // Construtor que recebe a descrição
        public Tarefa(string descricao)
        {
            this.descricao = descricao;
            this.concluida = false; // toda tarefa começa como não concluída
        }

        // Método para marcar a tarefa como concluída
        public void MarcarComoConcluida()
        {
            Concluida = true;
        }

        // Método virtual que será sobrescrito nas classes derivadas (polimorfismo)
        public virtual void ExibirDados()
        {
            string status = Concluida ? "Concluída" : "Pendente";
            Console.WriteLine($"Descrição: {Descricao}");
            Console.WriteLine($"Status: {status}");
        }
    }
}
