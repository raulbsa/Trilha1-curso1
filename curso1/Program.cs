//// Screen Sound
//string mensagemDeBoasVindas = "Boas vindas ao Screen Sound";

////List<string> bandas = new List<string> {"U2", "The Beatles", "Calypso"};

//Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>>();
//bandasRegistradas.Add("Linkin Park", new List<int> { 10, 8, 6 });
//bandasRegistradas.Add("The Beatles", new List<int>());

//void ExibirLogo()
//{
//    Console.WriteLine(@"

//░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
//██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
//╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
//░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
//██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
//╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░
//");
//    Console.WriteLine(mensagemDeBoasVindas);
//}

//void ExibirOpcoesDoMenu()
//{
//    Console.WriteLine("Digite 1 para registrar uma banda");
//    Console.WriteLine("Digite 2 para mostrar todas as bandas");
//    Console.WriteLine("Digite 3 para avaliar uma banda");
//    Console.WriteLine("Digite 4 para exibir a média de uma banda");
//    Console.WriteLine("Digite -1 para sair");

//    Console.Write("\nDigite a sua opção: ");
//    string opcaoEscolhida = Console.ReadLine()!; //! para não retornar um valor nulo
//    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida);
//    switch (opcaoEscolhidaNumerica)
//    {
//        case 1:
//            RegistrarBanda();
//            break;
//        case 2:
//            MostrarBandasRegistradas();
//            break;
//        case 3:
//            AvaliarBanda();
//            break;
//        case 4:
//            ExibirMedia();
//            break;
//        case -1:
//            Console.WriteLine("Tchau! " + opcaoEscolhidaNumerica);
//            break;
//        default:
//            Console.WriteLine("Opção inválida");
//            break;
//    }
//}

//void RegistrarBanda()
//{
//    Console.Clear();
//    ExibirTituloDaOpcao("Registro das bandas");
//    Console.Write("Digite o nome da banda que deseja registrar: ");
//    string nomeDaBanda = Console.ReadLine()!;
//    bandasRegistradas.Add(nomeDaBanda, new List<int>());
//    Console.WriteLine($"A banda {nomeDaBanda} foi registrada");
//    Thread.Sleep(4000);
//    Console.Clear();
//    ExibirOpcoesDoMenu();
//}

//void ExibirMedia()
//{
//    Console.Clear();
//    ExibirTituloDaOpcao("Média das bandas");
//    Console.Write("Digite o nome da banda que deseja ver a média: ");
//    string nomeDaBanda = Console.ReadLine()!;
//    if (bandasRegistradas.ContainsKey(nomeDaBanda))
//    {
//        List<int> notasDaBanda = bandasRegistradas[nomeDaBanda];
//        Console.WriteLine($"\nA média da banda {nomeDaBanda} é: {notasDaBanda.Average()}");
//        Console.WriteLine("Digite uma tecla para voltar ao menu principal: ");
//        Console.ReadKey(true);
//        Console.Clear();
//        ExibirOpcoesDoMenu();
//    }
//    else
//    {
//        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada");
//        Console.WriteLine("Digite uma tecla para voltar ao menu principal: ");
//        Console.ReadKey(true);
//        Console.Clear();
//        ExibirOpcoesDoMenu();
//    }
//}

//void MostrarBandasRegistradas()
//{
//    Console.Clear();
//    ExibirTituloDaOpcao("Exibindo todas as bandas registradas");
//    //for (int i = 0; i < bandas.Count; i++)
//    //{
//    //    Console.WriteLine($"Banda: {bandas[i]}");
//    //}

//    foreach (string banda in bandasRegistradas.Keys)
//    {
//        Console.WriteLine($"Banda: {banda}");
//    }


//    Console.WriteLine("\nDigite uma tecla para voltar ao menu");
//    Console.ReadKey();
//    Console.Clear();
//    ExibirOpcoesDoMenu();
//}

//void ExibirTituloDaOpcao(string titulo)
//{
//    int quantidadeDeLetras = titulo.Length;
//    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*'); // Pega uma string vazia e adiciona um total de asteriscos com esse total de letras
//    Console.WriteLine(asteriscos);
//    Console.WriteLine(titulo);
//    Console.WriteLine(asteriscos + "\n");

//}

