// Use of 'using' : https://stackoverflow.com/questions/69068974/streamreader-with-using-statement-difference
// https://stackoverflow.com/questions/7552297/does-using-var-connection-new-sqlconnectionconnectionstring-still-close
// Rest API info: https://hevodata.com/learn/react-rest-apis/
// React: https://medium.com/bb-tutorials-and-thoughts/how-to-make-parallel-api-calls-in-react-applications-typescript-version-9ccf84603950
// Needs "dotnet add package MySqlConnetor" for db connectivity.
//

using System.Net;         // For HttpListener
using MySqlConnector;     // Database connector
using System.Text.Json;   // JSON Serializer

class FlashcardAPI : APIBase
{
    private readonly string dbConnectionString; // data base connection string for MySqlConnector
    private Dictionary<string, int> mediaTypes = new(); //media type cache

    public FlashcardAPI(string? dbConnectionString = null)
    {
        this.dbConnectionString = dbConnectionString ?? DatabaseConfig.GetConnectionString();
        getMediaTypes(); // Load media types into memory for quick access.
    }

    override protected void DoPost(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("Post request received.");

        using StreamReader reader = new(request.InputStream, request.ContentEncoding);
        string content = reader.ReadToEnd();
        Console.WriteLine("post data is : " + content);
        Flashcard flashcard = JsonSerializer.Deserialize<Flashcard>(content);

        if (flashcard != null)
        {
            using MySqlConnection connection = new(dbConnectionString);
            connection.Open();
            string queryString = "INSERT INTO flashcard VALUES (null"
                           + ",'" + flashcard.question
                           + "'," + mediaTypes[flashcard.questionType]
                           + ",'" + flashcard.answer
                           + "'," + mediaTypes[flashcard.questionType]
                           + ",'" + flashcard.subject
                           + "','" + flashcard.tags
                           + "'," + flashcard.owner
                           + ")";
            Console.WriteLine("query string = " + queryString);
            MySqlCommand cmd = new(queryString, connection);
            cmd.ExecuteNonQuery();

            sendResponse(response, "Flashcard created successfully.", HttpStatusCode.OK, okResponseStatus);
        }
        else
        {
            sendResponse(response, "No flashcard supplied.", HttpStatusCode.OK, errorResponseStatus);
        }
    }

    override protected void DoGet(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("FlashcardAPI->DoGet");
        string id = request.QueryString["id"];
        string subject = request.QueryString["subject"];
        string tags = request.QueryString["tags"];

        if (!string.IsNullOrEmpty(id))
        {
            string jsonResult = doQueryById(id);
            sendResponse(response, jsonResult, HttpStatusCode.OK, okResponseStatus);
        }
        else if (!string.IsNullOrEmpty(subject) || !string.IsNullOrEmpty(tags))
        {
            string jsonResult = doQueryBySubjectAndTags(subject, tags);
            sendResponse(response, jsonResult, HttpStatusCode.OK, okResponseStatus);
        }
        else
        {
            Console.WriteLine("bad request.");
            sendResponse(response, "Bad request.", HttpStatusCode.OK, errorResponseStatus);
        }
    }

    override protected void DoPut(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("Put request received.");

        using StreamReader reader = new(request.InputStream, request.ContentEncoding);
        string content = reader.ReadToEnd();
        Console.WriteLine("content: " + content);

        Dictionary<string, string> flashcardData = JsonSerializer.Deserialize<Dictionary<string, string>>(content);

        if (flashcardData != null)
        {
            using MySqlConnection connection = new(dbConnectionString);
            connection.Open();
            string queryString = "UPDATE flashcard SET " +
                           "subject = '" + flashcardData["subject"] + "'" +
                           ",question = '" + flashcardData["question"] + "'" +
                           ",answer = '" + flashcardData["answer"] + "'" +
                           ",tags = '" + flashcardData["tags"] + "'" +
                           ",owner = '" + flashcardData["owner"] + "'" +
                           " WHERE id = " + flashcardData["id"];
            Console.WriteLine("query string = " + queryString);
            MySqlCommand cmd = new(queryString, connection);
            cmd.ExecuteNonQuery();

            sendResponse(response, "Flashcard updated successfully.", HttpStatusCode.OK, okResponseStatus);
        }
        else
        {
            sendResponse(response, "No flashcard supplied.", HttpStatusCode.OK, errorResponseStatus);
        }
    }

