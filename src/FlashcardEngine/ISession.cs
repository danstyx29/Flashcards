// Session interface to allow the development of different learning algorithms.
public interface ISession
{
    public Deck deck { get; set; }
    public void initialise();
    public Flashcard getNextFlashcard();
    public void submitResponse(bool result); // User response
    public ProgressStatus GetProgressStatus();
}