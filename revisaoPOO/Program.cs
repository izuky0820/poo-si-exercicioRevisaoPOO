namespace revisaoPOO {
    /// <summary>
    /// Escreva um programa que receba três valores inteiros, A, B e C. Este programa deve:
    /// - calcular o produto dos números ímpares entre o menor e o maior número dos três lidos, incluindo ambos;
    /// - responder quais são os números divisíveis pelo menor número na faixa entre os dois maiores, incluindo ambos.
    /// </summary>
    
    internal class Program
    {
        const int QuantValores = 3;

        static int[] LerValores() {
            int[] valores = new int[QuantValores];
            Console.Clear();
            Console.WriteLine($"Você precisará digitar {QuantValores} para a realização dos cálculos:");
            for (int i = 0; i < QuantValores; i++) {
                Console.Write($"Digite o {i+1}º valor: ");
                valores[i] = int.Parse(Console.ReadLine());
            }
            return valores;
        }
        static int CalcularProdutoDosImpares(int[] valores)
        {
            int produto = 0;

            if (valores[0] % 2 == 1)
            {
                produto = valores[0];
            }
            else { produto = valores[0] + 1; }

            for (int i = produto; i <= valores[2]; i += 2)
            {
                produto *= i;

            }
            return produto;
        }

        static int[] EncontrarDivisiveisPeloMenor(int[] valores)
        {

            int cont = 0;
            for (int i = valores[1]; i <= valores[2]; i++)
            {
                if (i % valores[0] == 0) cont++;
            }

            if (cont == 0) return new int[0];

            int[] final = new int[cont];
            int idx = 0;
            for (int i = valores[1]; i <= valores[2]; i++)
            {
                if (i % valores[0] == 0) final[idx++] = i;
            }

            return final;
        }
        static void ImprimirResposta(int[] valores, int produto, int[] divisiveis)
        {
            Console.WriteLine($"Produto dos ímpares:{produto}");
            Console.WriteLine("Valores divísiveis pelo menor: ");
            for (int i = 0; i < divisiveis.Length; i++) { Console.Write(divisiveis[i] + " "); }
        }


        static void Main(string[] args)
        {
            int produto;
            int[] divisiveis;
            int[] valores = LerValores(); //mudança para demonstração
            Array.Sort(valores);
            produto = CalcularProdutoDosImpares(valores);
            divisiveis = EncontrarDivisiveisPeloMenor(valores);
            ImprimirResposta(valores, produto, divisiveis);

        }
    }
}
