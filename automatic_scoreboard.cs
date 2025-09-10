using System;

class Program {
  public static void Main (string[] args) {
    int gcam, gcru, vitoriasgalo = 0, vitoriascruzeiro = 0, empate = 0, opcao = 1;
    int QuantidadeDeJogos = 0;

    
  while(opcao == 1) {
    QuantidadeDeJogos++;
    Console.WriteLine ("Digite o número de gols marcados pelo Atlético Mineiro:");
    gcam = int.Parse(Console.ReadLine());
    
    Console.WriteLine ("Digite o número de gols marcados pelo Cruzeiro:");
    gcru = int.Parse(Console.ReadLine());

    if (gcam > gcru) {
    Console.WriteLine("Atético Mineiro foi o vencedor!");
    vitoriasgalo++;
    }

    if (gcru > gcam) {
    Console.WriteLine("Cruzeiro foi o vencedor!");
    vitoriascruzeiro++;
    }

    if (gcru == gcam) {
    Console.WriteLine("A partida terminou em empate!");
    empate++;
    }

    
    Console.WriteLine("Novo DUELO 1.Sim 2.Não?");
    opcao = int.Parse(Console.ReadLine());

    
  
  } //FINISH WHILE
    
    Console.WriteLine($"Quantidade de Jogos: {QuantidadeDeJogos}");

    Console.WriteLine($"Número de vitórias do Atlético: {vitoriasgalo}");

    Console.WriteLine($"Número de vitórias do Cruzeiro: {vitoriascruzeiro}");

    Console.WriteLine($"O número de Empates: {empate}");

    if(vitoriasgalo > vitoriascruzeiro){
      Console.WriteLine("GALO GANHOU MAIS");
      
    } else if(vitoriascruzeiro > vitoriasgalo){
      Console.WriteLine("CRUZEIRO GANHOU MAIS");
      
    } else {
      Console.WriteLine("EMPATE");

    }
    }
  
  }