//void AvaliarBanda()
//{
//    // digite qual banda deseja avaliar
//    // se a banda existir no dicionario >> atribuir uma nota
//    // senão, volta para o menu principal
//    Console.Clear(); // limpando a janela para dar a impressão que está indo para uma aba diferente
//    ExibirTituloDaOpcao("Avaliar banda");
//    Console.Write("Digite o nome da banda que deseja avaliar: ");
//    string nomeDaBanda = Console.ReadLine();
//    if (bandasRegistradas.ContainsKey(nomeDaBanda))
//    {
//        Console.Write($"Qual a nota que a banda {nomeDaBanda} merece? ");
//        int nota = int.Parse(Console.ReadLine()!);
//        bandasRegistradas[nomeDaBanda].Add(nota);
//        Console.WriteLine($"\nA nota {nota} foi registrada com sucesso para a banda {nomeDaBanda}");
//        Thread.Sleep(2000);
//        Console.Clear();
//        ExibirOpcoesDoMenu();
//    }
//    else
//    {
//        Console.WriteLine($"\nA banda {nomeDaBanda} não foi encontrada");
//        Console.WriteLine("Digite uma tecla para voltar ao menu principal: ");
//        Console.ReadKey(true);
//        Console.Clear();
//        ExibirOpcoesDoMenu();
//    }
//}



//ExibirLogo();
//ExibirOpcoesDoMenu();

/////////////////////////////////////////////////////////////////////////////////////
// Prática aula 1
//string curso = "C#: criando sua primeira aplicação";
//Console.WriteLine(curso);
//string nome = "Raul";
//string sobrenome = "Silva";
//Console.WriteLine("Professor1\nProfessor2");

/////////////////////////////////////////////////////////////////////////////////////
// Prática aula 2
//Console.WriteLine("Digite uma nota entre 0 e 10: ");
//string notaMedia = Console.ReadLine()!;
//int media = int.Parse(notaMedia);
//if (media >= 5)
//{
//    Console.WriteLine("Nota suficiente para aprovação");
//}

//List<string> linguagens = new List<string> { "C#", "Java", "JavaScript"};
//if (linguagens.Contains("C#"))
//{
//    Console.WriteLine("C# está na lista");
//} else
//{
//    Console.WriteLine("C# não está na lista");
//}

//List<int> numeros = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//Console.Write("Digite um número: ");
//string numero = Console.ReadLine()!;
//int n = int.Parse(numero);
//Console.WriteLine(numeros[n]);

/////////////////////////////////////////////////////////////////////////////////////
// jogo aula 2
//int aleatorio = new Random().Next(1, 100);
//bool validacao = false;

//Console.WriteLine("Digite um número entre 1 e 100: ");
//string chute = Console.ReadLine()!;
//int chuteNumerio = int.Parse(chute);
//do
//{
//    if (chuteNumerio == aleatorio)
//    {
//        Console.WriteLine($"Parabéns, você acertou! O número secreto era {aleatorio}.");
//        validacao = true;
//    }
//    else
//    {
//        if (chuteNumerio < aleatorio)
//        {
//            Console.WriteLine("O número secreto é maior");
//        }
//        else
//        {
//            Console.WriteLine("O número secreto é menor");
//        }
//        Console.WriteLine("Tente novamente: ");
//        chute = Console.ReadLine()!;
//        chuteNumerio = int.Parse(chute);
//    }

//} while (!validacao);

/////////////////////////////////////////////////////////////////////////////////////
// Prática aula 3
//Console.Write("Digite um número decimal: ");
//string a = Console.ReadLine()!;
//double aDecimal = double.Parse(a);

//Console.Write("Digite outro número decimal: ");
//string b = Console.ReadLine()!;
//double bDecimal = double.Parse(b);

//double soma = aDecimal + bDecimal;
//double subtracao = aDecimal - bDecimal;
//double multiplicacao = aDecimal * bDecimal;
//double divisao = aDecimal / bDecimal;

//Console.WriteLine($"Soma {soma}, Subtração: {subtracao}, Multiplicação: {multiplicacao}, Divisão: {divisao}");

/////////////////////////////////////////////////////////////////////////////////////
//List<string> bandas = new List<string>();
//bandas.Add("RBD");
//bandas.Add("Calypso");
//bandas.Add("The Frey");
//foreach (string banda in bandas)
//{
//    Console.WriteLine(banda);
//}

