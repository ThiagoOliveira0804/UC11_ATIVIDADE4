using Xunit;
using Calculadora_IMC_WEB.Services;

namespace Teste_IMC_xUnit;

public class UnitTest1
{
    [Fact]
    public void CalcularIMC()
    {
            //Primeira parte: Arrange (criar o teste)
        var servico = new ImcCalculatorService();
        double peso = 70.0;
        double altura = 1.75;

            //Segunda parte: Act (Ação de testar)
        var resultado = servico.CalcularImc(peso, altura);

            //Terceira parte: Assert (Verificação do teste)
        Assert.Equal(22.87, resultado.Imc);
        if (22.86 == resultado.Imc)
        {
            Console.WriteLine($"O valor esperado era 22.86, o resultado foi {resultado.Imc}");
        }
        else
        {
            Console.WriteLine($"O cabra ruim de matemática o certo era:{resultado.Imc}");
        }
    }

    [Fact]
    public void ObterClassificacao()
    {
        var servico = new ImcCalculatorService();

        double imcTeste = 27.5;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.Equal("Sobrepeso", classificacao);
    }
}
