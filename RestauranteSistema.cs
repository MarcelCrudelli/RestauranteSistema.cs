using System;
using System.Linq;

//
// Classe Item: Representa um item do cardápio.
//
public class Item
{
    public int Id { get; set; }
    public string Descricao { get; set; }
    public double Preco { get; set; }

    public Item(int id, string descricao, double preco)
    {
        Id = id;
        Descricao = descricao;
        Preco = preco;
    }
}

//
// Classe Pedido: Gerencia um único pedido e seus itens usando um array.
//
public class Pedido
{
    public int Id { get; set; }
    public string Cliente { get; set; }

    // Array de tamanho fixo para 10 itens
    private Item[] itens = new Item[10];
    private int quantidadeItens = 0; // Contador de itens no pedido

    public Pedido(int id, string cliente)
    {
        Id = id;
        Cliente = cliente;
    }

    public bool AdicionarItem(Item item)
    {
        if (quantidadeItens < itens.Length)
        {
            itens[quantidadeItens] = item;
            quantidadeItens++;
            return true;
        }
        return false;
    }

    public bool RemoverItem(Item item)
    {
        for (int i = 0; i < quantidadeItens; i++)
        {
            if (itens[i] == item)
            {
                // Move os itens subsequentes uma posição para trás
                for (int j = i; j < quantidadeItens - 1; j++)
                {
                    itens[j] = itens[j + 1];
                }
                itens[quantidadeItens - 1] = null; // Limpa a última posição
                quantidadeItens--;
                return true;
            }
        }
        return false;
    }

    public string DadosDoPedido()
    {
        string dados = $"Pedido ID: {Id}\nCliente: {Cliente}\nItens:\n";
        for (int i = 0; i < quantidadeItens; i++)
        {
            dados += $"- {itens[i].Descricao} (R${itens[i].Preco:F2})\n";
        }
        dados += $"Valor Total: R${CalcularTotal():F2}";
        return dados;
    }

    public double CalcularTotal()
    {
        double total = 0;
        for (int i = 0; i < quantidadeItens; i++)
        {
            total += itens[i].Preco;
        }
        return total;
    }
}

//
// Classe Restaurante: Gerencia a coleção de pedidos usando um array.
//
public class Restaurante
{
    private int proxPedido = 1;
    private Pedido[] pedidos = new Pedido[50]; // Array de tamanho fixo para 50 pedidos
    private int quantidadePedidos = 0; // Contador de pedidos no restaurante

    public Pedido NovoPedido(string cliente)
    {
        if (quantidadePedidos < pedidos.Length)
        {
            Pedido novoPedido = new Pedido(proxPedido, cliente);
            pedidos[quantidadePedidos] = novoPedido;
            quantidadePedidos++;
            proxPedido++;
            return novoPedido;
        }
        Console.WriteLine("Limite de 50 pedidos diários atingido.");
        return null;
    }

    public Pedido BuscarPedido(int idPedido)
    {
        for (int i = 0; i < quantidadePedidos; i++)
        {
            if (pedidos[i].Id == idPedido)
            {
                return pedidos[i];
            }
        }
        return null;
    }

    public bool CancelarPedido(Pedido pedido)
    {
        for (int i = 0; i < quantidadePedidos; i++)
        {
            if (pedidos[i] == pedido)
            {
                // Move os pedidos subsequentes uma posição para trás
                for (int j = i; j < quantidadePedidos - 1; j++)
                {
                    pedidos[j] = pedidos[j + 1];
                }
                pedidos[quantidadePedidos - 1] = null;
                quantidadePedidos--;
                return true;
            }
        }
        return false;
    }

    public void ListarTodosPedidos()
    {
        double somaGeral = 0;
        Console.WriteLine("\n--- Lista de Todos os Pedidos ---");
        for (int i = 0; i < quantidadePedidos; i++)
        {
            double totalPedido = pedidos[i].CalcularTotal();
            Console.WriteLine($"ID: {pedidos[i].Id} - Cliente: {pedidos[i].Cliente} - Total: R${totalPedido:F2}");
            somaGeral += totalPedido;
        }
        Console.WriteLine($"\nSoma geral do dia: R${somaGeral:F2}");
        Console.WriteLine("-----------------------------------");
    }
}

//
// Classe Program: O ponto de entrada do aplicativo de console e menu principal.
//
class Program
{
    static Restaurante sistemaRestaurante = new Restaurante();
    static Item[] cardapio = new Item[]
    {
        new Item(1, "Hambúrguer", 25.50),
        new Item(2, "Batata Frita", 12.00),
        new Item(3, "Refrigerante", 8.00),
        new Item(4, "Pizza", 50.00),
        new Item(5, "Salada", 20.00)
    };

