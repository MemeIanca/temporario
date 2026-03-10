// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");

// //texto ------- STRING
// string nome = "melissa";
// // Console.WriteLine(nome);

// nome ="samuel";
// // Console.WriteLine(nome);

// // Console.WriteLine("Olá " + nome);
// // Console.WriteLine($"Olá {nome}");

// nome = "     samuel    ";
// Console.WriteLine($"Olá {nome}");

// string nomeTratado = nome.Trim();
// // Console.WriteLine($"Olá {nomeTratado}");

// // Console.WriteLine(nome.Length);
// // Console.WriteLine(nomeTratado.Length);
// string frase = "Bom dia, bem vindos ao SENAI";
// string farseModificada = frase.Replace("m dia", "a noite");
// // Console.WriteLine(farseModificada);

// // Console.WriteLine(farseModificada.Contains("dia"));

// using System.Diagnostics;

// bool palavraEncontrada = farseModificada.Contains("noite");
// bool palavraEncontrada = farseModificada.StartsWith("noite");
// bool palavraEncontrada = farseModificada.EndsWith("noite");
// Console.WriteLine(palavraEncontrada);

// Console.WriteLine($"Digite um numero: ");
// string? numero = Console.ReadLine();
// Console.WriteLine(numero); 

//Peça o nome e mostre uma mensagem de boas-vindas.
// Console.WriteLine($"Digite um nome: ");
// string? nome = Console.ReadLine();
// Console.WriteLine($"boas-vindas {nome}"); 


// ------------------------------ NUMERICOS
// string idade = "20"; - texto e aspas
// int idade = 20;
// double altura = 1.70; 
// float temperatura = 25.1f;
// int x = 10;
// int y = 5;

// Console.WriteLine(x + y);  // soma
// Console.WriteLine(x - y);  // subtracao
// Console.WriteLine(x * y);  // multiplicacao
// Console.WriteLine(x / y);  // divisao inteira
// Console.WriteLine(x % y);  // resto divisao

// Console.WriteLine(Math.Pow(10, 5)); // potencia
// Console.WriteLine(Math.Sqrt(25)); // raiz quadrada
// Console.WriteLine(Math.Round(3.6)); // arredondar
// Console.WriteLine(Math.Max(3,15));  // valor maximo   
// Console.WriteLine(Math.Min(3,15));  // valor minimo

// Console.WriteLine($"Digite um numero ");
// string numero = Console.ReadLine();
// // int numeroConvertido = int.Parse(numero); // converter para inteiro

// int.TryParse(numero, out int numeroConvertido); // tentar converter
// Console.WriteLine($"o resultado da multilicacao é {numeroConvertido * 2}");

// bool maiorIdade = true;
// bool maiorIdade = false;


// Console.WriteLine($"Digite sua idade:");
// // string idadeDigitada = int.Parse(Console.ReadLine());
// // int idadeNumero = int.Parse(idadeDigitada);

// int idade = int.Parse(Console.ReadLine());

//SE IDADE > 18
//MOSTRAR "MAIOR DE IDADE"
// SE NAO
//MOSTRO "MENOR DE IDADE"

// if (idade >= 18)
// {
//     Console.WriteLine($"Maior de idade");
// }else
// {
//     Console.WriteLine($"Menor de idade");
// }


// Peça uma nota e informe se está aprovado (>=7).

// Console.WriteLine($"Digite sua nota:");
// int nota = int.Parse(Console.ReadLine());


// if (nota >= 7)
// {
//     Console.WriteLine($"aprovado");
// }else
// {
//     Console.WriteLine($"reprovado");
// } // MINHA RESPOSTA CORRETA


// Peça uma nota e informe se está aprovado (>=7), em recuperação (>=5) ou reporvado

// Console.WriteLine($"Informe sua nota:");
// int nota = int.Parse(Console.ReadLine());

// if (nota >= 7)
// {
//     Console.WriteLine($"Aprovado");