/////////////////////////////////////////////////////////////////////////////////////
//List<int> numeros = new List<int> { 1, 2, 3, 4, 5 };
//int soma = 0;
//foreach (int numero in numeros)
//{
//    soma += numero;
//}
//Console.WriteLine(soma);

/////////////////////////////////////////////////////////////////////////////////////
//List<int> numeros = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16 };
//int soma = 0;
//for (int i = 0; i <= numeros.Count; i++)
//{
//    if (i % 2 == 0)
//    {
//        soma += i;
//    }
//}
//Console.WriteLine(soma);

//soma = 0;
//foreach (int numero in numeros)
//{
//    if (numero % 2 == 0)
//    {
//        soma += numero;
//    }
//}
//Console.WriteLine(soma);

/////////////////////////////////////////////////////////////////////////////////////
// desafio aula 4
//Dictionary<string, List<int>> notasAluno = new Dictionary<string, List<int>>();
//notasAluno.Add("Victor", new List<int> { 10, 9, 9, 8, 10 });
//notasAluno["Victor"].Add(10);

//double soma = 0;
//foreach (int nota in notasAluno["Victor"])
//{
//    soma += nota;
//}
//double media = soma / notasAluno["Victor"].Count;
//Console.WriteLine(media);

/////////////////////////////////////////////////////////////////////////////////////
//Dictionary<string, int> produtos = new Dictionary<string, int>();
//produtos.Add("Notebook", 200);
//produtos.Add("Celular", 750);
//produtos.Add("Tablet", 400);

//produtos["Notebook"] += 100;

//Console.WriteLine("Estoque dos produtos:");
//foreach (KeyValuePair<string, int> item in produtos)
//{
//    Console.WriteLine($"{item.Key}: {item.Value}");
//}

/////////////////////////////////////////////////////////////////////////////////////
//Dictionary<string, string> quiz = new Dictionary<string, string>();
//quiz.Add("Qual a linguagem de programação mais usada no mundo?", "JavaScript");
//quiz.Add("Qual o nome do presidente do Brasil?", "Lula");
//quiz.Add("Quem é o inventor da pilha elétrica?", "Alessandro Volta");
//quiz.Add("Qual o maior planeta do sistema solar?", "Júpiter");
//quiz.Add("Qual o nome do fundador da Microsoft?", "Bill Gates");

/////////////////////////////////////////////////////////////////////////////////////
//Dictionary<string, string> usuarios = new Dictionary<string, string>();
//Console.Write("Digite quantos usuários serão registrados: ");
//string numeroDeUsuarios = Console.ReadLine()!;
//int nUsuarios = int.Parse(numeroDeUsuarios);

//for (int i = 0; i < nUsuarios; i++)
//{
//    Console.Write("Digite seu nome de usuário: ");
//    string nome = Console.ReadLine()!;
//    Console.Write("Digite sua senha: ");
//    string senha = Console.ReadLine()!;

//    usuarios.Add(nome, senha);
//    Console.WriteLine("Usuário registrado com sucesso!\n");
//}

//Console.WriteLine("Contas:");
//foreach (KeyValuePair<string, string> contas in usuarios)
//{
//    Console.WriteLine($"Usuário: {contas.Key} - Senha: {contas.Value}");
//}

/////////////////////////////////////////////////////////////////////////////////////
Dictionary<string, List<int>> vendasCarros = new Dictionary<string, List<int>> {
    { "Bugatti Veyron", new List<int> { 10, 15, 12, 8, 5 } },
    { "Koenigsegg Agera RS", new List<int> { 2, 3, 5, 6, 7 } },
    { "Lamborghini Aventador", new List<int> { 20, 18, 22, 24, 16 } },
    { "Pagani Huayra", new List<int> { 4, 5, 6, 5, 4 } },
    { "Ferrari LaFerrari", new List<int> { 7, 6, 5, 8, 10 } }
};

Console.WriteLine("Média de vendas dos carros por ano:");
double somaVendas = 0;
foreach (KeyValuePair<string, List<int>> carro in vendasCarros)
{
    foreach (int vendas in vendasCarros[carro.Key])
    {
        somaVendas += vendas;
    }
    double media = somaVendas / vendasCarros[carro.Key].Count;
    Console.WriteLine($"{carro.Key}: {media}");
    somaVendas = 0;
}
