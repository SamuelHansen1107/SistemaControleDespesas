class Program
{
    static List<string> descricoes = new List<string>();
    static List<string> categorias = new List<string>();
    static List<decimal> valores = new List<decimal>();
    static void Main()
    {

        int opcao = 0;

        while (opcao != 5)
        {
            Console.WriteLine("|===== Controle de Despesas =====|");
            Console.WriteLine("[1] Cadastrar despesa");
            Console.WriteLine("[2] Listar despesas");
            Console.WriteLine("[3] Consultar total de despesas");
            Console.WriteLine("[4] Filtrar despesas por categoria");
            Console.WriteLine("[5] Sair/Encerrar");

            Console.Write("Digita uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    CadastrarDespesa();
                    break;
                case 2:
                    ListarDespesas();
                    break;
                case 3:
                    ConsultarTotalDespesas();
                    break;
                case 4:
                    FiltrarPorCategoria();
                    break;
                case 5:
                    Console.WriteLine("Sair/Encerrar");
                    break;
                default:
                    Console.WriteLine("Opção inválida! Voltando para menu...");
                    break;
            }
        }

        static void CadastrarDespesa()
        {
            Console.Write("\nInforme a descrição da despesa: ");
            string descricao = Console.ReadLine();

            Console.Write("\nInforme o valor da despesa: R$ ");
            decimal valor = decimal.Parse(Console.ReadLine());

            int opcaoCategoria = 0;
            string categoria = "";

            while (opcaoCategoria < 1 || opcaoCategoria > 7)

            {
                Console.WriteLine("|===== Escolha a Categoria =====|");
                Console.WriteLine("[1] Alimentação");
                Console.WriteLine("[2] Transporte");
                Console.WriteLine("[3] Lazer");
                Console.WriteLine("[4] Saúde");
                Console.WriteLine("[5] Moradia");
                Console.WriteLine("[6] Educação");
                Console.WriteLine("[7] Outros");

                Console.Write("Digite a opção da categoria: ");
                opcaoCategoria = int.Parse(Console.ReadLine());

                switch (opcaoCategoria)
                {
                    case 1:
                        categoria = "Alimentação";
                        break;
                    case 2:
                        categoria = "Transporte";
                        break;
                    case 3:
                        categoria = "Lazer";
                        break;
                    case 4:
                        categoria = "Saúde";
                        break;
                    case 5:
                        categoria = "Moradia";
                        break;
                    case 6:
                        categoria = "Educação";
                        break;
                    case 7:
                        categoria = "Outros";
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
            descricoes.Add(descricao);
            valores.Add(valor);
            categorias.Add(categoria);

            Console.WriteLine("Despesa cadastrada com sucesso!");
        }

        static void ListarDespesas()
        {
            if (descricoes.Count == 0)
            {
                Console.WriteLine("Nenhuma despesa cadastrada!");
                return;
            }

            Console.WriteLine("|===== Despesas CADASTRADAS =====|");

            for (int i = 0; i < descricoes.Count; i++)
            {
                Console.WriteLine($"\nDescrição: {descricoes[i]}");
                Console.WriteLine($"\nValor: {valores[i]}");
                Console.WriteLine($"\nCategoria: {categorias[i]}");
                Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
            }
        }

        static void ConsultarTotalDespesas()
        {
            decimal valorTotal = 0;
            for (int i = 0; i < valores.Count; i++)
            {
                valorTotal += valores[i];
            }
            Console.WriteLine($"Valor total das despesas: R${valorTotal}");
        }

        static void FiltrarPorCategoria()
        {
            int opcaoCategoria = 0;
            string categoria = "";
            bool encontrou = false;

            while (opcaoCategoria < 1 || opcaoCategoria > 7)

            {
                Console.WriteLine("|===== Escolha a Categoria =====|");
                Console.WriteLine("[1] Alimentação");
                Console.WriteLine("[2] Transporte");
                Console.WriteLine("[3] Lazer");
                Console.WriteLine("[4] Saúde");
                Console.WriteLine("[5] Moradia");
                Console.WriteLine("[6] Educação");
                Console.WriteLine("[7] Outros");

                Console.Write("Digite a opção da categoria: ");
                opcaoCategoria = int.Parse(Console.ReadLine());

                switch (opcaoCategoria)
                {
                    case 1:
                        categoria = "Alimentação";
                        break;
                    case 2:
                        categoria = "Transporte";
                        break;
                    case 3:
                        categoria = "Lazer";
                        break;
                    case 4:
                        categoria = "Saúde";
                        break;
                    case 5:
                        categoria = "Moradia";
                        break;
                    case 6:
                        categoria = "Educação";
                        break;
                    case 7:
                        categoria = "Outros";
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }

            for (int i = 0; i < categorias.Count; i++)
            {
                if (categorias[i] == categoria)
                {
                    Console.WriteLine($"\nDescrição: {descricoes[i]}");
                    Console.WriteLine($"\nValor: {valores[i]}");
                    Console.WriteLine($"\nCategoria: {categorias[i]}");

                    encontrou = true;
                    Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
                }
            }
            if (encontrou == false)
            {
                Console.WriteLine("Nenhuma categoria encontrada!");
            }
        }
    }
}