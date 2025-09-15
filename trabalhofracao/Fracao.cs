using System.ComponentModel;
using System.Numerics;

class Fracao
{
    public int Numerador;
    public int Denominador;
    public Fracao(int numerador, int denominador)
    {
        ArgumentOutOfRangeException.ThrowIfZero(denominador);
        int mdc = Matematica.MDC(numerador, denominador);
        Numerador = numerador / mdc;
        Denominador = denominador / mdc;
    }

    public Fracao(int inteiro)
    {
        Denominador = 1;
        Numerador = inteiro;
    }

    public Fracao(string palavra)
    {
        string[] partes = palavra.Split('/');

        Numerador = int.Parse(partes[0]);
        Denominador = int.Parse(partes[1]);

        int mdc = Matematica.MDC(Numerador, Denominador);
        Numerador /= mdc;
        Denominador /= mdc;
    }

    public Fracao(double num_repartido)
    {
        Denominador = 1;
        while (num_repartido % 1 != 0)
        {
            num_repartido *= 10;
            Denominador *= 10;
        }

        int mdc = Matematica.MDC((int)num_repartido, Denominador);
        num_repartido /= mdc;
        Denominador /= mdc;
        Numerador = (int)num_repartido;
    }

   public Fracao Somar(int numero)
    {
        int novoNumerador = Numerador + Denominador * numero;
        int novoDenominador = Denominador;
        return new Fracao(novoNumerador, novoDenominador);
    }

    public static Fracao operator +(Fracao fracao, string textoFracao)
    {
        Fracao novaFracao = new Fracao(textoFracao);
        return fracao + novaFracao;
    }

    public static Fracao operator +(Fracao Fracao1, Fracao Fracao2)
    {
        int novoNumerador = (Fracao1.Numerador * Fracao2.Denominador) + (Fracao2.Numerador * Fracao1.Denominador);
        int novoDenominador = Fracao1.Denominador * Fracao2.Denominador;

        int mdc = Matematica.MDC(novoNumerador, novoDenominador);
        novoNumerador /= mdc;
        novoDenominador /= mdc;
        Fracao1.Numerador = novoNumerador;
        Fracao1.Denominador = novoDenominador;

        return new Fracao(novoNumerador, novoDenominador);
    }

    
    public static Fracao operator +(Fracao fracao, int numero)
    {
        int novoNumerador = fracao.Numerador + fracao.Denominador * numero;
        int novoDenominador = fracao.Denominador;
        return new Fracao(novoNumerador, novoDenominador);
    }

    public static Fracao operator +(Fracao fracao, double num_repartido)
    {
    Fracao fracaoDecimal = new Fracao(num_repartido);
    return fracao + fracaoDecimal;
    }

     public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Fracao outra = (Fracao)obj;
        return Numerador == outra.Numerador && Denominador == outra.Denominador;
    }

    public static bool operator ==(Fracao a, Fracao b)
    {
        return a.Numerador == b.Numerador && a.Denominador == b.Denominador;
    }

    public static bool operator ==(Fracao a, int b)
    {
        return a == new Fracao(b);
    }

    public static bool operator ==(int a, Fracao b)
    {
        return new Fracao(a) == b;
    }

    public static bool operator !=(Fracao a, Fracao b)
    {
        return !(a == b);
    }

    public static bool operator !=(Fracao a, int b)
    {
        return !(a == b);
    }

    public static bool operator !=(int a, Fracao b)
    {
        return !(a == b);
    }

    public static bool operator <(Fracao a, Fracao b)
    {
        return (a.Numerador * b.Denominador) < (b.Numerador * a.Denominador);
    }

    public static bool operator >(Fracao a, Fracao b)
    {
        return b < a;
    }

    public static bool operator <=(Fracao a, Fracao b)
    {
        return !(b < a);
    }

    public static bool operator >=(Fracao a, Fracao b)
    {
        return !(a < b);
    }

    public bool IsPropria
    {
        get => Math.Abs(this.Numerador) < Math.Abs(this.Denominador);
    }

    public bool IsImpropria
    {
        get => Math.Abs(this.Numerador) > Math.Abs(this.Denominador);
    }

    public bool IsAparente
    {
        get => this.Numerador % this.Denominador == 0;
    }

    public bool IsUnitaria
    {
        get => this.Numerador == 1;
    }

    public override string ToString()
    {
        return Numerador + "/" + Denominador;
    }

}



