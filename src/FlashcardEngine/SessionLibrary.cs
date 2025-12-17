//https://stackoverflow.com/questions/39155571/how-to-run-net-core-console-application-from-the-command-line

using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.FileProviders;
using MySqlConnector;
using Org.BouncyCastle.Crypto.Operators;     // Database connector
public class SessionLibrary
{
    private readonly string connectionString = DatabaseConfig.GetConnectionString();
    private Dictionary<string, Dictionary<string, ISession>> sessionMap = new();
    private DeckLibrary deckLibrary = new();

    public SessionLibrary()
    {
    }

    public string getSessionsForUser(string user)
    {
        string queryString = "SELECT * FROM session WHERE "
                            + "owner = (SELECT id FROM user WHERE username='" + user + "')";
        Console.WriteLine("query string = " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);
        MySqlDataReader reader = cmd.ExecuteReader();
        List<Dictionary<string, string>> results = new();
        while (reader.Read())
        {
            Dictionary<string, string> result = new();
            ISession session = JsonSerializer.Deserialize<Session>(reader["json"].ToString());
            result.Add("id", reader["id"].ToString());
            result.Add("deckName", reader["deckName"].ToString());
            //result.Add("progressStatus", JsonSerializer.Serialize(session.GetProgressStatus()));
            result.Add("progressStatus", "{}");
            result.Add("lastStudied", reader["lastStudied"].ToString());
            results.Add(result);
        }

        return JsonSerializer.Serialize(results);
    }

    private void addToSessionMap(string user, string deckName, ISession session)
    {
        if (!sessionMap.ContainsKey(user))
        {
            sessionMap.Add(user, new Dictionary<string, ISession>());
        }
        sessionMap[user][deckName] = session;
    }

    public ISession addSession(string user, String deckName)
    {
        Console.WriteLine("SessionCache->addSession");

        ISession session = new Session(deckLibrary.getDeck(deckName));
        session.initialise();

        string queryString = "INSERT INTO session VALUES (NULL,"
                           + "'" + deckName + "',"
                           + "(SELECT id FROM user WHERE username='" + user + "'),"
                           + "'" + JsonSerializer.Serialize(session) + "',"
                           + "'" + DateTime.Now.ToString("yyyy-MM-dd H:mm:ss") + "')";
        Console.WriteLine("query string = " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);

        try
        {
            cmd.ExecuteNonQuery();
            addToSessionMap(user, deckName, session); // DB insert ok, so add to cahce map.
            return session;
        }
        catch (MySqlConnector.MySqlException e)
        {
            return null;
        }
    }

    public ISession getSession(string user, string deckName)
    {
        Console.WriteLine("SessionCache->getSession");

        // Check cache for Session. Return if is present.
        if (sessionMap.ContainsKey(user) && sessionMap[user].ContainsKey(deckName))
        {
            Console.WriteLine("SessionCache: found in cache.");
            return sessionMap[user][deckName];
        }

        // Session is not in the cache so quesry from db
        Console.WriteLine("SessionCache: fetching from db.");
        string queryString = "SELECT json FROM session WHERE "
                           + "deckName = '" + deckName + "'"
                           + " AND "
                           + "owner = (SELECT id FROM user WHERE username='" + user + "')";
        Console.WriteLine("query string = " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);
        MySqlDataReader reader = cmd.ExecuteReader();
        if (reader.HasRows)
        {
            reader.Read();
            string jsonString = reader["json"].ToString();
            Console.WriteLine("json string = " + jsonString);

            ISession session = JsonSerializer.Deserialize<Session>(jsonString);

            Console.WriteLine("SessionCache: fetching deck from db.");
            session.deck = deckLibrary.getDeck(deckName);

            addToSessionMap(user, deckName, session);

            return session;
        }
        else
        {
            return null;
        }
    }

    public void updateSession(ISession session, string user)
    {
        Console.WriteLine("SessionCache->updateSession");

        string queryString = "UPDATE session SET json='"
                           + JsonSerializer.Serialize(session)
                           + "', lastStudied='"
                           + DateTime.Now.ToString("yyyy-MM-dd H:mm:ss")
                           + "' WHERE "
                           + "deckName = '" + session.deck.name + "'"
                           + " AND "
                           + "owner = (SELECT id FROM user WHERE username='" + user + "')";
        Console.WriteLine("query string = " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);
        cmd.ExecuteNonQuery();
    }
}
