using Microsoft.Data.SqlClient;

SqlCommand command = new();
try
{
    command.Cancel();
    Console.WriteLine("Success!");
}
catch (Exception e)
{
    Console.WriteLine(e);
}
