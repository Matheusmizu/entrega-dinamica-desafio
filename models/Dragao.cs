using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DinamicaDesafioGFT2.models
{
    public class Dragao : Criatura
    {
    public int Fogo { get; set; }

    public Dragao(string nome, string poder, int forcaBase, int fogo): base(nome, poder, forcaBase)
    {
        Fogo = fogo;
    }

    public override int ForcaTotal()
    {
        return ForcaBase + Fogo * 5;
    }
    }
}