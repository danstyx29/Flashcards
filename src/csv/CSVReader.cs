// Read tab separated file containing columns for flashcard in this order.
// subject, question, qquestionType, answer, answerType, tags, owner
// questionType and answerType should be a valid value from mediaType table (text, image, video)
// owner should be the username present in the user table.
//

using System.Data;
using MySqlConnector;

public class CSVReader
{
    private string dbConnectionString { get; } = DatabaseConfig.GetConnectionString();
    private Dictionary<string, int> mediaTypes = new(); //media type cache

    public CSVReader()
    {
        getMediaTypes();
    }

    // Load media types into Dictionary for faster performance during file procssing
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

    // main method to process a file. Requires well formatted data in the file specified e.g. NO TABS.
    // Creates a db connection and uses a StreamReader to process file line by line.
    // Splits each row using a tab separator. Inserts a flashcard for each row. If an error occurs while
    // processing a line, the number of completed rows is returned.
    // Paramters:
    //     filename - the file to be processed
    // Returns
    //     a count of the number of processed rows
    //
    public int processCSV(string filename)
    {
        // Open db connection.
        using MySqlConnection mysqlconnection = new MySqlConnection(dbConnectionString);
        mysqlconnection.Open();
        MySqlCommand cmd = mysqlconnection.CreateCommand();
        cmd.CommandType = CommandType.Text;
        cmd.CommandTimeout = 300;

        // Open file
        Console.WriteLine("reading file: " + filename);
        using StreamReader reader = new StreamReader(filename);
        reader.ReadLine(); //read and discard headers

        int lineCount = 0;

        while (!reader.EndOfStream) // loop until end of file.
        {

            string? line = reader.ReadLine();
            if (line == null)
            {
                Console.WriteLine("Error reading line from file: " + filename);
                Console.WriteLine("line count " + lineCount);
                return lineCount; // return rows processed so far.
            }

            // Extract flashcard values from split line.
            string[] values = line.Split('\t');
            String subject = values[0];
            String question = values[1];
            String questionType = values[2];
            String answer = values[3];
            String answerType = values[4];
            String tags = values[5];
            String owner = values[6];

            // Build and execute sql statement.
            cmd.CommandText = "INSERT INTO flashcard VALUES (NULL, '" +
                              question + "'," + mediaTypes[questionType] +
                              ",'" + answer + "'," + mediaTypes[answerType] +
                              ",'" + subject + "','" + tags +
                              "',(SELECT id FROM user WHERE username='" + owner + "')" +
                              ")";
            Console.WriteLine(cmd.CommandText);

            if (cmd.ExecuteNonQuery() != 1)
            {
                // Error processing row.
                Console.WriteLine("Error inserting flashcard into database");
                Console.WriteLine("line from file: " + line);
                Console.WriteLine("line count " + lineCount);
                Console.WriteLine("insert command: " + cmd.CommandText);
                return lineCount; // return rows processed so far.
            };

            lineCount += 1;  // Count succesfully processed line.
        }

        return lineCount;
    }

    static void Main(string[] args)
    {
        // Check correct arguments are supplied (filename)
        if (args.Length < 1)
        {
            Console.WriteLine("no filename specified.");
            System.Environment.Exit(-1); // Error code return -1 indicates failure.
        }

        String filename = args[0];

        CSVReader csvReader = new CSVReader();
        int rowCount = csvReader.processCSV(filename);

        // Print number of rows read.
        Console.WriteLine("Written  " + rowCount + " rows");
    }

}
