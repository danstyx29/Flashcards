// The session class manages a users interaction with a specific deck.
// 
// It provides an interface to get flashcards in a sequence and to accept a response as to
// the users correct understanding. i.e if the user decides they correctly understood the 
// question on the card, they will submit true.
// 
// A session defines an algorithm which will work through the cards in a deck using a
// variation of a spaced-repitition algorithm, similar to the Leitner System. The value sin the list 'queueIndexArray' 
// can be adjusted to tweak the repetition frequencies.
//
// In addition it provides the status of the user's progress.
//
// Class Member Variables
//
// deck - the specific deck for this session.
// queues - a list of flascard queues which is used by the spaced-reptition algorithms.
// numberOfQueues - the number of queues used by the algorithm that can be specified in the session constructor.
// maxFirstQueueSize - defines the initial number of cards that will be read into the deck from the queues mechanism
// currentDeckIndex  - holds the current position in the deck for drawing cards.
// deckFinished - a flag to show when all cards have been drained from the deck.
// currentCard - the currently selected flashcard which is maintained between inital selection and subsequent result submission.
// queueIndexArray - the queue index array defines the order in which the algorithm takes flashcards from initial study to full understanding.
// queueIndexNumber - the current position in the queue index array
// currentQueueNumber - the current queue used for card retrieval
// batchSize - cards are read from the current queue up to a batch size
// batchCount - current count through the current batch
// deckSize - stores size of deck steet in initialise method.

using System.Text.Json;

public class Session : ISession
{
    // All attributes are public to allow Json serialisation.
    // This is not ideal ad goes against encapsulation. The System.Text.Json requires this.
    //
    public Deck deck { get; set; }
    public List<Queue<int>> queues { get; set; }
    public int numberOfQueues { get; set; } = 5;
    public int maxFirstQueueSize { get; } = 20;
    public int currentDeckIndex { get; set; } = 1;
    public bool deckFinished { get; set; } = false;
    public Flashcard? currentCard { get; set; } = null;

    // the queue index array defines the order in which the algorithm takes flashcards from initial 
    // study to full understanding. The values in the list can be changed to adjust the repetition intervals.
    public int[] queueIndexArray { get; } = [1, 1, 1, 2, 1, 1, 3, 2, 1, 1, 4, 1, 3, 1, 2, 1,
                                              1, 1, 5, 4, 1, 1, 3, 2, 1, 1, 2];

    public int queueIndexNumber { get; set; } = 0;
    public int currentQueueNumber { get; set; } = 1;
    public int batchSize { get; set; } = 5;
    public int batchCount { get; set; } = 0;
    public int deckSize { get; set; } = 0;

    // session constructor, takes the deck to be used, specifies the number of queues to
    // be used by the repetition algorithm and the number of cards initially read from the
    // deck into the algorithm.
    public Session(Deck deck, int numberOfQueues = 5, int maxFirstQueueSize = 20)
    {
        // store parameters in class attribute
        this.deck = deck;
        deckSize = deck.getSize();
        this.numberOfQueues = numberOfQueues;
        this.maxFirstQueueSize = maxFirstQueueSize;
    }

    public void initialise()
    {
        // instantiate list of queues of the specified size,
        // and instantiate each queue in the list
        queues = new List<Queue<int>>();
        for (int i = 1; i <= numberOfQueues; i++)
        {
            queues.Add(new Queue<int>());
        }

        // initial population of first queue
        Console.WriteLine("initial load ...");
        /*
        while (currentDeckIndex <= maxFirstQueueSize)
        {
            queues[0].Enqueue(deck.getCardIndexAt(currentDeckIndex));
            this.currentDeckIndex += 1;
            if (currentDeckIndex > deck.getSize())
            {
                deckFinished = true;
                break;
            }
        }
        */
        readBatchFromDeck(maxFirstQueueSize);

        // initialise the starting queue from the first element of the queue index array.
        currentQueueNumber = queueIndexArray[0];
    }

    // adjusts which queue is currently being used to draw flashcards
    // Uses the batch count to determine when to move on to the next queue and handles
    // the boundary condition at the end of the queue index array.
    // this method is recursive to cope with empty queues which are skipped.
    // the assumption is that there will always be at least 1 empty queue meaning the
    // recursion will always stop.
    private void AdjustQueue()
    {
        if ((batchCount == batchSize) ||
            (batchCount == queues[currentQueueNumber - 1].Count) ||
            (queues[currentQueueNumber - 1].Count == 0))
        {
            if (queueIndexNumber == (queueIndexArray.Length - 1))
            {
                queueIndexNumber = 0;
            }
            else
            {
                queueIndexNumber += 1;
            }
            currentQueueNumber = queueIndexArray[queueIndexNumber];

            batchCount = 0;
            AdjustQueue();
        }
    }

