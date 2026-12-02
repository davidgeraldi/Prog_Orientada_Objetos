using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prova1
{
    internal class MagicDeck
    {
        private Random rand = new Random();
        private string nome;
        private int capacidadeMaxima = 60;
        private List<MagicCard> cartas;

        public MagicDeck(string nome)
        {
            this.nome = nome;
            this.capacidadeMaxima = 60;
            this.cartas = new List<MagicCard>();
        }

        public void AdicionarCarta(MagicCard c)
        {
            if (cartas.Count > capacidadeMaxima) { throw new Exception("Deck atingiu capacidade máxima de cartas"); }
            
            int qtdVezesCarta = 0;
            foreach (MagicCard carta in cartas)
            {
                if (carta.Nome == c.Nome)
                {
                   qtdVezesCarta++;                        
                }
            }
            
            if (qtdVezesCarta >= 4) { throw new Exception($"Já existem 4 cartas com o nome {c.Nome} no deck. Escolha outro."); }
            
            cartas.Add(c);
        }

        public int ContarPorCor (string cor)
        {
            int qtd = 0;
            foreach (MagicCard carta in cartas)
            {
                if (carta.Cor == cor)
                {
                    qtd++;
                }
            }
            return qtd;
        }

        /*Remove e retorna uma carta aleat´oria da lista;
        ∗ Caso o baralho esteja vazio, lan¸ca uma exce¸c˜ao apropriada*/
        public MagicCard ComprarCarta ()
        {
            if (cartas == null) { throw new Exception("Não há cartas no deck"); }
            MagicCard carta = cartas[rand.Next(0, cartas.Count)];
            cartas.Remove(carta);
            return carta;
        }

        public int QuantidadeCartas(MagicDeck d)
        {
            return d.cartas.Count;
        }

        
    }
}
