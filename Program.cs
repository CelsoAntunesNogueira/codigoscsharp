using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Nodes;

int opcao;

do
{
    Console.WriteLine("\n=== MENU PRINCIPAL ===");
    Console.WriteLine("[1] Calculadora");
    Console.WriteLine("[2] Lista de Compras");
    Console.WriteLine("[3] Números Primos");
    Console.WriteLine("[4] Advinhador de números");
    Console.WriteLine("[5] Gerador de CPF");
    Console.WriteLine("[6] Tabuada");
    Console.WriteLine("[7] Jogo da Forca");
    Console.WriteLine("[8] Mini RPG");
    Console.WriteLine("[9] Sair");
    Console.Write("Escolha uma opção: ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            ExecutarCalculadora();
            break;
        case 2:
            ExecutarListaCompras();
            break;
        case 3:
            ExecutarNumerosPrimos();
            break;
        case 4:
            ExecutarAdvinhador();
            break;
        case 5:
            ExecutarGeradorCPF();
            break;
        case 6:
            ExecutarTabuada();
            break;
        case 7:
            ExecutarForca();
            break;
        case 8:
            ExecutarRPG();
            break;
        case 9:
            Console.WriteLine("Até logo!");
            break;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}
while (opcao != 10);

void ExecutarCalculadora()
{
    Console.Write("Digite um número: ");
    double num1 = Convert.ToDouble(Console.ReadLine());

    Console.Write("Digite outro número: ");
    double num2 = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Escolha a Operação: \n ADIÇÃO \n SUBTRAÇÃO \n MULTIPLICAÇÃO \n DIVISÃO");
    char opcaoCalc = Convert.ToChar(Console.ReadLine());

    double resultado = 0;

    switch (opcaoCalc)
    {
        case '1':
            resultado = num1 + num2;
            Console.WriteLine($"Resultado: {resultado}");
            break;
        case '2':
            resultado = num1 - num2;
            Console.WriteLine($"Resultado: {resultado}");
            break;
        case '3':
            resultado = num1 * num2;
            Console.WriteLine($"Resultado: {resultado}");
            break;
        case '4':
            if (num2 == 0)
                Console.WriteLine("Erro! Não se divide por 0");
            else
            {
                resultado = num1 / num2;
                Console.WriteLine($"Resultado: {resultado}");
            }
            break;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}

void ExecutarListaCompras()

{
    List<string> tarefas = new List<string>();
    int lista;

    do
    {
        Console.WriteLine("\n==LISTA DO MERCADO==");
        Console.WriteLine("[1] Adicionar");
        Console.WriteLine("[2] Mostrar a lista");
        Console.WriteLine("[3] Remover");
        Console.WriteLine("[4] Alterar");
        Console.WriteLine("[5] Marcar como concluída");
        Console.WriteLine("[6] Sair");
        Console.Write("Escolha uma opção: ");
        lista = int.Parse(Console.ReadLine());

        switch (lista)
        {
            case 1:
                Console.Write("Digite o item que precisa ser comprado: ");
                tarefas.Add(Console.ReadLine());
                Console.WriteLine("Item adicionado");
                break;
            case 2:
                Console.WriteLine("\nSua Lista de compras");
                if (tarefas.Count == 0)
                    Console.WriteLine("Lista vazia");
                else
                    for (int i = 0; i < tarefas.Count; i++)
                        Console.WriteLine($"{i + 1}. {tarefas[i]}");
                break;
            case 3:
                Console.Write("Digite o número do item para ser removido: \n");
                for (int i = 0; i < tarefas.Count; i++)
                        Console.WriteLine($"{i + 1}. {tarefas[i]}");
                if (int.TryParse(Console.ReadLine(), out int remover) && remover > 0 && remover <= tarefas.Count)
                {
                    tarefas.RemoveAt(remover - 1);
                    Console.WriteLine("Item removido!");
                }
                break;
            case 4:
                Console.Write("Digite o número do item que deseja alterar: \n");
                for (int i = 0; i < tarefas.Count; i++)
                        Console.WriteLine($"{i + 1}. {tarefas[i]}");
                if (int.TryParse(Console.ReadLine(), out int alterar) && alterar > 0 && alterar <= tarefas.Count)
                {
                    Console.Write("Digite o novo item: ");
                    tarefas[alterar - 1] = Console.ReadLine();
                    Console.WriteLine("Item alterado");
                }
                break;
            case 5:
                Console.Write("Digite o número do item para marcar como concluído: ");
                if (int.TryParse(Console.ReadLine(), out int marcar) && marcar > 0 && marcar <= tarefas.Count)
                {
                    string item = tarefas[marcar - 1];
                    if (!item.StartsWith("~~"))
                        tarefas[marcar - 1] = $"{item} [CONCLUÍDO]";
                    else
                        tarefas[marcar - 1] = item.Substring(2, item.Length - 4);
                    Console.WriteLine("Item atualizado!");
                }
                break;
            case 6:
                Console.WriteLine("Voltando ao menu principal...");
                break;
            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
    while (lista != 6);


}

void ExecutarNumerosPrimos()
{
    int menuPrimos;

    do
    {
        Console.WriteLine("[1] Listar primos:");
        Console.WriteLine("[2] Verificar se um número é primo");
        Console.WriteLine("[3] Voltar ao menu principal");
        Console.Write("Escolha uma opção: ");
        menuPrimos = int.Parse(Console.ReadLine());

        switch (menuPrimos)
        {
            case 1:
                Console.Write("Digite até qual número deseja listar os primos: ");
                int limite = int.Parse(Console.ReadLine());

                List<int> primos = new List<int>();
                for (int i =2;i<= limite; i++)
                {
                    if (EhPrimo(i))
                        primos.Add(i);
                }
                if (primos.Count == 0)
                    Console.WriteLine("Nenhum número primo encontrado.");
                else
                {
                    Console.WriteLine($"\nNúmeros primos de 1 até {limite}:");
                    Console.WriteLine(string.Join(", ", primos));
                    Console.WriteLine($"Total: {primos.Count} números primos");
                }
                break;
            
            case 2:
                Console.Write("Digite um número para verificar se é primo: ");
                int numero = int.Parse(Console.ReadLine());

                if (numero < 2)
                    Console.WriteLine($"{numero} Não é um número primo.");
                else if (EhPrimo(numero))
                    Console.WriteLine($"{numero} É um número primo!");
                else
                    Console.WriteLine($"{numero} NÃO é um primo.");
                break;
            
            case 3:
                Console.WriteLine("Voltando ao menu principal...");
                break;
            
            default:
                Console.WriteLine("Opção inválida!");
                break;
        }
    }
    while (menuPrimos != 3);

    bool EhPrimo(int n)
{
    if (n <2) return false;
    for (int i = 2; i <= Math.Sqrt(n); i ++)
    {
        if (n % i == 0)
            return false;
    }
    return true;
}
}

void ExecutarAdvinhador()
{
    Random random = new Random();
    int numerosecreto = random.Next(0,21);
    int tentativa;
    int totalTentativas = 0;

    Console.WriteLine("Tente advinhar o número que escolhi entre 0 e 20:");

    do
    {
        Console.Write("Digite seu palpite: ");
        tentativa = int.Parse(Console.ReadLine());
        totalTentativas++;

        if (tentativa < numerosecreto)
            Console.WriteLine("Muito baixo! Tente um númmero maior");
        else if (tentativa > numerosecreto)
            Console.WriteLine("Muito alto! Tente um número baixo");
        else
        {
            Console.WriteLine($"Acertou em {totalTentativas} tentativas(s)! ");

            if (totalTentativas == 1)
                Console.WriteLine("acertou em um único palpite?! AÕ AÕ AÔ você comeu o cu do advinhão!!");
            
        }
    }
    while(tentativa != numerosecreto);
}

void ExecutarGeradorCPF()
{
    Console.WriteLine("===GERADOR DE CPF===");

    Random random1 = new Random();
    int[] digitos = new int[11];

    for (int i = 0; i < 9; i++)
    
        digitos[i] = random1.Next(0,10);

    int soma1 = 0;
    for (int i = 0; i < 9; i++)
        soma1 += digitos[i] * (10 - i);

    int resto1 = soma1 % 11;
    digitos[9] = resto1 < 2 ? 0 : 11 - resto1;

    int soma2 = 0;
    for (int i = 0; i < 10; i++)
        soma2 += digitos[i] * (11 - i);
    
    int resto2 = soma2 % 11;
    digitos[10] = resto2 < 2 ? 0 : 11 - resto2;

    string cpf = $"{digitos[0]}{digitos[1]}{digitos[2]}." +
                 $"{digitos[3]}{digitos[4]}{digitos[5]}." +
                 $"{digitos[6]}{digitos[7]}{digitos[8]}-" +
                 $"{digitos[9]}{digitos[10]}";

    Console.WriteLine($"CPF gerado: {cpf}");
    
}

void ExecutarTabuada()
{
    Console.WriteLine("Digite o número que deseja ver a tabuada: ");
    int numero = int.Parse(Console.ReadLine());

    Console.WriteLine($"\nTabuada do {numero}");
    Console.WriteLine("_________________________________");

    for (int i = 1;i <= 10; i++)
        Console.WriteLine($"{numero} x {i} = {numero * i}");
}

void ExecutarForca()
{
    int menuForca;

    do{

    Console.WriteLine("\n=== JOGO DA FORCA ===");
    Console.WriteLine("[1] Animais");
    Console.WriteLine("[2] Países");
    Console.WriteLine("[3] Objetos");
    Console.WriteLine("[4] Voltar ao menu principal");
    Console.WriteLine("Escolha uma categoria: ");
    menuForca = int.Parse(Console.ReadLine());

    if (menuForca >= 1 && menuForca <= 3)
    {
        List<string> palavras = new List<string>();

        switch (menuForca)
        {
            case 1:
                palavras = new List<string>
                {
                    "cachorro", "gato", "elefante", "girafa", "leao",
                            "tigre", "urso", "lobo", "raposa", "coelho",
                            "cavalo", "vaca", "porco", "galinha", "pato",
                            "aguia", "papagaio", "tucan", "pinguim", "flamingo",
                            "golfinho", "baleia", "tubarao", "polvo", "caranguejo",
                            "crocodilo", "jabuti", "camaleao", "iguana", "cobra",
                            "sapo", "perereca", "axolote", "ornitorrinco", "canguru",
                            "koala", "pandas", "rinoceronte", "hipopotamo", "zebra",
                            "antilope", "bisao", "camelo", "lhama", "alpaca",
                            "gorila", "chimpanze", "macaco", "morcego", "tamanduá"
                };
                break;

            case 2:
                palavras = new List<string>
                {
                    "brasil", "argentina", "chile", "peru", "colombia",
                            "venezuela", "uruguai", "paraguai", "bolivia", "equador",
                            "portugal", "espanha", "franca", "italia", "alemanha",
                            "inglaterra", "holanda", "belgica", "suica", "austria",
                            "russia", "polonia", "suecia", "noruega", "dinamarca",
                            "finlandia", "grecia", "turquia", "egito", "marrocos",
                            "nigeria", "kenya", "africa", "angola", "mocambique",
                            "china", "japao", "coreia", "india", "tailandia",
                            "indonesia", "australia", "canada", "mexico", "cuba",
                            "jamaica", "haiti", "islândia", "irlanda", "croacia"
                };
                break;

            case 3:
                palavras = new List<string>
                {
                    "computador", "teclado", "mouse", "monitor", "impressora",
                            "telefone", "celular", "televisao", "controle", "geladeira",
                            "microondas", "fogao", "panela", "frigideira", "faca",
                            "garfo", "colher", "prato", "copo", "garrafa",
                            "cadeira", "mesa", "sofa", "cama", "travesseiro",
                            "cobertor", "lampada", "ventilador", "ar-condicionado", "chuveiro",
                            "espelho", "toalha", "sabonete", "shampoo", "escova",
                            "mochila", "mala", "carteira", "chave", "oculos",
                            "relogio", "caneta", "caderno", "livro", "tesoura",
                            "regua", "borracha", "grampeador", "calculadora", "agenda"
                };
                break;

        }
        Random randomForca = new Random();
        string palavraSecreta = palavras [ randomForca.Next(0, palavras.Count)];
        char[] letrasReveladas = new char[palavraSecreta.Length];
        List<char> letrasErradas = new List<char>();
        List<char> letrasTentadas = new List<char>();
        int erros = 0;

        for (int i = 0; i < palavraSecreta.Length; i++)
            letrasReveladas[i] = '_';

        while (erros < 6 && new string(letrasReveladas) != palavraSecreta)
        {
            DesenharForca(erros);

            Console.WriteLine("Palavras: ");
            for (int i =0; i < letrasReveladas.Length; i++)
                Console.Write(letrasReveladas[i] + " ");

            Console.WriteLine();

            if (letrasErradas.Count > 0)
                Console.WriteLine($"Letras erradas: {string.Join(",",letrasErradas)}");

            Console.Write("\nDigite uma letra: ");
            char letra = Console.ReadLine().ToLower()[0];

            if (letrasTentadas.Contains(letra))
            {
                Console.WriteLine("Você já tentou essa letra");
                continue;
            }

            letrasTentadas.Add(letra);

            if (palavraSecreta.Contains(letra))
            {
                for (int i = 0; i < palavraSecreta.Length; i++)
                    if (palavraSecreta[i] == letra)
                        letrasReveladas[i] = letra;
                    Console.WriteLine(" Acertou! "); 
            }
            else
            {
                letrasErradas.Add(letra);
                erros++;
                Console.WriteLine($"Errou! {6 - erros} tentativas restantes.");
            
            }
        }
        DesenharForca(erros);

        if(new string(letrasReveladas) == palavraSecreta)
        {
            Console.WriteLine($"Parabéns!Você acertou a palvras:  {palavraSecreta.ToUpper()}");
        }
        else
        {
            Console.Write("Palavra: ");
            for (int i = 0;i <letrasReveladas.Length; i++)
                Console.Write(letrasReveladas[i] + " ");
            Console.WriteLine($"Game Over! Vascoooooooo a palavra era: {palavraSecreta.ToUpper()}");
        }
     }
     else if (menuForca != 4)
    {
        Console.WriteLine("Opção inválida");
    }
    }
    while (menuForca != 4);
    void DesenharForca(int erros)
{
    Console.WriteLine("\n  ┌───┐");
    Console.WriteLine("  |  " + (erros >= 1 ? " 0" : " "));
    Console.WriteLine("  |  " + (erros >= 3 ? (erros >= 4 ? "\\|/" : "\\|") : (erros >= 2 ? " |" : " ")));
    Console.WriteLine("  |  " + (erros >= 5 ? (erros >= 6 ? "/ \\" : "/") : " "));
    Console.WriteLine("  |");
    Console.WriteLine("──┴──\n");
}

}

void ExecutarRPG()
{
        Console.WriteLine("\n╔══════════════════════════╗");
        Console.WriteLine("║       MINI RPG ⚔️         ║");
        Console.WriteLine("╚══════════════════════════╝");
    

    List<Heroi> squad = new List<Heroi>();

    Console.WriteLine("\nMonte seu squad de até 4 heróis");
    Console.WriteLine("Classes disponíveis:");
    Console.WriteLine("[1] Guerreiro  | HP: 120 | ATK: 20 | DEF: 15 | Habilidade: Golpe Brutal");
    Console.WriteLine("[2] Arqueiro   | HP: 80  | ATK: 28 | DEF: 05 | Habilidade: Chuva de Flechas");
    Console.WriteLine("[3] Mago       | HP: 70  | ATK: 29 | DEF: 08 | Habilidade: Bola de Fogo");
    Console.WriteLine("[4] Druida     | HP: 80  | ATK: 20 | DEF: 10 | Habilidade: Virar Fera");
    Console.WriteLine("[5] Paladino   | HP: 100 | ATK: 15 | DEF: 20 | Habilidade: Cura Divina");
    Console.WriteLine("[6] Bardo      | HP: 75  | ATK: 20 | DEF: 05 | Habilidade: Sinfonia");

    for (int i = 1; i <= 4; i++)
    {
        Console.WriteLine($"\n Herói {i} (ou 0 para parar)");
        Console.WriteLine("Escolha a classe: ");
        int classeEscolhida = int.Parse(Console.ReadLine());

        if (classeEscolhida == 0 && squad.Count >= 1) break;
        if (classeEscolhida < 1 || classeEscolhida > 6)
        {
            Console.WriteLine("Classe inválida");
            i--;
            continue;
        }

        Console.WriteLine("Digite o nome do herói: ");
        string nome = Console.ReadLine();

        Heroi heroi = classeEscolhida switch
        {
            1 => new Heroi(nome,"Guerreiro", 120,20,15),
            2 => new Heroi(nome,"arqueiro", 80,28,05),
            3 => new Heroi(nome,"Mago",70,29,08),
            4 => new Heroi(nome,"Druida",80,20,10),
            5 => new Heroi(nome,"Paladino",100,15,20),
            6 => new Heroi(nome,"Bardo",75,20,05),
            _ => null
        };

        squad.Add(heroi);
        Console.WriteLine($"{nome} o {heroi.Classe} entrou no squad!");
    }
    
    Console.WriteLine("\n==Seu Squad==");
    foreach (var h in squad)
        Console.WriteLine($"{h.Nome} | {h.Classe} | HP: {h.HP} | ATK: {h.Ataque} | DEF: {h.Defesa}");
    
    Console.WriteLine("\nPressione Enter para começar a aventura..");
    Console.ReadLine();

    List<Inimigo> inimigos = new List<Inimigo>
    {
        new Inimigo("Devorador de Homens" ,      200,35,15),
        new Inimigo("Shaolin matador de Porco" , 200, 40,05)
    };

    bool squadVivo = ExecutarBatalha(squad, inimigos, "Batalha na Ponte!");
    if (!squadVivo)
    {
        Console.WriteLine("\n Geral foi de Vasco ...Game Over ");
        return;
    }

    // Recupera 30% do HP apos a batalha
    Console.WriteLine("\n O squad descansa e encontram varios biscoitos duvidosos,mas a fome fala mais alto ,recuperando 30% do HP");
    foreach (var h in squad) 
        if(h.EstaVivo())
        {
            
            int cura = (int)(h.HPMax * 0.3);
            h.HP = Math.Min(h.HPMax, h.HP + cura);
            Console.WriteLine($" {h.Nome} recuperou {cura} HP → HP atual :{h.HP}");
        }

    Console.WriteLine("\nPressione Enter para enfrentar o Boss..");
    Console.ReadLine();

    foreach( var h in squad)
    {
        h.UltimaRodada = -3;
        h.EstaTransformado = false;
    }
    List<Inimigo> boss = new List<Inimigo>
    {
        new Inimigo("Colosso de PitStop" , 400 , 36 ,15 , true)
    };

    squadVivo = ExecutarBatalha ( squad, boss, "A fome de vocês desperta o Colosso do PitStop ");
    if (!squadVivo)
        Console.WriteLine("\n A fome de vocês o fizeram ser derrotados -Game Over!! O Gigante da Colina te espera no CT");
    else
    {
        Console.WriteLine("\n╔══════════════════════════════╗");
        Console.WriteLine("║ VITÓRIA! Aventura concluída! ║");
        Console.WriteLine("╚══════════════════════════════╝");
        Console.WriteLine("\nSobreviventes:");
        foreach ( var h in squad)
            if (h.EstaVivo())
                Console.WriteLine($" {h.Nome} o {h.Classe} - HP restantes: {h.HP}");
    }

    // -- Lógica da Batalha
    bool ExecutarBatalha(List<Heroi> squad, List<Inimigo> inimigos, string titulo)
    {
        Random rng = new Random();

        Console.WriteLine($"\n{'=',1}{'=',1}{'=',1} {titulo} {'=',1}{'=',1}{'=',1}");
        foreach ( var i in inimigos)
            Console.WriteLine($" {i.Nome} | HP: {i.HP} | ATK: {i.Ataque} | DEF: {i.Defesa}");

        int rodada = 1;

        while (squad.Any(h => h.EstaVivo()) && inimigos.Any(i => i.EstaVivo()))
        {
            Console.WriteLine($"\n -Rodada {rodada} -");
            foreach(var heroi in squad)
                heroi.VerificarTransformacao(rodada);

            //Turno dos herois
            foreach ( var heroi in squad)
            {
                if (!heroi.EstaVivo()) continue;

                var alvo = inimigos.FirstOrDefault(i => i.EstaVivo());
                if (alvo == null) break;

                string acao;
                do{

                    Console.WriteLine($"\n Vez do {heroi.Nome} ({heroi.Classe}) | HP: {heroi.HP}");
                    Console.WriteLine("[1] Atacar");

                    if (heroi.HabilidadeDisponivel(rodada))
                        Console.WriteLine("[2] Habilidade Especial");
                    else
                    {
                        int falta = 3 - (rodada - heroi.UltimaRodada);
                        Console.WriteLine($"[2] Habilidade Especial (bloqueada por {falta} radada(s))");
                    }

                    Console.WriteLine("Ação: ");
                    acao = Console.ReadLine();
                    
                    if( acao == "1")
                    {
                        int dano = Math.Max(1,heroi.Ataque - alvo.Defesa);
                        alvo.ReceberDano(dano);
                        Console.WriteLine($"{heroi.Nome} atacou {alvo.Nome} causando {dano} de dano! HP restante {alvo.HP}");
                    }

                    else if ( acao == "2") 
                    {
                        if (heroi.HabilidadeDisponivel(rodada))
                            heroi.UsarHabilidade(alvo,squad,rodada);
                        else
                        {
                        int falta = 3 - (rodada - heroi.UltimaRodada);
                        Console.WriteLine($"Habilidade em cooldown! Disponivel em {falta} rodada(s)");  
                        }
                    }
                    else
                        Console.WriteLine("Oção inválida");

                }  while(acao != "1" && acao != "2");

                if (!alvo.EstaVivo())
                    Console.WriteLine($" {alvo.Nome} foi derrotado!"); 
            }

            //Turno dos inimigos
            foreach ( var inimigo in inimigos)
            {
                if (!inimigo.EstaVivo()) continue;

                if (inimigo.Paralisado)
                {
                    Console.WriteLine($"\n{inimigo.Nome} está paralisado!");
                    inimigo.TickParalisia();
                }

                var alvos = squad.Where(h => h.EstaVivo()).ToList();
                if (!alvos.Any()) break;

                var alvoHeroi = alvos[rng.Next(alvos.Count)];
                int dano = Math.Max(1, inimigo.Ataque - alvoHeroi.Defesa);
                alvoHeroi.ReceberDano(dano);
                Console.WriteLine($"\n {inimigo.Nome} atacou {alvoHeroi.Nome} causando {dano} de dano! HP restante: {alvoHeroi.HP}");

                if (!alvoHeroi.EstaVivo())
                    Console.WriteLine($"{alvoHeroi.Nome} foi derrotado!");
            }

            Console.WriteLine("\n--Status--");
            foreach ( var h in squad)
                Console.WriteLine($"{(h.EstaVivo() ? "vivo" : "Morto")} {h.Nome}: {(h.EstaVivo() ? h.HP + " HP" : "Morto")}");
            foreach (var i in inimigos)
                Console.WriteLine($" {(i.EstaVivo() ? "👹" : "💥" )} {i.Nome}: {(i.EstaVivo() ? i.HP + " HP" : "Derrotado")} ");

            rodada++;
        }

        return squad.Any(h => h.EstaVivo());
    }}
    class Personagem
    {
        public string Nome { get; set;}
        public int HP      { get; set;}
        public int HPMax   { get; set;}
        public int Ataque  { get; set;}
        public int Defesa  { get; set;}

        public Personagem(string nome, int hp, int ataque, int defesa)
        {
            Nome = nome;
            HP = hp;
            HPMax = hp;
            Ataque = ataque;
            Defesa = defesa;
        }

        public void ReceberDano(int dano)
        {
            HP = Math.Max(0, HP - dano);
        }

        public bool EstaVivo() => HP > 0;
    }
    class Heroi : Personagem
{
    public string Classe          {get; set;}
    public int UltimaRodada       {get; set;} =-3;
    public bool EstaTransformado  {get; set;} = false;
    public  int RodadaTransformou {get; set;}

    private int AtkOriginal, DefOriginal,HPOriginal;
  
    public Heroi(string nome, string classe, int HP, int ataque,int defesa)
        : base (nome, HP,ataque,defesa)
        {
            Classe = classe;    
        }

        public bool HabilidadeDisponivel(int rodadaAtual) => rodadaAtual - UltimaRodada >= 3;
        public void VerificarTransformacao(int rodadaAtual)
         {
            if (EstaTransformado && rodadaAtual - RodadaTransformou >= 2)
        {
            Ataque = AtkOriginal;
            Defesa = DefOriginal;
            HP     = Math.Min(HP,HPOriginal);
            HPMax  = HPOriginal;
            EstaTransformado = false;
            Console.WriteLine($"{Nome} voltou à forma humana");
            }
        }

        public void UsarHabilidade(Inimigo alvo, List<Heroi> squad, int rodadaAtual)
        {
            UltimaRodada= rodadaAtual;

            switch (Classe)
            {
                case "Guerreiro":
                    int danoGuerreiro = Ataque * 2;
                    alvo.ReceberDano(danoGuerreiro);
                    Console.WriteLine($"{Nome} usou Golpe Pesado causando { danoGuerreiro} de dano!");
                    break;

                case "Arqueiro":
                    alvo.ReceberDano(Ataque);
                    Console.WriteLine($" {Nome} usou Chuva de Flechas causando {Ataque} de dano ignorando a defesa ");
                    break;

                case "Mago":
                    int danoMago = Ataque * 3;
                    alvo.ReceberDano(danoMago);
                    Console.WriteLine($"{Nome} usou Bola de Fogo causando {danoMago} de dano");
                    break;
                
                case "Druida":
                    if (EstaTransformado)
                    {
                        Console.WriteLine($" {Nome} já está transformado");
                        UltimaRodada = rodadaAtual - 3;
                        break;
                    }

                    AtkOriginal         = Ataque;
                    DefOriginal         = Defesa;
                    HPOriginal          = HPMax;
                    Ataque              = (int)(Ataque * 1.4);
                    Defesa              = (int)(Defesa * 1.4);
                    int HPBonus         = (int)(HPMax * 0.4);
                    HP                 += HPBonus;
                    HPMax              += HPBonus;
                    EstaTransformado    = true;
                    RodadaTransformou  = rodadaAtual;
                    
                    Console.WriteLine($"{Nome} se transformou numa Fera por duas rodadas");
                    Console.WriteLine($"ATK: {AtkOriginal} → {Ataque} | DEF: {DefOriginal} → {Defesa} | +{HPBonus} HP");
                    break;

                case "Paladino":
                    //Cura aliado com menos HP
                    var maisFraco = squad
                        .Where(h => h.EstaVivo())
                        .OrderBy(Half => Half.HP)
                        .First();
                    int cura = 34;
                    maisFraco.HP = Math.Min(maisFraco.HPMax,maisFraco.HP + cura);
                    Console.WriteLine($"{Nome} usou Cura em {maisFraco.Nome} restaurando {cura} HP! HP atual: {maisFraco.HP}");
                    break;
                
                case "Bardo":
                    Random rng          = new Random();
                    int rodadas         = rng.Next(1,3);
                    alvo.Paralisado     = true;
                    alvo.RodadasStop    = rodadas;
                    Console.WriteLine($" {Nome} usou Sinfonia! Deixando {alvo.Nome} ficará paralisado por {rodadas} rodada(s!)");
                    break;

            }
        }
    } 

    class Inimigo : Personagem
    {
        public bool EhBoss    { get; set;}
        public bool Paralisado { get; set;} = false;
        public int RodadasStop { get; set;} = 0;

        public Inimigo (string nome,int HP,int ataque, int defesa ,bool ehBoss = false)
            : base(nome, HP, ataque, defesa)
        {
        EhBoss= ehBoss;
        }

        public void TickParalisia()
        {
            if (Paralisado)
            {
                RodadasStop--;
                if (RodadasStop <= 0)
                {
                    Paralisado = false;
                    Console.WriteLine($" {Nome} se libertou da paralisia");

                }
            }
        }      

    }
    
