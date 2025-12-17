public class Deck
{
    public int id { get; set; }
    public string name { get; set; }
    public string description { get; set; }
    public string owner { get; set; }
    public Dictionary<int, Flashcard> cards = new();

    public Deck()
    {
    } 
    
    public Deck(string name)
    {
        this.name = name;
    }
    
    public Deck(string name, string description, string owner)
    {
        this.name = name;
        this.description = description;
        this.owner = owner;
    }
    
    public void addCard(Flashcard card)
    {
        cards.Add(card.id, card);
    }

    public int getCardIndexAt(int index)
    {
        if (index > cards.Count)
        {
            return -1;
        }
        else
        {
            return cards.ElementAt(index - 1).Key;
        }
    }

    public Flashcard getCardById(int flashcardId)
    {
        return cards[flashcardId];
    }

    public void toString() // for debugging
    {
        foreach (var card in cards)
        {
            Console.WriteLine(card.Value.ToString());
        }
    }

    public int getSize()//returns the size of cards list
    {
        return cards.Count();
    }
}