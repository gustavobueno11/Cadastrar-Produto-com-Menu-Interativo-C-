using Produto;

Gerenciamento g = new Gerenciamento();

int op = 0;
while (op != 4)
{
    Console.WriteLine("=======================================================");
    Console.WriteLine("Entre com o número 1 - Cadastrar os dados do produto.");
    Console.WriteLine(" Entre com o número 2 - Mostrar os dados cadastrados.");
    Console.WriteLine("Entre com o número 3 - Mostrar o valor total.");
    Console.WriteLine("Entre com o número 4 - Sair.");
    Console.WriteLine("=======================================================");


    op = int.Parse(Console.ReadLine());
    switch (op)
    {
        case 1:
            Console.WriteLine("Entre com o nome do produto: ");
            g.Nome = (Console.ReadLine());

            Console.WriteLine("Entre com o preço do produto: ");
            g.Preco = double.Parse(Console.ReadLine());

            Console.WriteLine("Entre com a quantidade do produto: ");
            g.Quantidade = int.Parse(Console.ReadLine());
            break;

        case 2:
            Console.WriteLine("===Dados cadastrados===");
            Console.WriteLine($"Nome: {g.Nome}");
            Console.WriteLine($"Preço: {g.Preco}");
            Console.WriteLine($"Quantidade: {g.Quantidade}");

            break;

        case 3:
            Console.WriteLine("=== Valor Total do Produto ===");
            Console.WriteLine($"Total: R$ {g.ValorTotal()},00 ");
            break;

        case 4:
            Console.WriteLine("Saindo...");
            break;

        default:
            Console.WriteLine("Opção inválida, tente novamente!");
            break;

    }
}
