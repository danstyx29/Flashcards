using System.Data;
using MySqlConnector;

public class DeckLibrary
{
    private readonly string connectionString = DatabaseConfig.GetConnectionString();
    private readonly string queryString = @"select 
                                                 f.id,
                                                 f.subject,
                                                 f.question,
                                                 f.question_type,
                                                 f.answer,
                                                 f.answer_type,
                                                 f.tags,
                                                 f.owner
                                            from
                                                 deckEntry de,
                                                 deck d,
                                                 flashcard f
                                            where
                                                 d.name = '{name}'
                                                 and d.id = de.deckId
                                                 and f.id = de.cardId";
    public DeckLibrary()
    {
    }

    public Deck getDeck(string name)
    {
        Deck deck = new(name);

        using (MySqlConnection mysqlconnection = new(connectionString))
        {
            mysqlconnection.Open();

            MySqlCommand cmd = mysqlconnection.CreateCommand();
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 300;
            cmd.CommandText = queryString.Replace("{name}", name);

            MySqlDataReader rdr = cmd.ExecuteReader();
            while (rdr.Read())
            {
                //Console.WriteLine(rdr[0]);
                Flashcard card = new(Convert.ToInt32(rdr[0]), Convert.ToString(rdr[1]),
                                               Convert.ToString(rdr[2]), Convert.ToString(rdr[3]),
                                               Convert.ToString(rdr[4]), Convert.ToString(rdr[5]),
                                               Convert.ToString(rdr[6]), Convert.ToString(rdr[7]));
                deck.addCard(card);
            }
            rdr.Close();

            mysqlconnection.Close();
        }
        return deck;
    }
}
