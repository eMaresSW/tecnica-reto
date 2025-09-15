namespace WeightedUniformStrings.Core;

public class WeightedUniformStringSolver
{
    public List<string> WeightedUniformStrings(string s, List<int> queries)
    {
        string [] letras = { "a","b","c","d","e","f","g","h","i","j","k","l","m","n","o","p","q","r","s","t","v","w","x","y","z"};

        int val = 0;

       foreach (var item in s)
        {
            val = letras.Where( l => l == item.ToString()  );
            //s[item.ToString()];
            
        }


        return new List<string>();
    }
}
