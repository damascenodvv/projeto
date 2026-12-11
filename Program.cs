using System;

namespace OrganizadorTarefas
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ORGANIZADOR DE TAREFAS ===\n");

            // Criando uma tarefa pessoal
            TarefaPessoal tarefaPessoal = new TarefaPessoal(
                "Comprar material de escritório",
                "Casa"
            );

            // Criando uma tarefa escolar
            TarefaEscolar tarefaEscolar = new TarefaEscolar(
                "Entregar trabalho de Programação Orientada a Objetos",
                "POO",
                new DateTime(2026, 12, 15)
            );

            // Usando variáveis do tipo Tarefa (polimorfismo)
            Tarefa t1 = tarefaPessoal;
            Tarefa t2 = tarefaEscolar;

            Console.WriteLine("--- Tarefas antes de marcar como concluída ---\n");

            Console.WriteLine(">>> Tarefa Pessoal:");
            t1.ExibirDados();
            Console.WriteLine();

            Console.WriteLine(">>> Tarefa Escolar:");
            t2.ExibirDados();
            Console.WriteLine();

            // Marcando a tarefa escolar como concluída
            Console.WriteLine("--- Marcando a tarefa escolar como concluída ---\n");
            t2.MarcarComoConcluida();

            Console.WriteLine("--- Tarefas depois de marcar como concluída ---\n");

            Console.WriteLine(">>> Tarefa Pessoal:");
            t1.ExibirDados();
            Console.WriteLine();

            Console.WriteLine(">>> Tarefa Escolar:");
            t2.ExibirDados();
            Console.WriteLine();

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}
