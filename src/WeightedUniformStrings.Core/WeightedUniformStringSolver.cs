namespace WeightedUniformStrings.Core;

public class WeightedUniformStringSolver
{
    public List<string> WeightedUniformStrings(string s, List<int> queries)
    {

        Dictionary<char, int> dic = new();
        List<string> strings = new();
        var constant = 0;
        for (char c = 'a'; c <= 'z'; c++)
        {
            constant++;
            dic[c] = constant;
        }

        List<int> valores = new();
        char anterior = char.MinValue;
        var acumulado = 0;
        foreach (var l in s)
        {
            int valor = dic[l];
            if (l == anterior)
            {
                valor += acumulado;
                valores.Add(valor);
                acumulado = valor;
            }
            else
            {
                valores.Add(valor);
                acumulado = valor;
            }
            anterior = l;
        }
        foreach (var y in queries)
        {
            if (valores.Contains(y))
            {
                strings.Add("Yes");
            }
            else
            {
                strings.Add("No");
            }
        }

        return strings;
    }
}
