// Use of 'using' : https://stackoverflow.com/questions/69068974/streamreader-with-using-statement-difference
// https://stackoverflow.com/questions/7552297/does-using-var-connection-new-sqlconnectionconnectionstring-still-close
//
// Needs "dotnet add package MySqlConnetor" for db connectivity.
//

using System.Net;         // For HttpListener
using MySqlConnector;     // Database connector
using System.Text.Json;

public class DeckAPI : APIBase
{
    private readonly string connectionString;

    public DeckAPI(string? connectionString = null)
    {
        this.connectionString = connectionString ?? DatabaseConfig.GetConnectionString();
    }

    private Dictionary<string, string> getDeckFromReader(MySqlDataReader dbReader)
    {
        Dictionary<string, string> result = new();
        result.Add("id", dbReader["id"].ToString());
        result.Add("name", dbReader["name"].ToString());
        result.Add("description", dbReader["description"].ToString());
        result.Add("owner", dbReader["username"].ToString());

        return result;
    }

    // Query decks from the database. Constructs an SQL statment using paramters adds
    // parts to 'WHERE' bit depending if parameters are null. name and owner are exact matches
    // but description uses 'like' to match and description containing paramter value.
    // Paramters:
    //     name - deck name
    //     description - deck description
    //     owner - string value for owner
    // Returns: JSON represetnation of decks
    private string queryDecksByAll(string name, string description, string owner)
    {
        // Query string to get deck  from deck table joined with user table to get username from user.id
        string queryString = "SELECT d.*, u.username FROM deck d, user u WHERE" + 
                             " d.owner=u.id"
                + (string.IsNullOrEmpty(name) ? "" 
                                              : " AND d.name='" + name + "'")
                + (string.IsNullOrEmpty(description) ? "" 
                                                     : " AND d.description like '%" + description + "%'")
                + (string.IsNullOrEmpty(owner) ? "" 
                                               : " AND u.username='" + owner + "'");

        Console.WriteLine("queryString: " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();

        List<Dictionary<string, string>> results = [];
        MySqlCommand command = new(queryString, connection);
        MySqlDataReader dbReader = command.ExecuteReader();
        while (dbReader.Read())
        {
            Dictionary<string, string> result = getDeckFromReader(dbReader);
            results.Add(result);
        }

        string json = JsonSerializer.Serialize(results);
        Console.WriteLine(json);
        return json;
    }

    // Query single deck from the database. 
    private string queryDeckById(int id)
    {
        // Query string to get deck  from deck table joined with user table to get username from user.id
        string queryString = "SELECT d.*, u.username FROM deck d, user u WHERE d.owner=u.id and d.id=" + id;
        Console.WriteLine("queryString: " + queryString);

        using MySqlConnection connection = new(connectionString);
        connection.Open();

        MySqlCommand command = new(queryString, connection);
        MySqlDataReader dbReader = command.ExecuteReader();
        if (dbReader.HasRows)
        {
            dbReader.Read();
            Dictionary<string, string> result = getDeckFromReader(dbReader);
            string json = JsonSerializer.Serialize(result);
            Console.WriteLine(json);
            return json;
        }
        else
        {
            // return json string for empty result.
            return JsonSerializer.Serialize(new Dictionary<string, string>());
        }

    }

    protected override void DoPost(HttpListenerRequest request, HttpListenerResponse response)
    {
        using StreamReader reader = new(request.InputStream, request.ContentEncoding);
        string content = reader.ReadToEnd();
        Console.WriteLine("post data is : " + content);
        Deck deck = JsonSerializer.Deserialize<Deck>(content);

        if (deck == null)
        {
            Console.WriteLine("DeckAPI->doPost: cant create deck.: ");
            sendResponse(response, "cant create deck.", HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        using MySqlConnection connection = new(connectionString);
        connection.Open();

        string queryString = "INSERT INTO DECK VALUES (NULL, '" 
        + deck.name 
        + "','" 
        + deck.description 
        + "',(SELECT id FROM user WHERE username='admin'))";
        
        Console.WriteLine("query string : " + queryString);

        MySqlCommand command = new(queryString, connection);

        command.ExecuteNonQuery();

        sendResponse(response, "Deck created successfully.", HttpStatusCode.OK, okResponseStatus);
    }

    protected override void DoGet(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("DeckAPI->DoGet");
        String responseData;

        string id = request.QueryString["id"];
        if (id != null)
        {
            responseData = queryDeckById(Int32.Parse(id));
        }
        else
        {
            string name = request.QueryString["name"];
            string description = request.QueryString["description"];
            string owner = request.QueryString["owner"];
            responseData = queryDecksByAll(name, description, owner); // handles null values for parameters.
        }

        sendResponse(response, responseData, HttpStatusCode.OK, okResponseStatus);
    }

    private class RequestData()
    {
        public string deckName { get; set; }
        public List<string> flashcardIds { get; set; }
    }

    private bool addCardsToDeck(RequestData requestData)
    {
        if (requestData == null)
        {
            return false;
        }

        String deckId; // From db using deck name in request. Used to insert flashcards into deck.

        // Read deckId from the db. Do it once here to use for each flashcard insert.
        using MySqlConnection connectionOne = new(connectionString);
        connectionOne.Open();

        // Get deck id from deckName in reqeust data.
        string queryString = "SELECT id FROM deck WHERE name='" + requestData.deckName + "'";
        MySqlCommand command = new(queryString, connectionOne);
        MySqlDataReader dbReader = command.ExecuteReader();
        if (dbReader.HasRows)
        {
            dbReader.Read();
            deckId = dbReader["id"].ToString();
        }
        else
        {
            Console.WriteLine("addCardsToDeck: no deck found for request: " + requestData.deckName);
            return false;
        }

        // Insert each flashcard into the deck.
        using MySqlConnection connectionTwo = new(connectionString);
        connectionTwo.Open();
        foreach (string flashcardId in requestData.flashcardIds)
        {
            queryString = "INSERT INTO deckEntry VALUES ("
                           + (deckId) + ","
                           + "'" + flashcardId + "')";
            Console.WriteLine("query string = " + queryString);
            MySqlCommand insertCommand = new(queryString, connectionTwo);
            insertCommand.ExecuteNonQuery();
        }

        return true;
    }

    private bool updateDeckDetails(Dictionary<string, string> deckData)
    {
        if (deckData == null)
        {
            return false;
        }

        using MySqlConnection connection = new(connectionString);
        connection.Open();

        string queryString = "UPDATE deck SET " +
                       "name = '" + deckData["name"] + "'," +
                       "description = '" + deckData["description"] + "'," +
                       "owner = (SELECT id FROM user WHERE username='" + deckData["owner"] + "') " +
                       "WHERE id=" + deckData["id"];
        Console.WriteLine("query string = " + queryString);

        MySqlCommand cmd = new(queryString, connection);
        cmd.ExecuteNonQuery();

        return true;
    }

    protected override void DoPut(HttpListenerRequest request, HttpListenerResponse response)
    {
        // get put request data.
        using StreamReader requestReader = new(request.InputStream, request.ContentEncoding);
        string content = requestReader.ReadToEnd();
        Console.WriteLine(content);

        // Split URL into parts to look for additional commands.
        string[] urlParts = request.RawUrl.Split('/');
        if (urlParts.Length > 2) // "/deck" splits into 2 pieces "" and "deck". "/dec/add" has a third piece "add"
        {
            Console.WriteLine("DoPut:-" + urlParts[0] + "-" + urlParts[1] + "-" + urlParts[2]);
            if (urlParts[2].Equals("add"))
            {
                RequestData requestData = JsonSerializer.Deserialize<RequestData>(content);
                if (!addCardsToDeck(requestData))
                {
                    sendResponse(response, "deck not found.", HttpStatusCode.OK, errorResponseStatus);
                }
            }
        }
        else
        {
            Dictionary<string, string> deckData = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
            if (!updateDeckDetails(deckData))
            {
                sendResponse(response, "No request data.", HttpStatusCode.OK, errorResponseStatus);
            }
        }

        sendResponse(response, "deck updated successfully.", HttpStatusCode.OK, okResponseStatus);
    }


    protected override void DoDelete(HttpListenerRequest request, HttpListenerResponse response)
    {
        sendResponse(response, "No deck deleted.", HttpStatusCode.OK, okResponseStatus);
    }

    static void Main(string[] args)
    {
        DeckAPI api = new();
        api.ProcessRequests("http://localhost:8005/");
    }
}
