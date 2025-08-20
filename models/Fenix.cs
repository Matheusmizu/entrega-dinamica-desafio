using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DinamicaDesafioGFT2.models
{
    public class Fenix : Criatura
    {
    public int Renascimento { get; set; }

    public Fenix(string nome, string poder, int forcaBase, int renascimento)
        : base(nome, poder, forcaBase)
    {
        Renascimento = renascimento;
    }

    public override int ForcaTotal()
    {
        return ForcaBase + Renascimento * 3;
    }
    }
}