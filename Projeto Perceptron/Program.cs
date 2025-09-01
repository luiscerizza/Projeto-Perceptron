class Program
{
    static void Main(string[] args)
    {
        // [x1, x2, esperado, gerado]
        double[,] flores = new double[,]
        {
            {1.5, 0.2, 1, 0},
            {1.4, 0.2, 1, 0},
            {4.7, 1.4, 0, 0},
            {4.5, 1.5, 0, 0},
            {1.3, 0.2, 1, 0},
            {4.6, 1.5, 0, 0},
            {1.5, 0.1, 1, 0},
            {4.9, 1.5, 0, 0}
        };

        // Instancia o perceptron
        Perceptron p = new Perceptron(
            w1: 0.01,
            w2: 0.01,
            wb: 0.0,
            biasEntrada: 0.1,
            taxa: 0.1
        );

        // Treina
        p.Treinar(flores);
    }
}
