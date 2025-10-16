using ProjFilaDinamica;
using System.ComponentModel.Design;

Fila f = new Fila();

int opcao;

f.CriarFila();

do {
    Console.WriteLine(" 1 - Adicionar Pessoa na fila\n 2 - Remover Pessoa da fila\n 3 - Mostrar numero de pessoas na fila\n 4 - Mostrar nomes na fila");
    Console.WriteLine("\nEscolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());
    Console.Clear();
    switch (opcao)
{

    case 1:
        Pessoa p = new Pessoa();
        Console.WriteLine("Digite o nome da pessoa: ");
        p.Nome = Console.ReadLine();
        f.InserirPessoa(p);
            Console.Clear();
            break;

    case 2:
            f.RemoverPessoa();
            break;
                

    case 3:
        Console.WriteLine($"Numero de inviduos na fila: {f.TamanhoFila()}\n");
            break;
            
    case 4: 
        f.ImprimirFila();
            break;
}
} while (opcao != 5);
