using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Media;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleApp1
{
    class Embarcacao
    {
        private string nome;
        private int tamanho;
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public int Tamanho
        {
            get { return tamanho; }
            set { tamanho = value; }
        }
        public Embarcacao(string nome, int tamanho)
        {
            this.nome = nome;
            this.tamanho = tamanho;
        }
    }
    class Posicao
    {
        private int linha;
        private int coluna;
        public int Linha
        {
            get { return linha; }
            set { linha = value; }
        }
        public int Coluna
        {
            get { return coluna; }
            set { coluna = value; }
        }
        public Posicao(int linha, int coluna)
        {
            this.linha = linha;
            this.coluna = coluna;
        }
    }
    class JogadorHumano
    {
        private int quantc = 0;
        private int quants = 0;
        private int quante = 0;
        private int quanth = 0;
        private int quantp = 0;
        private char[,] tabuleiro;
        private int pontuacao = 0;
        private int numTirosDados = 0;
        private Posicao[] posicaoTirosDados;
        private string nickName;


        public char[,] Tabuleiro
        {
            get { return tabuleiro; }
            set { tabuleiro = value; }
        }
        public int Pontuacao
        {
            get { return pontuacao; }
            set { pontuacao = value; }
        }

        public int NumTirosDados
        {
            get { return numTirosDados; }
            set { numTirosDados = value; }
        }
        public Posicao[] PosicaoTirosDados
        {
            get { return posicaoTirosDados; }
            set { posicaoTirosDados = value; }
        }
        public string NickName
        {
            get { return nickName; }
            set { nickName = value; }
        }
        public JogadorHumano(int numLinhas, int numColunas, string nomeCompleto)
        {
            numColunas = 10;
            numLinhas = 10;
            tabuleiro = new char[numLinhas, numColunas];
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    tabuleiro[i, j] = 'A';
                }
            }
            pontuacao = 0;
            numTirosDados = 0;
            posicaoTirosDados = new Posicao[numColunas * numLinhas];
            nickName= GerarNickName(nomeCompleto);
        }
        public string GerarNickName(string nomeCompleto)
        {
            string nickName = "";
            string[] dados;
            dados = nomeCompleto.Split(' ');
            nickName += dados[0];
            nickName += dados[dados.Length - 1][0];
            return nickName.ToLower();
        }
        public Posicao EscolherAtaque()
        {
            int linha = 0;
            int coluna = 0;
            bool teste = false;
            while (!teste)
            {
                int cont = 0;
                Console.WriteLine("Escolha a linha que irá atirar: ");
                linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escolha a coluna que irá atirar: ");
                coluna = int.Parse(Console.ReadLine());
                if (linha < 0 || linha > tabuleiro.GetLength(0) - 1 || coluna < 0 || coluna > tabuleiro.GetLength(1) - 1)
                {
                    Console.WriteLine("Posição inválida");
                    teste = false;
                }
                else
                {
                    for (int i = 0; i < numTirosDados; i++)
                    {
                        if (posicaoTirosDados[i].Linha == linha && posicaoTirosDados[i].Coluna == coluna)
                        {
                            cont++;
                        }
                    }
                    if (cont > 0)
                    {
                        Console.WriteLine("Você já atirou nessa posição");
                    }
                    else
                        teste = true;
                }
            }
            Posicao nova_posicao = new Posicao(linha, coluna);
            posicaoTirosDados[numTirosDados] = nova_posicao;
            numTirosDados++;
            return nova_posicao;
        }
        public bool ReceberAtaque(Posicao posicaoTirosDados)
        {
            if (tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] == 'A')
            {
                tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] = 'X';
                return false;
            }
            else
                tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] = 'T';
            return true;

        }
        public void ImprimirTabuleiroJogador()
        {
            int linhas = tabuleiro.GetLength(0);
            int colunas = tabuleiro.GetLength(1);

            Console.Write("   ");
            for (int j = 0; j < colunas; j++)
            {
                Console.Write(j + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < linhas; i++)
            {
                Console.Write(i + "  ");
                for (int j = 0; j < colunas; j++)
                {
                    Console.Write(tabuleiro[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        public void ImprimirTabuleiroAdversario()
        {
            int linhas = tabuleiro.GetLength(0);
            int colunas = tabuleiro.GetLength(1);

            Console.Write("   ");
            for (int j = 0; j < colunas; j++)
            {
                Console.Write(j + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < linhas; i++)
            {
                Console.Write(i + "  ");
                for (int j = 0; j < colunas; j++)
                {
                    if (tabuleiro[i, j] == 'T' || tabuleiro[i, j] == 'X')
                        Console.Write(tabuleiro[i, j] + " ");
                    else
                        Console.Write("A ");
                }
                Console.WriteLine();
            }
        }
        public bool AdicionarEmbarcacao(Embarcacao emb, Posicao posicao_inicial)
        {
            int linha = posicao_inicial.Linha;
            int coluna = posicao_inicial.Coluna;
            int tamanho = emb.Tamanho;
            char simbolo;

            if (emb.Nome == "Cruzador" && emb.Tamanho == 3)
            {
                simbolo = 'C';

                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 3) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    Console.WriteLine("Posição fora dos alcances do tabuleiro");
                    return false;
                }

                for (int i = 0; i < tamanho; i++)
                {
                    if (tabuleiro[linha, coluna + i] != 'A')
                    {
                        Console.WriteLine("É uma posição ocupada");
                        return false;
                    }
                }

                for (int i = 0; i < tamanho; i++)
                {
                    tabuleiro[linha, coluna + i] = 'C';
                }
                Console.WriteLine("Posição encaixada com sucesso");
                return true;

            }
            else if (emb.Nome == "Submarino" && emb.Tamanho == 1)
            {
                simbolo = 'S';

                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 1) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    Console.WriteLine("Posição fora dos alcances do tabuleiro");
                    return false;
                }
                for (int i = 0; i < tamanho; i++)
                {
                    if (tabuleiro[linha, coluna + i] != 'A')
                    {
                        Console.WriteLine("Posição já ocupada");
                        return false;
                    }

                }
                for (int i = 0; i < tamanho; i++)
                {
                    tabuleiro[linha, coluna + i] = 'S';

                }
                quants++;
                Console.WriteLine("Posição encaixada com sucesso");
                return true;

            }
            else if (emb.Nome == "Encouraçado" && emb.Tamanho == 4)
            {
                simbolo = 'E';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 4) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    Console.WriteLine("Posição fora dos alcances do tabuleiro");
                    return false;
                }
                for (int i = 0; i < tamanho; i++)
                {
                    if (tabuleiro[linha, coluna + i] != 'A')
                    {
                        return false;
                    }
                }

                for (int i = 0; i < tamanho; i++)
                {
                    tabuleiro[linha, coluna + i] = 'E';

                }
                quante++;
                Console.WriteLine("Posição encaixada com sucesso");
                return true;

            }
            else if (emb.Nome == "Porta-aviões" && emb.Tamanho == 5)
            {
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 5) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    Console.WriteLine("Posição fora dos alcances do tabuleiro");
                    return false;
                }
                for (int i = 0; i < tamanho; i++)
                {
                    if (tabuleiro[linha, coluna + i] != 'A')
                    {
                        Console.WriteLine("Posição já ocupada");
                        return false;
                    }
                }

                for (int i = 0; i < tamanho; i++)
                {
                    tabuleiro[linha, coluna + i] = 'P';
                }
                Console.WriteLine("Posição encaixada com sucesso");
                return true;
            }
            else if (emb.Nome == "Hidroavião" && emb.Tamanho == 2)
            {
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 2) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    Console.WriteLine("Posição fora dos alcances do tabuleiro");
                    return false;
                }
                for (int i = 0; i < tamanho; i++)
                {
                    if (tabuleiro[linha, coluna + i] != 'A')
                    {
                        Console.WriteLine("Posição já ocupada");
                        return false;
                    }
                }

                for (int i = 0; i < tamanho; i++)
                {
                    tabuleiro[linha, coluna + i] = 'H';
                }
                Console.WriteLine("Posição encaixada com sucesso");
                return true;
            }

            return false;
        }
    }
    class JogadorComputador
    {
        private char[,] tabuleiro;
        private int pontuacao;
        private int numTirosDados;
        private Posicao[] posicaoTirosDados;
        public char[,] Tabuleiro
        {
            get { return tabuleiro; }
            set { tabuleiro = value; }
        }
        public int Pontuacao
        {
            get { return pontuacao; }
            set { pontuacao = value; }
        }
        public JogadorComputador(int numLinhas, int numColunas)
        {
            tabuleiro = new char[numLinhas, numColunas];
            for (int i = 0; i < tabuleiro.GetLength(0); i++)
            {
                for (int j = 0; j < tabuleiro.GetLength(1); j++)
                {
                    tabuleiro[i, j] = 'A';
                }
            }
            int pontuacao = 0;
            int numTirosDados = 0;
            posicaoTirosDados = new Posicao[numLinhas * numColunas];
        }
        public int NumTirosDados
        {
            get { return numTirosDados; }
            set { numTirosDados = value; }
        }
        public Posicao[] PosicaoTirosDados
        {
            get { return posicaoTirosDados; }
            set { posicaoTirosDados = value; }
        }
        public Posicao EscolherAtaque()
        {
            int linha = 0;
            int coluna = 0;
            bool teste = false;
            Random r = new Random();
            while (!teste)
            {
                int cont = 0;
                linha = r.Next(0, tabuleiro.GetLength(0));
                coluna = r.Next(0, tabuleiro.GetLength(1));
                for (int i = 0; i < numTirosDados; i++)
                {
                    if (posicaoTirosDados[i].Linha == linha && posicaoTirosDados[i].Coluna == coluna)
                    {
                        cont++;
                    }
                }
                if (cont > 0)
                {
                    Console.WriteLine("Bot já atirou nessa posição");
                }
                else
                    teste = true;
            }
            Posicao nova_posicao = new Posicao(linha, coluna);
            posicaoTirosDados[numTirosDados] = nova_posicao;
            numTirosDados++;
            return nova_posicao;
        }
        public bool ReceberAtaque(Posicao posicaoTirosDados)
        {
            if (tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] == 'A')
            {
                tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] = 'X';
                return false;
            }
            else
                tabuleiro[posicaoTirosDados.Linha, posicaoTirosDados.Coluna] = 'T';
            return true;
        }
        public void ImprimirTabuleiroJogador()
        {
            {
                int linhas = tabuleiro.GetLength(0);
                int colunas = tabuleiro.GetLength(1);

                Console.Write("   ");
                for (int j = 0; j < colunas; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();

                for (int i = 0; i < linhas; i++)
                {
                    Console.Write(i + "  ");
                    for (int j = 0; j < colunas; j++)
                    {
                        Console.Write(tabuleiro[i, j] + " ");
                    }
                    Console.WriteLine();
                }
            }
        }
        public void ImprimirTabuleiroAdversario()
        {
            int linhas = tabuleiro.GetLength(0);
            int colunas = tabuleiro.GetLength(1);

            Console.Write("   ");
            for (int j = 0; j < colunas; j++)
            {
                Console.Write(j + " ");
            }
            Console.WriteLine();

            for (int i = 0; i < linhas; i++)
            {
                Console.Write(i + "  ");
                for (int j = 0; j < colunas; j++)
                {
                    if (tabuleiro[i, j] == 'T' || tabuleiro[i, j] == 'X')
                        Console.Write(tabuleiro[i, j] + " ");
                    else
                        Console.Write("A ");
                }
                Console.WriteLine();
            }   
        }
        public bool AdicionarEmbarcacao(Embarcacao emb, Posicao posicao_inicial)
        {
            int linha = posicao_inicial.Linha;
            int coluna = posicao_inicial.Coluna;
            char simbolo;

            if (emb.Nome == "Cruzador" && emb.Tamanho == 3)
            {
                simbolo = 'C';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 3 ) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    return false;
                }
                for (int i = 0; i < emb.Tamanho; i++)
                {
                    if (tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] != 'A')
                        return false;
                }

                for (int i = 0; i < emb.Tamanho; i++)
                {
                    tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] = 'C';
                }
                return true;

            }
            else if (emb.Nome == "Submarino" && emb.Tamanho == 1)
            {
                simbolo = 'S';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 1) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    return false;
                }
                for (int i = 0; i < emb.Tamanho; i++)
                {
                    if (tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] != 'A')
                        return false;
                }

                for (int i = 0; i < emb.Tamanho; i++)
                {
                    tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] = 'S';
                }
                return true;

            }
            else if (emb.Nome == "Encouraçado" && emb.Tamanho == 4)
            {
                simbolo = 'E';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 4) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    return false;
                }
                for (int i = 0; i < emb.Tamanho; i++)
                {
                    if (tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] != 'A')
                        return false;
                }

                for (int i = 0; i < emb.Tamanho; i++)
                {
                    tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] = 'E';
                }
                return true;
            }
            else if (emb.Nome == "Porta-aviões" && emb.Tamanho == 5)
            {
                simbolo = 'P';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 5) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 1))
                {
                    return false;
                }
                for (int i = 0; i < emb.Tamanho; i++)
                {
                    if (tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] != 'A')
                        return false;
                }

                for (int i = 0; i < emb.Tamanho; i++)
                {
                    tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] = 'P';

                }
                return true;

            }

            else if (emb.Nome == "Hidroavião" && emb.Tamanho == 2)
            {
                simbolo = 'H';
                if (posicao_inicial.Coluna > (tabuleiro.GetLength(1) - 2) || posicao_inicial.Coluna < 0 || posicao_inicial.Linha < 0 || posicao_inicial.Linha > (tabuleiro.GetLength(0) - 2))
                {
                    return false;
                }
                for (int i = 0; i < emb.Tamanho; i++)
                {
                    if (tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] != 'A')
                        return false;
                }

                for (int i = 0; i < emb.Tamanho; i++)
                {
                    tabuleiro[posicao_inicial.Linha, posicao_inicial.Coluna + i] = 'H';
                }
                return true;

            }
            return false;
        }
    }
}

