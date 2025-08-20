using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DinamicaDesafioGFT2.models
{
    public class Criatura
    {
        public string Nome { get; set; }
        public string Poder { get; set; }
        public int ForcaBase { get; set; }
        public int Multiplicador { get; set; } 

        public Criatura(string nome, string poder, int forcaBase, int multiplicador)
        {
        Nome = nome;
        Poder = poder;
        ForcaBase = forcaBase;
        Multiplicador = multiplicador;
        }

        public Criatura(string nome, string poder, int forcaBase)
        {
            Nome = nome;
            Poder = poder;
            ForcaBase = forcaBase;
        }

        public virtual int ForcaTotal()
        {
        return ForcaBase * Multiplicador;
        }
    }
}