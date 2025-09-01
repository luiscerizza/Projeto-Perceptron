using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

class Perceptron
{
    public double W1 { get; private set; }
    public double W2 { get; private set; }
    public double Wb { get; private set; }
    public double BiasEntrada { get; private set; }
    public double TaxaAprendizado { get; private set; }

    public Perceptron(double w1, double w2, double wb, double biasEntrada, double taxa)
    {
        W1 = w1;
        W2 = w2;
        Wb = wb;
        BiasEntrada = biasEntrada;
        TaxaAprendizado = taxa;
    }

    // Função de ativação degrau
    public int CalcularSaida(double x1, double x2)
    {
        double z = (x1 * W1) + (x2 * W2) + (BiasEntrada * Wb);
        return (z > 0) ? 1 : 0;
    }

    // Ajuste dos pesos caso haja erro
    public void AjustarPesos(double x1, double x2, int esperado, int gerado)
    {
        W1 = W1 + (TaxaAprendizado * (esperado - gerado) * x1);
        W2 = W2 + (TaxaAprendizado * (esperado - gerado) * x2);
        Wb = Wb + (TaxaAprendizado * (esperado - gerado) * BiasEntrada);
    }

    // Treinamento
    public void Treinar(double[,] dados)
    {
        int count = 1;
        bool treinando = true;

        while (treinando)
        {
            Console.WriteLine($"\n------------| {count}° Verificação |------------");

            int erros = 0;

            for (int i = 0; i < dados.GetLength(0); i++)
            {
                double x1 = dados[i, 0];
                double x2 = dados[i, 1];
                int esperado = (int)dados[i, 2];

                int gerado = CalcularSaida(x1, x2);

                dados[i, 3] = gerado; // salvar saída

                if (gerado != esperado)
                {
                    erros++;
                    AjustarPesos(x1, x2, esperado, gerado);

                    Console.WriteLine($"\nDivergência na {i + 1}° flor");
                    Console.WriteLine("<< Reajustando pesos >>");
                    Console.WriteLine($"Novos pesos: W1={W1:F2}, W2={W2:F2}, Wb={Wb:F2}");
                }
                else
                {
                    Console.WriteLine($"Flor {i + 1}: verificação bem sucedida!");
                }
            }

            if (erros == 0)
                treinando = false;
            else
                count++;
        }

        // Resultado final
        Console.WriteLine("\n| N1 | N2 | Esperado | Gerado |");
        for (int i = 0; i < dados.GetLength(0); i++)
        {
            Console.WriteLine($"{dados[i, 0]}  {dados[i, 1]}   {dados[i, 2]}   {dados[i, 3]}");
        }

        Console.WriteLine($"\nTreinamento concluído em {count} verificações.");
        Console.WriteLine($"Pesos finais:\nW1: {W1:F2}, W2: {W2:F2}, Wb: {Wb:F2}");
    }
}



