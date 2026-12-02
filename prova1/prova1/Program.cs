using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prova1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MagicCard carta1 = new MagicCard("David", "Branco", 3);
            MagicCard carta2 = new MagicCard("Joao", "Azul", 5);
            MagicCard carta3 = new MagicCard("Rafael", "Azul", 2);
            MagicCard carta4 = new MagicCard("Julia", "Verde", 4);
            MagicCard carta5 = new MagicCard("Willian", "Azul", 1);
            MagicCard carta6 = new MagicCard("Willian", "Azul", 1);
            MagicCard carta7 = new MagicCard("Willian", "Azul", 1);
            MagicCard carta8 = new MagicCard("Willian", "Azul", 1);
            MagicCard carta9 = new MagicCard("ABC", "Azul", 1);
            carta1.Show();
            carta2.Show();

            MagicCard[] deck = new MagicCard[2];

            deck[1].Custo = 5;

            carta1.Nome = "Pedro";
            carta1.Show();

            if (carta1 > carta2)
            {
                Console.WriteLine($"{carta1.Nome} é mais forte que {carta2.Nome}");
            }
            else
            {
                Console.WriteLine($"{carta2.Nome} é mais forte que {carta1.Nome}");
            }

            MagicDeck deckDavid = new MagicDeck("Deck do David");
            deckDavid.AdicionarCarta(carta1);
            deckDavid.AdicionarCarta(carta2);
            deckDavid.AdicionarCarta(carta3);
            deckDavid.AdicionarCarta(carta4);
            deckDavid.AdicionarCarta(carta5);
            deckDavid.AdicionarCarta(carta6);
            deckDavid.AdicionarCarta(carta7);
            deckDavid.AdicionarCarta(carta8);
            deckDavid.AdicionarCarta(carta9);

            Console.WriteLine($"{ deckDavid.ContarPorCor("Azul") } ");

            MagicCard cartaComprada1 = deckDavid.ComprarCarta();
            cartaComprada1.Show();
            MagicCard cartaComprada2 = deckDavid.ComprarCarta();
            cartaComprada2.Show();

            Console.WriteLine($"Quantidade de cartas restantes no deck: {deckDavid.QuantidadeCartas(deckDavid)}");

        }
    }
}
