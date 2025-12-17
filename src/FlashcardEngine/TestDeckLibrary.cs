public class TestDeckLibrary
{
    public TestDeckLibrary()
    {
        Deck deck = new("m");

        for (int i = 1; i < 44; i++)
        {
            deck.addCard(new Flashcard(i, "Maths", "2+2", "text", "4", "text", "addition,simple", "0"));
        }

        decks.Add(deck.name, deck);
    }

    public Dictionary<string, Deck> decks = new();

    public Deck getDeck(string name)
    {
        if (!decks.ContainsKey(name))
        {
            return null;
        }
        else
        {
            return decks[name];
        }
    }
}