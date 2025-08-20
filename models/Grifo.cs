using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DinamicaDesafioGFT2.models
{
    public class Grifo : Criatura
    {
    public int Velocidade { get; set; }

    public Grifo(string nome, string poder, int forcaBase, int velocidade)
        : base(nome, poder, forcaBase)
    {
        Velocidade = velocidade;
    }

    public override int ForcaTotal()
    {
        return ForcaBase + Velocidade * 2; // fórmula própria
    }
    }
}
