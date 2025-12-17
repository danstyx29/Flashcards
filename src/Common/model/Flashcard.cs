public class Flashcard
{
    public int id { get; set; }
    public string subject { get; set; }
    public string question { get; set; }
    public string questionType { get; set; }
    public string answer { get; set; }
    public string answerType { get; set; }
    public string tags { get; set; }
    public string owner { get; set; }
    public DateTime? creationDate { get; set; }

    public Flashcard()
    {
        this.id = 0;
        this.subject = "";
        this.question = "";
        this.questionType = "";
        this.answer = "";
        this.answerType = "";
        this.tags = "";
        this.owner = "";
        this.creationDate = DateTime.Now;
    }

    public Flashcard(int id, string subject, string question, string questionType, string answer, string answerType, string tags, string owner)
    {
        this.id = id;
        this.subject = subject;
        this.question = question;
        this.questionType = questionType;
        this.answer = answer;
        this.answerType = answerType;
        this.tags = tags;
        this.owner = owner;
        this.creationDate = DateTime.Now;
    }

    override public string ToString() //concatenation
    {
        return id + " " + creationDate + " " + subject + " " + 
               question + " " + answer + " " + tags + " " + owner;
    }

}