/*

// Manual test program for Session class.

DeckLibrary library = new();

Console.WriteLine("Enter a deck name");
string choice = Console.ReadLine();

Deck deck = library.getDeck(choice);
if (deck == null)
{
    Console.WriteLine("There is no such deck");
}
else
{
    deck.toString();
    Session session = new(deck, 5, 20);
    Console.WriteLine(session.ToString());

    while (true)
    {
        Flashcard card = session.getNextCard();
        if (card == null)
        {
            Console.WriteLine("Empty deck. Exiting");
            break;
        }
        
        Console.WriteLine(card.question);
        string userInput = Console.ReadLine();

        if (userInput == card.answer)
        {
            session.submitResult(true);
        }
        else
        {
            session.submitResult(false);
        }
        Console.WriteLine(session.ToString());
    }
}
*/





