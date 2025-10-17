using FilaBancoAula;

Console.WriteLine("Fila dos bancos!");
Banco banco = new Banco();
int op;

void MostrarFila()
{
    Console.WriteLine("Fila Prioritária: ");
    banco.FilaPrioritaria.ExibirFila();
    Console.WriteLine("Fila Normal: ");
    banco.FilaNormal.ExibirFila();
    Console.ReadLine();
}
do
{
    Console.WriteLine("1 - Adicionar");
    Console.WriteLine("2 - Atender");
    Console.WriteLine("3 - Mostrar fila");
    Console.WriteLine("4 - Sair");
    op = int.Parse(Console.ReadLine());

    switch (op)
    {
        case 1:
            Console.WriteLine("Informe o nome do cliente: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Informe a idade do cliente: ");
            int idade = int.Parse(Console.ReadLine());

            Cliente c = new Cliente(nome, idade);

            if (c.EhPrioritario)
                banco.FilaPrioritaria.Enfileirar(c);
                
            else
                banco.FilaNormal.Enfileirar(c);
            MostrarFila();
            Console.Clear();
            break;
        case 2:
            c = banco.AtenderCliente();
            if (c == null)
                Console.WriteLine("Nenhum cliente na fila");
            else
                Console.WriteLine(c.ToString());
            MostrarFila();
            Console.Clear();
            break;
        case 3:
            MostrarFila();
            Console.Clear();
            break;
        default:
            break;
    }

} while (op != 4);