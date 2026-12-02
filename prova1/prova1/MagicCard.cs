using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace prova1
{
    internal class MagicCard
    {
        protected string nome;

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        protected string cor;
        public string Cor
        {
            get { return cor; }
            set { cor = value; }
        }
        protected int custo;

        public int Custo
        {
            get { return custo; }
            set { custo = value; }
        }

        public MagicCard()
        {
            this.nome = "";
            this.cor = "";
            this.custo = 0;
        }

        public MagicCard (string nome, string cor, int custo)
        {
            this.nome = nome;
            this.cor = cor;
            this.custo = custo;
        }

        public void Show()
        {
            Console.WriteLine($"{this.nome} ({this.cor}) - Mana: {this.custo}, Poder/Resistência: {this.custo}/6");
        }

        public static bool operator >(MagicCard card1, MagicCard card2) => card1.custo > card2.custo;
        public static bool operator <(MagicCard card1, MagicCard card2) => card1.custo < card2.custo;
        public static bool operator ==(MagicCard card1, MagicCard card2) => card1.custo == card2.custo;
        public static bool operator !=(MagicCard card1, MagicCard card2) => card1.custo != card2.custo;

        public override bool Equals(object obj)
        {
            return obj is MagicCard outra && this == outra;
        }

        public override int GetHashCode()
        {
            return custo.GetHashCode();
        }
    }

}

