public class TestSession
{
    private bool allPassed { get; set; } = true;

    private interface Test
    {
        public abstract void doTest(ISession session);
    }


    private class Test1 : Test
    {
        public void doTest(ISession session)
        {
            for (int i = 1; i <= 50; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(true);
            }
        }
    }

    private class Test2 : Test
    {
        public void doTest(ISession session)
        {
            for (int i = 1; i <= session.deck.getSize() - 2; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(true);
            }
        }
    }

    private class Test3 : Test
    {
        public void doTest(ISession session)
        {
            for (int i = 1; i <= 50; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(false);
            }
        }
    }

    private class Test4 : Test
    {
        public void doTest(ISession session)
        {
            // do nothing
        }
    }

    private class Test5 : Test
    {
        public void doTest(ISession session)
        {
            for (int i = 1; i <= 5; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(true);
            }
        }
    }

    private class Test6 : Test
    {
        public void doTest(ISession session)
        {
            // Enough true submissions to move all cards to end. (24 cards in deck)
            for (int i = 1; i <= 120; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(true);
            }
        }
    }

    private class Test7 : Test
    {
        public void doTest(ISession session)
        {
            // Enough true submissions to move all cards to end.
            for (int i = 1; i <= 120; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(true);
            }
            // Enough false submissions to move all back to Q1.
            for (int i = 1; i <= 1000; i++)
            {
                Flashcard card = session.getNextFlashcard();
                session.submitResponse(false);
            }
        }
    }

    private bool runTest(Deck deck, Test test,
                            int targetRemaining,
                            int targetQ1, int targetQ2, int targetQ3,
                            int targetQ4, int targetQ5)
    {
        ISession session = new Session(deck);
        session.initialise();

        test.doTest(session);

        ProgressStatus status = session.GetProgressStatus();

        if ((status.DeckRemaining == targetRemaining) &&
            (status.queue1number == targetQ1) &&
            (status.queue2number == targetQ2) &&
            (status.queue3number == targetQ3) &&
            (status.queue4number == targetQ4) &&
            (status.queue5number == targetQ5))
        {
            Console.WriteLine(test.GetType().Name + ": passed.");
            return true;
        }
        else
        {
            Console.WriteLine(test.GetType().Name + ": failed.");
            allPassed = false;
            return false;
        }
    }

    public static void Main(string[] args)
    {
        TestSession testSession = new TestSession();

        DeckLibrary library = new();

        Console.WriteLine("Running tests ...");

        Deck deck = library.getDeck("Test"); //deck with 4 cards. Less than batch count and initial load.
        int deckSize = deck.getSize();
        testSession.runTest(deck, new Test1(), 0, 0, 0, 0, 0, deckSize);
        testSession.runTest(deck, new Test2(), 0, 2, 2, 0, 0, 0);
        testSession.runTest(deck, new Test3(), 0, deckSize, 0, 0, 0, 0);
        testSession.runTest(deck, new Test4(), 0, deckSize, 0, 0, 0, 0);

        deck = library.getDeck("Capitals"); //deck with >20 cards. 
        deckSize = deck.getSize();
        testSession.runTest(deck, new Test5(), deckSize - 20, 15, 5, 0, 0, 0);
        testSession.runTest(deck, new Test6(), 0, 0, 0, 0, 0, deckSize);
        testSession.runTest(deck, new Test7(), 0, deckSize, 0, 0, 0, 0);


        Console.WriteLine("Complete.\n\n\n");

        if (testSession.allPassed)
        {
            Console.WriteLine("All test passed");
            System.Environment.Exit(1); // return success value to caller.
        }
        else
        {
            Console.WriteLine("Test(s) failed");
            System.Environment.Exit(-1); // return failure value to caller.
        }

    }
}