// }
// else if (nota >= 5) 
// {
//     Console.WriteLine($"reprovado");
// }
// else
// {
//     Console.WriteLine($"recuperação");

// } // resposta certa

//PROFESSOR

// Console.WriteLine($"selecione um prato:");
// string prato = Console.ReadLine();

// switch (prato) // somente igualdade == estrutura de comparação
// {
//     case "coca": 
//     case "arroz":
//         Console.WriteLine($"O valor é R$10,00");
//         break;

//     case "macarrão":
//         Console.WriteLine($"O valor é R$18,00");
//         break;

//     default:
//            Console.WriteLine($"Não temos essa opção");
//         break;
// }

//Peça um numero de 1 a 7 e mostre o dia da semana

// Console.WriteLine($"Digite um numero: ");
// string dia = Console.ReadLine();

// switch (dia)
// {
//     case "1":
//     Console.WriteLine($"domingo");
//     break;

//     case "2":
//     Console.WriteLine($"segunda");
//     break;

//     case "3":
//     Console.WriteLine($"terça");
//     break;

//     case "4":
//     Console.WriteLine($"quarta");
//     break;

//     case "5":
//     Console.WriteLine($"quinta");
//     break;

//     case "6":
//     Console.WriteLine($"sexta");
//     break;

//     case "7":
//     Console.WriteLine($"sábado");
//     break;
// }  
// resposta certa



// Console.WriteLine(DateTime.Now);
// DateTime agora = DateTime.Now;
// Console.WriteLine(agora.ToShortDateString()); converte um objeto DateTime em uma string
// Console.WriteLine($"hoje é {agora.Day}");



// escrever no console "hoje é dia DD de MMMMMMM de AAAAAA" - diasdasemana
// e faltam DDD dias para terminar o ano.


// using System.Diagnostics.CodeAnalysis;

// Console.WriteLine(DateTime.Now);
// DateTime agora = DateTime.Now;
// Console.WriteLine(agora.ToShortDateString());
// Console.WriteLine($"hoje é {agora.Day}");
// // Console.WriteLine(agora.Month);
// // Console.WriteLine($"hoje é {agora.AddMonths}");
// DateTime hoje = DateTime.Now;
// DateTime fimDoAno = new DateTime(hoje.Year, 12, 31);
// int diasqueRestam = (fimDoAno - hoje).Days;

// int mesNumero = 2; // exemplo: fevereiro
// string mesNome;

//  switch (mesNumero) {
//         case 1:  mesNome = "Janeiro"; 
//         break;

//         case 2:  mesNome = "Fevereiro"; 
//         break;

//         case 3:  mesNome = "Março"; 
//         break;

//         default: mesNome = "Mês inválido"; 
//         break;
//     }

// int diaNumero = 3; // exemplo: quarta-feira
// string dia;
//     switch (diaNumero)
// {
//     case 1: dia = "segunda-feira";
//     break;

//     case 2: dia = "terça-feira";
//     break;

//     case 3: dia = "quarta-feira";
//     break;

//     case 4: dia = "quinta-feira";
//     break;

//     case 5: dia = "sexta-feira";
//     break;

//     case 6: dia = "sabado";
//     break;

//     case 7: dia = "domingo";
//     break;

//     default: dia = "Dia inválido"; 
//         break;
// }


// Console.WriteLine($"hoje é {hoje.Day} de {mesNome} de {hoje.Year}, é {dia} e faltam {diasqueRestam} dias para terminar o ano.");
// Resposta certa

// Professor

// int numero = 10;
// Console.WriteLine($"{numero.tostring("C")}");

// Console.WriteLine($"{agora.tostring("dddd")}");



// -------------- array
// string nome1;
// string nome2;
// string nome3;
// string nome4;
// string nome5;
// string nome6;
// string nome7;

// // 0 1 2 3 4 5 6
// string[] nomes = new string[7];
// nomes[0] = "odirlei";
// nomes[5] = "samuel";

