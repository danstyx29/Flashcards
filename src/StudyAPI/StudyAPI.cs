// using: https://learn.microsoft.com/en-us/dotnet/api/system.net.httplistener?view=net-8.0
// 
// example use of CURL for command line testing: https://reqbin.com/req/c-d4os3720/curl-put-example
// Use of 'using' : https://stackoverflow.com/questions/69068974/streamreader-with-using-statement-difference
// https://stackoverflow.com/questions/7552297/does-using-var-connection-new-sqlconnectionconnectionstring-still-close
//
// Needs "dotnet add package MySqlConnetor" for db connectivity.
//

using System.Net;
using System.Text.Json;

public class StudyAPI : APIBase
{
    private readonly string dbConnectionString;
    private SessionLibrary sessionLibrary = new();

    public StudyAPI(string? dbConnectionString = null)
    {
        this.dbConnectionString = dbConnectionString ?? DatabaseConfig.GetConnectionString();
    }

    protected override void DoPost(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("StudyAPI->Post");

        // Get content JSON document from request. COnvert to Dictionary. Return error repsonse if not valid.
        using StreamReader reader = new(request.InputStream, request.ContentEncoding);
        string content = reader.ReadToEnd();
        Dictionary<string, string> contentMap = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
        if (contentMap == null)
        {
            sendResponse(response, "Bad session request: invalid content.",
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        // Extract user and deck name from request content. Check for empty or null.
        string user = contentMap["user"];
        string deckName = contentMap["deckName"];
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(deckName))
        {
            sendResponse(response, "Bad session request: supply user and deck name.",
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        // Retrieve session from Session Library 
        ISession session = sessionLibrary.getSession(user, deckName);
        if (session == null)
        {
            // No session in cache (memory or db). Ask Session Library to Create and initialise.
            session = sessionLibrary.addSession(user, deckName);
            if (session == null)
            {
                // Creating session in db failed. Likely due to user not existing
                sendResponse(response, "Bad session request.",
                             HttpStatusCode.OK, errorResponseStatus);
                return;
            }
        }
     
        // Build response data.
        var responseMap = new ResponseMap()
        {
            nextFlashcard = session.getNextFlashcard(),
            sessionState = session.GetProgressStatus()
        };
        string jsonResponse = JsonSerializer.Serialize(responseMap);
        Console.WriteLine("Flashcard: " + jsonResponse);

        sendResponse(response, jsonResponse, HttpStatusCode.OK, okResponseStatus);
    }

    protected override void DoGet(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("StudyAPI->Get");

        string? deckName = request.QueryString["deckName"];
        string? user = request.QueryString["user"];
        string? list = request.QueryString["list"];

        if (!string.IsNullOrEmpty(list))
        {
            string json = sessionLibrary.getSessionsForUser(user);
            sendResponse(response, json, HttpStatusCode.OK, okResponseStatus);
            return;
        }

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(deckName))
        {
            sendResponse(response, "deck not found for user. " + deckName + " " + user,
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        ISession session = sessionLibrary.getSession(user, deckName);
        if (session == null)
        {
            sendResponse(response, "deck not found for user. " + deckName + " " + user,
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        Flashcard? flashcard = session.getNextFlashcard();
        if (flashcard == null)
        {
            sendResponse(response, "Error in session.", HttpStatusCode.OK, errorResponseStatus);
        }
        else
        {
            sendResponse(response, JsonSerializer.Serialize(flashcard), HttpStatusCode.OK, okResponseStatus);
        }
    }

    // Class used to build response data and convert to JSON.
    private class ResponseMap
    {
        public Flashcard nextFlashcard { get; set; }
        public ProgressStatus sessionState { get; set; }
    }

    protected override void DoPut(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine("StudyAPI->Put");
        using StreamReader reader = new(request.InputStream, request.ContentEncoding);
        string content = reader.ReadToEnd();
        Console.WriteLine("request content: " + content);

        Dictionary<string, string> contentMap = JsonSerializer.Deserialize<Dictionary<string, string>>(content);
        if (contentMap == null)
        {
            sendResponse(response, "Bad result submit: no content",
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        string user = contentMap["user"];
        string deckName = contentMap["deckName"];
        string result = contentMap["result"];

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(deckName) || string.IsNullOrEmpty(result))
        {
            sendResponse(response, "Bad result submit: supply user, deck name and result.",
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }

        ISession session = sessionLibrary.getSession(user, deckName);
        if (session == null)
        {
            sendResponse(response, "Bad result submit: no session for " + user + " " + deckName,
                         HttpStatusCode.OK, errorResponseStatus);
            return;
        }
        else
        {
            session.submitResponse(Convert.ToBoolean(result));
            sessionLibrary.updateSession(session, user);
            Console.WriteLine(JsonSerializer.Serialize(session));
        }

        // Return next card and session progress summary.
        var responseMap = new ResponseMap()
        {
            nextFlashcard = session.getNextFlashcard(),
            sessionState = session.GetProgressStatus()
        };

        string jsonResponse = JsonSerializer.Serialize(responseMap);
        Console.WriteLine("Flashcard: " + jsonResponse);
        Console.WriteLine();

        sendResponse(response, jsonResponse, HttpStatusCode.OK, okResponseStatus);
    }

    protected override void DoDelete(HttpListenerRequest request, HttpListenerResponse response)
    {
        Console.WriteLine(this.GetType().Name + "->Delete");
    }

    static void Main(string[] args)
    {
        StudyAPI api = new();
        api.ProcessRequests("http://localhost:8007/study/");
    }
}
