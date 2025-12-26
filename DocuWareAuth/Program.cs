using System;
using System.Threading.Tasks;

namespace DocuWareAuth
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("DocuWare OAuth 2.0 Authentication Test");
            Console.WriteLine("----------------------------------------");

            Console.Write("Enter DocuWare Base URL (e.g., https://your-instance.docuware.cloud): ");
            string baseUrl = Console.ReadLine();

            Console.Write("Enter Client ID: ");
            string clientId = Console.ReadLine();

            Console.Write("Enter Client Secret: ");
            string clientSecret = Console.ReadLine();

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.Write("Enter Password: ");
            // Simple password masking
            string password = "";
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, (password.Length - 1));
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();

            var authService = new AuthService();

            try
            {
                Console.WriteLine("\nAuthenticating...");
                string token = await authService.AuthenticateAsync(baseUrl, clientId, clientSecret, username, password);

                if (!string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("\nAuthentication Successful!");
                    Console.WriteLine("Access Token retrieved.");

                    // --- New Section: specific data record creation ---
                    var dwService = new DocuWareService(token);

                    Console.Write("\nEnter File Cabinet ID (GUID): ");
                    string cabinetId = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(cabinetId))
                    {
                        Console.WriteLine("Creating sample data record with table...");

                        // Construct sample data
                        // This is a hardcoded example for demonstration. 
                        // In a real scenario, you'd likely ask for field names/values dynamically.

                        var fields = new System.Collections.Generic.List<DocumentField>();

                        // 1. Add a standard Index Field
                        Console.Write("Enter a value for 'SUBJECT' (or press enter for 'Test Record'): ");
                        string subject = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(subject)) subject = "Test Record";

                        fields.Add(new DocumentField
                        {
                            FieldName = "SUBJECT",
                            Item = subject,
                            ItemElementName = "String"
                        });

                        // 2. Add a Table Field
                        // We'll assume a table field named "LINE_ITEMS" for this tests
                        Console.Write("Enter Table Field Name (e.g., ITEMS): ");
                        string tableName = Console.ReadLine();
                        if (string.IsNullOrWhiteSpace(tableName)) tableName = "ITEMS";

                        var tableData = new TableData();

                        // Row 1
                        var row1 = new TableRow();
                        row1.Column.Add(new DocumentField { FieldName = "DESCRIPTION", Item = "Item 1", ItemElementName = "String" });
                        row1.Column.Add(new DocumentField { FieldName = "AMOUNT", Item = 100.50m, ItemElementName = "Decimal" });
                        tableData.Row.Add(row1);

                        // Row 2
                        var row2 = new TableRow();
                        row2.Column.Add(new DocumentField { FieldName = "DESCRIPTION", Item = "Item 2", ItemElementName = "String" });
                        row2.Column.Add(new DocumentField { FieldName = "AMOUNT", Item = 50.00m, ItemElementName = "Decimal" });
                        tableData.Row.Add(row2);

                        fields.Add(new DocumentField
                        {
                            FieldName = tableName,
                            Item = tableData,
                            ItemElementName = "Table"
                        });

                        try
                        {
                            string docId = await dwService.CreateDataRecordAsync(baseUrl, cabinetId, fields);
                            Console.WriteLine($"\nData record created successfully! ID: {docId}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"\nError creating record: {ex.Message}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("\nFailed to retrieve access token.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nAn error occurred: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