    //Reads a batch of cards from the deck into queue zero.
    private void readBatchFromDeck(int numberToRead)
    {
        if (!deckFinished)
        {
            for (int i = 0; i < numberToRead; i++)
            {
                queues[0].Enqueue(deck.getCardIndexAt(currentDeckIndex));
                currentDeckIndex += 1;
                if (currentDeckIndex > deck.getSize())
                {
                    deckFinished = true;
                    break;
                }
            }
        }

    }

    // fetches the next card from the queues list, and increments batchCount
    // note that the Dequeue function removes the card from the list.
    //
    // Returns
    //    the flashcard at the front of hte current queue.
    //
    public Flashcard? getNextFlashcard()
    {
        if (queues[currentQueueNumber - 1].Count == 0)
            return null;

        // the card is 'peeked' from the queue. It remains in this queue until user result
        // is submitted when it is moved forwards or backwards in the queue list.
        //
        currentCard = deck.getCardById(queues[currentQueueNumber - 1].Peek());
        batchCount += 1;
        return currentCard;
    }

    // user response of true or false respresenting their correct understanding,
    // determines whether the answered card will be moved up or down a queue 
    public void submitResponse(bool result)
    {
        // Work out which queue the current card should be moved to. to next or
        //previous depending on user submit result allowing for first and last queues.
        //
        int targetQueueNumber = currentQueueNumber;
        if (result && (currentQueueNumber < numberOfQueues))
        {
            targetQueueNumber += 1;
        }
        else if (!result && (currentQueueNumber > 1))
        {
            targetQueueNumber -= 1;
        }

        // If new target queue is different to current movce from current to target.
        //
        if (currentQueueNumber != targetQueueNumber)
        {
            queues[currentQueueNumber - 1].Dequeue();
            queues[targetQueueNumber - 1].Enqueue(currentCard.id);
        }

        // No current card until next 'getNextCard'.
        currentCard = null;

        // add comment.
        AdjustQueue();

        // if the first queue is empty  then read a further batch of cards from the deck.
        //
        if (queues[0].Count == 0)
        {
            readBatchFromDeck(batchSize);
        }

    }

    // Caclulate a 'complete' contribution for cards in this queue. Cards in last queue will score full percentage.
    // Cards in previous queues have their percentage multiplied by the fraction queueNumber/numberOfQueues.
    // 
    private int calculatePercentageCompeleteForQueue(int queueNumber, int queueCount, int deckSize)
    {
        // Check for divide by zero error.
        // Percentage of total that is in this queue.
        // Multiply by fraction to reduce influence on complete score.
        if ((deckSize == 0) || numberOfQueues == 0 || (queueNumber == 1))
            return 0;
        else
        {
            float actualPercentage = (((float) queueCount / deckSize) * 100) * ((float) (queueNumber) / numberOfQueues);
            return (int) actualPercentage; //decimal places removed.
        }
    }

    // Caclulcates an approximation for how compelte the study session is. Due to the nature of the 
    // algorithm, it is not an exact number. The method is that cards in each queue contribute to the
    // total completion. Cards in first queue contribute zero, cards in the final queue count as a
    // full percentage complete. cards in other queues contribute a fractional amount.
    private int calculatePercentageComplete()
    {
        int percentageComplete = 0;
        for (int queue = 1; queue <= numberOfQueues; queue++)
        {
            percentageComplete += calculatePercentageCompeleteForQueue(queue, queues[queue - 1].Count, deckSize);
        }
        return percentageComplete;
    }

    
    public ProgressStatus GetProgressStatus()
    {
        var progressStatus = new ProgressStatus
        {
            Total = deck.getSize(),
            PercentageComplete = calculatePercentageComplete(),
            DeckRemaining = deck.getSize() - (currentDeckIndex - 1), // currentDeckIndex points to next card 
            queue1number = queues[0].Count,
            queue2number = queues[1].Count,
            queue3number = queues[2].Count,
            queue4number = queues[3].Count,
            queue5number = queues[4].Count,
            currentQueue = currentQueueNumber
        };
        return progressStatus;
    }

    public string getDeckName()
    {
        return deck.name;
    }

    // trace printing, showing all data on which queues are full or empty and the batch size and count
    public string ToString()
    {
        string output = "++++++++++++++++++++++++++++++++++++\n";
        output += "deck name: " + deck.name + "\n" +
              "number of queues: " + numberOfQueues +
              " max first queue size: " + maxFirstQueueSize + "\n" +
              " current queue number: " + currentQueueNumber + "\n" +
              " batch count: " + batchCount + " batch size: " + batchSize + "\n";

        for (int i = 0; i < numberOfQueues; i++)
        {
            output += " " + queues[i].Count;
        }
        output += "\n-----------------------------------\n";

        return output;
    }
}