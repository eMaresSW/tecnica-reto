namespace WeightedUniformStrings.Core;

public class WeightedUniformStringSolver
{

    public List<string> WeightedUniformStrings(string s, List<int> queries)
    {
        List<CharacterNumber> characters = addCharacterNumber();

        for (int i = 0; i < s.Length; i++) {
            
        }

        return new List<string>();
    }

    private List<CharacterNumber> addCharacterNumber()
    {
        List<CharacterNumber> characters = new List<CharacterNumber>();
        characters.Add(new CharacterNumber { character = "a", number = 1 });
        characters.Add(new CharacterNumber { character = "b", number = 2 });
        characters.Add(new CharacterNumber { character = "c", number = 3 });
        characters.Add(new CharacterNumber { character = "d", number = 4 });
        characters.Add(new CharacterNumber { character = "e", number = 5 });
        characters.Add(new CharacterNumber { character = "f", number = 6 });
        characters.Add(new CharacterNumber { character = "g", number = 7 });
        characters.Add(new CharacterNumber { character = "h", number = 8 });
        characters.Add(new CharacterNumber { character = "i", number = 9 });
        characters.Add(new CharacterNumber { character = "j", number = 10 });
        characters.Add(new CharacterNumber { character = "k", number = 11 });
        characters.Add(new CharacterNumber { character = "l", number = 12 });
        characters.Add(new CharacterNumber { character = "m", number = 13 });
        characters.Add(new CharacterNumber { character = "n", number = 14 });
        characters.Add(new CharacterNumber { character = "o", number = 15 });
        characters.Add(new CharacterNumber { character = "p", number = 16 });
        characters.Add(new CharacterNumber { character = "q", number = 17 });
        characters.Add(new CharacterNumber { character = "r", number = 18 });
        characters.Add(new CharacterNumber { character = "s", number = 19 });
        characters.Add(new CharacterNumber { character = "t", number = 20 });
        characters.Add(new CharacterNumber { character = "u", number = 21 });
        characters.Add(new CharacterNumber { character = "v", number = 22 });
        characters.Add(new CharacterNumber { character = "w", number = 23 });
        characters.Add(new CharacterNumber { character = "x", number = 24 });
        characters.Add(new CharacterNumber { character = "y", number = 25 });
        characters.Add(new CharacterNumber { character = "z", number = 26 });

        return characters;
    }
    
}

public class CharacterNumber
{
    public string character { get; set; }
    public int number { get; set; }
}
