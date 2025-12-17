using System.Net;

abstract public class APIBase
{
    // Status messages to use by sub classes for HTTP responses.
    protected string errorResponseStatus { get; } = "bad request";
    protected string okResponseStatus { get; } = "OK";

    public void ProcessRequests(string url)
    {
        using HttpListener listener = new();
        listener.Prefixes.Add(url);
        listener.Start();
        Console.WriteLine(this.GetType() + "->ProcessRequests Listening...");

        while (true)
        {
            HttpListenerContext listenerContext = listener.GetContext();
            HttpListenerRequest request = listenerContext.Request;
            HttpListenerResponse response = listenerContext.Response;
            Console.WriteLine(this.GetType() + "->ProcessRequests: HTTP method - " + request.HttpMethod);

            try
            {
                // Required to enable 'cross origin' requests. i.e. requests from othe hosts/ports.
                DoCorsStuff(response);

                if (request.HttpMethod.Equals("GET"))
                {
                    DoGet(request, response);
                }
                else if (request.HttpMethod.Equals("POST"))
                {
                    DoPost(request, response);
                }
                else if (request.HttpMethod.Equals("PUT"))
                {
                    DoPut(request, response);
                }
                else if (request.HttpMethod.Equals("DELETE"))
                {
                    DoDelete(request, response);
                }
                else if (request.HttpMethod.Equals("OPTIONS"))
                {
                    // Part of CORS processing.
                    DoOptions(request, response);
                }
                else
                {
                    response.StatusCode = 405;
                    response.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Request failed: " + ex.Message);
                sendResponse(response, "Request failed.", HttpStatusCode.OK, errorResponseStatus);
            }
        }
    }

    // This is required to enable access to API from other IP adresses
    private void DoCorsStuff(HttpListenerResponse response)
    {
        response.AddHeader("Access-Control-Allow-Origin", "*");
        response.AddHeader("Access-Control-Allow-Methods", "GET, POST, PUT, DELETE, OPTIONS");
        response.AddHeader("Access-Control-Allow-Headers", "Content-Type, Accept, X-Requested-With");
        response.AddHeader("Access-Control-Max-Age", "1728000");
    }

    private void DoOptions(HttpListenerRequest request, HttpListenerResponse response)
    {
        response.StatusCode = 200; //HttpStatusCode.OK;
        response.OutputStream.Close();
    }

    // Status message to use by sub classes for HTTP error responses.
    protected string getErrorResponseStatus()
    {
        return errorResponseStatus;
    }

    protected void sendResponse(HttpListenerResponse response, string responseText,
                              HttpStatusCode statusCode, string statusDescription)
    {
        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(responseText);
        response.ContentLength64 = buffer.Length;
        System.IO.Stream output = response.OutputStream;
        output.Write(buffer, 0, buffer.Length);
        response.StatusCode = (int)statusCode;
        response.StatusDescription = statusDescription;
        output.Close();
    }

    // These methods must be implemented by sub classes to make a CRUD based REST API.

    // Create
    protected abstract void DoPost(HttpListenerRequest request, HttpListenerResponse response);

    // Retreive
    protected abstract void DoGet(HttpListenerRequest request, HttpListenerResponse response);

    // Update
    protected abstract void DoPut(HttpListenerRequest request, HttpListenerResponse response);

    // Delete
    protected abstract void DoDelete(HttpListenerRequest request, HttpListenerResponse response);
}