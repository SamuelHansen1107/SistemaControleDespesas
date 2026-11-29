class Program
{
    List<string> descricoes = new List<string>();
    List<string> categorias = new List<string>();
    List<decimal> valores = new List<decimal>();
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
                    Console.WriteLine("Cadastrar despesa");
                    break;
                case 2:
                    Console.WriteLine("Listar despesas");
                    break;
                case 3:
                    Console.WriteLine("Consultar total de despesas");
                    break;
                case 4:
                    Console.WriteLine("Filtrar despesas por categoria");
                    break;
                case 5:
                    Console.WriteLine("Sair/Encerrar");
                    break;
                default:
                    Console.WriteLine("Opção inválida! Voltando para menu...");
                    break;
            }
        }
    }
}