    override protected void DoDelete(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("Delete request received.");
        Console.WriteLine("Get request received.");
        string id = request.QueryString["id"];
        string subject = request.QueryString["subject"];

        string queryString = "";
        if (!string.IsNullOrEmpty(id))
        {
            queryString = "DELETE FROM flashcard WHERE id=" + id;
        }
        else if (!string.IsNullOrEmpty(subject))
        {
            queryString = "DELETE FROM flashcard WHERE subject=\"" + subject + "\"";
        }
        else
        {
            Console.WriteLine("bad request.");
            sendResponse(response, "Bad request.", HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        Console.WriteLine("query string: " + queryString);
        using MySqlConnection connection = new(dbConnectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);
        cmd.ExecuteNonQuery();

        sendResponse(response, "Deletion completed.", HttpStatusCode.OK, okResponseStatus);
    }

    // Read media type ids from db to be used when creating flashcards.
    // Read once here to speed up.
    private void getMediaTypes()
    {
        using MySqlConnection connection = new(dbConnectionString);
        connection.Open();

        MySqlCommand cmd = new("SELECT * FROM mediaType", connection);
        MySqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            mediaTypes.Add(reader["media_type"].ToString(), reader.GetInt32("id"));
        }
    }

    private Dictionary<string, string> getFlashcardFromReader(MySqlDataReader reader)
    {
        Dictionary<string, string> result = new();

        result.Add("id", reader["id"].ToString());
        result.Add("subject", reader["subject"].ToString());
        result.Add("question", reader["question"].ToString());
        result.Add("questionType", reader["question_type"].ToString());
        result.Add("answer", reader["answer"].ToString());
        result.Add("answerType", reader["answer_type"].ToString());
        result.Add("tags", reader["tags"].ToString());
        result.Add("owner", reader["owner"].ToString());

        return result;
    }

    private string doQueryById(string id)
    {
        string queryString = "SELECT * FROM flashcard WHERE id=" + id;
        string jsonResult = "";

        using MySqlConnection conn = new(dbConnectionString);
        conn.Open();
        MySqlCommand cmd = new(queryString, conn);

        MySqlDataReader reader = cmd.ExecuteReader();
        if (reader.HasRows)
        {
            reader.Read();
            Dictionary<string, string> result = getFlashcardFromReader(reader);
            jsonResult = JsonSerializer.Serialize(result);
            Console.WriteLine("doQueryById: " + jsonResult);
        }

        return jsonResult;
    }

    private string doQueryBySubjectAndTags(string subject, string tags)
    {
        // "WHERE 1=1" always true and ensures coorect syntax for query if no subject or tags.
        string queryString = "SELECT * FROM flashcard WHERE 1=1";

        if (!string.IsNullOrEmpty(subject))
        {
            queryString += "  and subject=\"" + subject + "\"";
        }

        if (!string.IsNullOrEmpty(tags))
        {
            string[] tagList = tags.Split(",");
            foreach (string tag in tagList)  // add a "like" for each tag in list.
            {
                queryString += " and tags like \"%" + tag + "%\"";
            }
        }

        Console.WriteLine("query string: " + queryString);

        using MySqlConnection connection = new(dbConnectionString);
        connection.Open();
        MySqlCommand cmd = new(queryString, connection);
        MySqlDataReader reader = cmd.ExecuteReader();

        List<Dictionary<string, string>> results = new();
        while (reader.Read())
        {
            Dictionary<string, string> result = getFlashcardFromReader(reader);
            results.Add(result);
        }

        string jsonResult = JsonSerializer.Serialize(results);
        Console.WriteLine(jsonResult);
        return jsonResult;
    }

    static void Main(string[] args)
    {
        FlashcardAPI api = new();
        api.ProcessRequests("http://localhost:8006/flashcard/");
    }
}