class BatalhaNaval
{
    static void Main(string[] args)
    {
        Posicao posicao_inicial = new Posicao(0, 0);
        int totalEmbarcacao = 22;
        int totalEmbarcacaoBot = 25;
        int numLinhas = 10;
        int numColunas = 10;
        int[] jogadasH = new int[numLinhas*numColunas];
        int[] jogadasB = new int[numLinhas*numColunas];
        string nomeCompleto;
        Embarcacao Cruzador = new Embarcacao("Cruzador", 3);
        Embarcacao Submarino = new Embarcacao("Submarino", 1);
        Embarcacao Encouracado = new Embarcacao("Encouraçado", 4);
        Embarcacao PortaAvioes = new Embarcacao("Porta-aviões", 5);
        Embarcacao Hidroaviao = new Embarcacao("Hidroavião", 2);
        Console.WriteLine("Informe seu nome completo: ");
        nomeCompleto = Console.ReadLine();
        JogadorHumano player = new JogadorHumano(numLinhas, numColunas, nomeCompleto);
        JogadorComputador bot = new JogadorComputador(numLinhas, numColunas);
        string nick = player.NickName;

        AddtodasEmb(player);
        AddtodasEmbBot(bot);
        Console.WriteLine();
        bool vencedor = false;
        while (!vencedor)
        {
            Console.WriteLine($"Vez do {nick} \n");
            Console.WriteLine("Tabuleiro adversário: ");
            bot.ImprimirTabuleiroAdversario();
            Console.WriteLine($"Pontos do {nick}: {player.Pontuacao}");
            bool acertou = true;
            while (acertou)
            {
                Posicao tiro = player.EscolherAtaque();
                acertou = bot.ReceberAtaque(tiro);
                if (acertou)
                {
                    player.Pontuacao++;
                    Console.WriteLine($"{nick} acertou!");
                    Console.WriteLine("Tabuleiro adversário: ");
                    bot.ImprimirTabuleiroAdversario();
                    Console.WriteLine($"Pontos do {nick}: {player.Pontuacao}");
                }
                else
                    Console.WriteLine($"{nick} errou!");
                    Console.WriteLine("Tabuleiro adversário: ");
                    bot.ImprimirTabuleiroAdversario();
                if (player.Pontuacao >= totalEmbarcacaoBot)
                {
                    Console.WriteLine("\nTabuleiro adversário: ");
                    player.ImprimirTabuleiroJogador();
                    Console.WriteLine($"Pontos do {nick}: {player.Pontuacao}");
                    ArquivoCampeao(bot.PosicaoTirosDados, bot.NumTirosDados);
                    Console.WriteLine($"\n{nick} venceu!");
                    ArquivoCampeao(player.PosicaoTirosDados, player.NumTirosDados);
                    vencedor = true;
                    acertou = false;
                }
            }

            Console.WriteLine();
            
            if (!vencedor)
            {
                Console.WriteLine("Vez do bot \n");
                Console.WriteLine("Tabuleiro jogador: ");
                player.ImprimirTabuleiroJogador();
                Console.WriteLine($"Pontos do bot: {bot.Pontuacao}");
                acertou = true;
                while (acertou)
                {
                    Posicao tiro = bot.EscolherAtaque();
                    acertou = player.ReceberAtaque(tiro);
                    if (acertou)
                    {
                        bot.Pontuacao++;
                        Console.WriteLine("Bot acertou!");
                        Console.WriteLine("Tabuleiro jogador: ");
                        player.ImprimirTabuleiroJogador();
                        Console.WriteLine($"Pontos do bot: {bot.Pontuacao}");
                    }
                    else
                        Console.WriteLine("Bot errou!");
                        Console.WriteLine("Tabuleiro jogador: ");
                        player.ImprimirTabuleiroJogador();
                        Console.WriteLine($"Pontos do bot: {bot.Pontuacao}");

                    if (bot.Pontuacao >= totalEmbarcacao)
                    {
                        Console.WriteLine("\nTabuleiro do jogador: ");
                        player.ImprimirTabuleiroJogador();
                        Console.WriteLine($"Pontos do bot: {bot.Pontuacao}");
                        Console.WriteLine("\nBot venceu!");
                        ArquivoCampeao(bot.PosicaoTirosDados, bot.NumTirosDados);
                        vencedor = true;
                        acertou = false;
                    }
                }
            }
            Console.WriteLine();
        }
        Console.ReadLine();
    }
    static void AddtodasEmb(JogadorHumano player)
    {
        bool jogada = false;
        Embarcacao Cruzador = new Embarcacao("Cruzador", 3);
        Embarcacao Submarino = new Embarcacao("Submarino", 1);
        Embarcacao Encouracado = new Embarcacao("Encouraçado", 4);
        Embarcacao PortaAvioes = new Embarcacao("Porta-aviões", 5);
        Embarcacao Hidroaviao = new Embarcacao("Hidroavião", 2);
        int contc = 0;
        int conts = 0;
        int conth = 0;
        int contp = 0;
        int conte = 0;

        do
        {
            jogada = false;
            while (!jogada && contc < 2)
            {
                jogada = false;
                Console.WriteLine("\nVamos começar a montar seu tabuleiro");
                player.ImprimirTabuleiroJogador();
                Console.WriteLine("Escreva a linha que vai adicionar o Cruzador ");
                int linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escreva a coluna que vai adicionar o Cruzador");
                int coluna = int.Parse(Console.ReadLine());

                Posicao posicao = new Posicao(linha, coluna);
                jogada = player.AdicionarEmbarcacao(Cruzador, posicao);
                if (!jogada)
                {
                    Console.WriteLine("Tente novamente. Posição inválida");
                }
                else
                {
                    player.ImprimirTabuleiroJogador();
                    contc++;
                }
                jogada = false;
            }
            jogada = false;
            while (!jogada && conts < 3)
            {

                Console.WriteLine("Escreva a linha que vai adicionar o Submarino");
                int linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escreva a coluna que vai adicionar o Submarino");
                int coluna = int.Parse(Console.ReadLine());

                Posicao posicao = new Posicao(linha, coluna);
                jogada = player.AdicionarEmbarcacao(Submarino, posicao);
                if (!jogada)
                {
                    Console.WriteLine("Tente novamente. Posição inválida");
                }
                else
                {
                    player.ImprimirTabuleiroJogador();
                    conts++;
                }
                jogada = false;
            }
            jogada = false;
            while (!jogada && conth < 2)
            {
                Console.WriteLine("Escreva a linha que vai adicionar o Hidro-avião");
                int linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escreva a coluna que vai adicionar o Hidro-Avião");
                int coluna = int.Parse(Console.ReadLine());

                Posicao posicao = new Posicao(linha, coluna);
                jogada = player.AdicionarEmbarcacao(Hidroaviao, posicao);
                if (!jogada)
                {
                    Console.WriteLine("Tente novamente. Posição inválida");
                }
                else
                {
                    player.ImprimirTabuleiroJogador();
                    conth++;
                }
                jogada = false;
            }
            jogada = false;
            while (!jogada && conte < 1)
            {
                jogada = false;
                Console.WriteLine("Escreva a linha que vai adicionar o Encouraçado");
                int linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escreva a coluna que vai adicionar o Encouraçado");
                int coluna = int.Parse(Console.ReadLine());

                Posicao posicao = new Posicao(linha, coluna);
                jogada = player.AdicionarEmbarcacao(Encouracado, posicao);
                if (!jogada)
                {
                    Console.WriteLine("Tente novamente. Posição inválida");
                }
                else
                {
                    player.ImprimirTabuleiroJogador();
                    conte++;
                }
                jogada = false;
            }
            jogada = false;
            while (!jogada && contp < 1)
            {
                jogada = false;
                Console.WriteLine("Escreva a linha que vai adicionar o Porta-Aviões");
                int linha = int.Parse(Console.ReadLine());
                Console.WriteLine("Escreva a coluna que vai adicionar o Porta-Aviões");
                int coluna = int.Parse(Console.ReadLine());

                Posicao posicao = new Posicao(linha, coluna);
                jogada = player.AdicionarEmbarcacao(PortaAvioes, posicao);
                if (!jogada)
                {
                    Console.WriteLine("Tente novamente. Posição inválida");
                }
                else
                {
                    player.ImprimirTabuleiroJogador();
                    contp++;
                }
                jogada = false;
            }

            jogada = true;

        } while (contc < 2 || conts < 3 || conth < 2 || contp < 1 || conte < 1);

        Console.WriteLine("\nTodas embarcações do jogador foram colocadas com sucesso\n");
    }
    static void AddtodasEmbBot(JogadorComputador bot)
    {
        try
        {
            int contc = 0;
            int conts = 0;
            int conth = 0;
            int contp = 0;
            int conte = 0;
            string linha;
            StreamReader arq = new StreamReader("frotaComputador.txt", Encoding.UTF8);

            while ((linha = arq.ReadLine())!= null)
            {
                string[] dados;
                dados = linha.Split(';');
                string embnome = dados[0];
                int linhas = int.Parse(dados[1]);
                int coluna = int.Parse(dados[2]);
                char simbolo;
                bool jogada;

                Embarcacao embarcacao = null;

                if (embnome == "Cruzador" && contc< 2)
                {
                    embarcacao = new Embarcacao("Cruzador", 3);
                    contc++;
                }
                else if (embnome == "Submarino" && conts<4)
                {
                    embarcacao = new Embarcacao("Submarino", 1);
                    conts++;
                }
                else if (embnome == "Encouraçado" && conte<1)
                {
                    embarcacao = new Embarcacao("Encouraçado", 4);
                    conte++;
                }
                else if (embnome == "Porta-aviões" && contp<1)
                {
                    embarcacao = new Embarcacao("Porta-aviões", 5);
                    contp++;
                }
                else if (embnome == "Hidroavião" && conth<3)
                {
                    embarcacao = new Embarcacao("Hidroavião", 2);
                    conth++;
                }

                if (embarcacao != null)
                {
                    Posicao posI = new Posicao(linhas, coluna);
                    jogada = bot.AdicionarEmbarcacao(embarcacao, posI);

                    if (!jogada)
                    {
                        Console.WriteLine($"Erro ao posicionar, a peça {embnome} na posição [{linhas},{coluna}] ");
                    }

                }
            }
            arq.Close();
            Console.WriteLine("Todas as embarcações dos bot estão adicionadas.");

        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        }  

        static void ArquivoCampeao(Posicao[]tiro, int quantidadeTiros)
     {
        try
        {
            StreamWriter arq = new StreamWriter("jogadas.txt",false, Encoding.UTF8);
      
                for (int i = 0; i < quantidadeTiros; i++)
                {
                    arq.WriteLine($"Tiro {i + 1}: ({tiro[i].Linha},{tiro[i].Coluna})");
                }
            arq.Close();
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
     }
}
