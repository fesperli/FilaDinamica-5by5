using AtendimentoBancoFila;


Banco banco = new Banco();  
int opcao;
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
    Console.WriteLine(" 1 - Adicionar Cliente: \n 2 - Atender  cliente\n 3 - Mostrar Fila: \n 4 - Sair");
    Console.WriteLine("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());


    switch (opcao)
    {
        case 1:
            Console.WriteLine("Digite o nome do cliente: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite a idade do cliente: ");
            int idade = int.Parse(Console.ReadLine());
            
            Cliente cliente = new Cliente (nome, idade);

            if (cliente.ehPrioritario)
            {
                banco.FilaPrioritaria.Enfileirar(cliente);
            } else
            {
                banco.FilaNormal.Enfileirar(cliente);
            }
            MostrarFila();
            Console.Clear();
                break;
        case 2:
            cliente = banco.AtenderCliente();
            if (cliente == null)
            {
                Console.WriteLine("Nao tem cliente na fila");
            } else
            {
                Console.WriteLine(cliente.ToString());
            }
            MostrarFila();
            Console.Clear();
                break;
        case 3:
            MostrarFila();
            break;
        default:
            break;
    }
} while (opcao != 4);