// Console.WriteLine($"{nomes[5]}");

// bool[] seila = new bool[10];
// // int[] valores = new int[5];
// int[] valores = {5, 8, 6, 0, 7};
// Console.WriteLine($"{valores[4]}");


// ----- ESTRUTURAS DE REPETIÇÃO
// FOR => REPETE UM NUMERO ESPECIFICO DE VEZES
// for (int i = 0; i < 10; i++)
// {
//      Console.WriteLine($"{i}");
// }

// int i = 0;
// if (i < 10)
// {
//     Console.WriteLine($"Odirlei");
//     i = i + 1; // i++
// }


// string[] nomes = new string[7];
// nomes[0] = "odirlei";
// nomes[5] = "samuel";
// for (int i = 0; i < nomes.Length; i++)
// {
//     Console.WriteLine($"{nomes[i]}");
// }

// 1 x 1 = 1
// 1 x 2 = 2
// 1 x 3 = 3
// for (int i = 1; i <= 500; i=i+50)
// {
//     Console.WriteLine($"1 x {i} = {1 * i}");

// }

//Peça 5 nomes e armazene em um array


// string[] nomesLista = new string[5];

// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"Digite o {i + 1}º nome: ");
//     nomesLista[i] = Console.ReadLine();

// }

// Console.WriteLine($"Os nomes digitados são: "); // Professor


// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"{nomesLista[i]}");

// }

// resposta corretaa

// string[] nomesLista = new string[5]; // obrigatorio adicionar - tamanho fixo

// List<string> nomes = new List<string>();  // tamanho flexivel
// nomes.Add("odirlei");
// nomes.Add("samuel");
// nomes.Add("mel");

// Console.WriteLine($"Nomes digitados");
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome);

// }

// nomes.Remove("samuel");
// // nomes.RemoveAt(1); // remove a posição
// // nomes.RemoveRange(4, 10); // vai remover todos que estiverem na faixa

// Console.WriteLine($"Lista editada");
// foreach (string nome in nomes)
// {
//     Console.WriteLine(nome);

// }

//Peça 5 nomes e armazene em uma lista

// List<string> nomes = new List<string>();

// for (int i = 0; i < 5; i++)
// {
//     Console.WriteLine($"Digite o {i + 1}º nome: ");
//     nomes.Add(Console.ReadLine());
// }

// Console.WriteLine($"Nomes digitados:");

// foreach (string nome in nomes)
// {

//     Console.WriteLine(nome);

// }

// reposta corretaaa

// List<string> nomes = new List<string>();
// nomes.Add("odirlei");
// nomes.Add("samuel");
// nomes.Add("mel");

// // Console.WriteLine(nomes.Count);  // quantidade de itens
// Console.WriteLine(nomes.Find(x => x == "samuel"));  // x - representa cada Item da lista


// List<int> numeros = new List<int> {10, 15, 20, 25, 30};
// List<int> numerosFiltrados = numeros.FindAll(cadaItem => cadaItem > 15);

// foreach (int n in numerosFiltrados)
// {
//     Console.WriteLine($"{n}");

// }

// string caracterDigitado = "a";

// while (caracterDigitado != "0")
// {
//     Console.WriteLine($"Digite um Caracter: ");
//     caracterDigitado = Console.ReadLine();
// }

// Console.WriteLine($"Digitou 0");

// do
// {
//     Console.WriteLine($"Digite um Caracter: ");
//     caracterDigitado = Console.ReadLine();

// } while (caracterDigitado != "0");
// Console.WriteLine($"Digitou 0");

// Solicite uma senha e continue solicitando até que acerte a senha - senha:1234.

string senhaDigitada = "a";

while (senhaDigitada != "1234")
{
    Console.WriteLine($"Digite uma senha: ");
    senhaDigitada = Console.ReadLine();
    if (senhaDigitada != "1234")
    {
        Console.WriteLine($"Senha incorreta");

    }
}
Console.WriteLine($"Senha correta");