    static void Main(string[] args)
    {
        int opcao;
        Pedido pedidoAtual = null;

        do
        {
            Console.WriteLine("\n--- Sistema de Pedidos - Cozinha Industrial ---");
            Console.WriteLine("1. Criar novo pedido");
            Console.WriteLine("2. Adicionar item ao pedido");
            Console.WriteLine("3. Remover item do pedido");
            Console.WriteLine("4. Consultar pedido");
            Console.WriteLine("5. Cancelar pedido");
            Console.WriteLine("6. Listar todos os pedidos");
            Console.WriteLine("0. Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida. Por favor, digite um número.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CriarNovoPedido(ref pedidoAtual);
                    break;
                case 2:
                    AdicionarItemAoPedido(pedidoAtual);
                    break;
                case 3:
                    RemoverItemDoPedido(pedidoAtual);
                    break;
                case 4:
                    ConsultarPedido();
                    break;
                case 5:
                    CancelarPedido();
                    break;
                case 6:
                    sistemaRestaurante.ListarTodosPedidos();
                    break;
                case 0:
                    Console.WriteLine("Saindo do sistema...");
                    break;
                default:
                    Console.WriteLine("Opção não reconhecida. Tente novamente.");
                    break;
            }

        } while (opcao != 0);
    }

    static void CriarNovoPedido(ref Pedido pedidoAtual)
    {
        Console.Write("Digite o nome do cliente: ");
        string cliente = Console.ReadLine();
        pedidoAtual = sistemaRestaurante.NovoPedido(cliente);
        if (pedidoAtual != null)
        {
            Console.WriteLine($"Pedido para {cliente} criado com sucesso! ID: {pedidoAtual.Id}");
        }
    }

    static void AdicionarItemAoPedido(Pedido pedidoAtual)
    {
        if (pedidoAtual == null)
        {
            Console.WriteLine("Nenhum pedido ativo. Crie um novo pedido primeiro (Opção 1).");
            return;
        }

        Console.WriteLine("\n--- Cardápio ---");
        foreach (var item in cardapio)
        {
            Console.WriteLine($"{item.Id}. {item.Descricao} (R${item.Preco:F2})");
        }

        Console.Write("Digite o ID do item a ser adicionado: ");
        if (int.TryParse(Console.ReadLine(), out int itemId))
        {
            Item itemSelecionado = null;
            foreach (var item in cardapio)
            {
                if (item.Id == itemId)
                {
                    itemSelecionado = item;
                    break;
                }
            }

            if (itemSelecionado != null)
            {
                if (pedidoAtual.AdicionarItem(itemSelecionado))
                {
                    Console.WriteLine($"{itemSelecionado.Descricao} adicionado ao pedido {pedidoAtual.Id}.");
                }
                else
                {
                    Console.WriteLine("Limite de 10 itens por pedido atingido.");
                }
            }
            else
            {
                Console.WriteLine("Item não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }

    static void RemoverItemDoPedido(Pedido pedidoAtual)
    {
        if (pedidoAtual == null)
        {
            Console.WriteLine("Nenhum pedido ativo. Crie um novo pedido primeiro (Opção 1).");
            return;
        }
        
        Console.Write("Digite o ID do item a ser removido: ");
        if (int.TryParse(Console.ReadLine(), out int itemId))
        {
            Item itemParaRemover = null;
            foreach (var item in cardapio)
            {
                if (item.Id == itemId)
                {
                    itemParaRemover = item;
                    break;
                }
            }

            if (itemParaRemover != null)
            {
                if (pedidoAtual.RemoverItem(itemParaRemover))
                {
                    Console.WriteLine($"{itemParaRemover.Descricao} removido do pedido {pedidoAtual.Id}.");
                }
                else
                {
                    Console.WriteLine("Item não encontrado no pedido.");
                }
            }
            else
            {
                Console.WriteLine("Item não encontrado no cardápio.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }

    static void ConsultarPedido()
    {
        Console.Write("Digite o ID do pedido que deseja consultar: ");
        if (int.TryParse(Console.ReadLine(), out int idPedido))
        {
            Pedido pedido = sistemaRestaurante.BuscarPedido(idPedido);
            if (pedido != null)
            {
                Console.WriteLine("\n--- Detalhes do Pedido ---");
                Console.WriteLine(pedido.DadosDoPedido());
            }
            else
            {
                Console.WriteLine($"Pedido com ID {idPedido} não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }

    static void CancelarPedido()
    {
        Console.Write("Digite o ID do pedido que deseja cancelar: ");
        if (int.TryParse(Console.ReadLine(), out int idPedido))
        {
            Pedido pedido = sistemaRestaurante.BuscarPedido(idPedido);
            if (pedido != null)
            {
                if (sistemaRestaurante.CancelarPedido(pedido))
                {
                    Console.WriteLine($"Pedido {idPedido} cancelado com sucesso.");
                }
                else
                {
                    Console.WriteLine("Erro ao cancelar o pedido.");
                }
            }
            else
            {
                Console.WriteLine($"Pedido com ID {idPedido} não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }
}