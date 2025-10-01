using System;
using System.Data;
using System.Globalization;
using System.IO;
using Microsoft.Data.SqlClient;
using CsvHelper;
using CsvHelper.Configuration;

class Program
{
    static void Main()
    {
        string connectionString = "Server=localhost\\SQLEXPRESS;Database=CerealDB;Trusted_Connection=True;Encrypt=False;";
        string csvFile = @"C:\Work\DataSets\Cereal\Cereal.csv";
        string tableName = "CerealTable";

        // Step 1: Create table if it doesn't exist
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string createTableSql = $@"
IF OBJECT_ID('{tableName}', 'U') IS NULL
BEGIN
    CREATE TABLE {tableName} (
        Id UNIQUEIDENTIFIER PRIMARY KEY,
        name NVARCHAR(255),
        mfr NVARCHAR(255),
        type NVARCHAR(255),
        calories INT,
        protein INT,
        fat INT,
        sodium INT,
        fiber FLOAT,
        carbo FLOAT,
        sugars INT,
        potass INT,
        vitamins INT,
        shelf INT,
        weight FLOAT,
        cups FLOAT,
        rating FLOAT
    )
END";
            using (SqlCommand cmd = new SqlCommand(createTableSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }

        // Step 2: Prepare DataTable
        DataTable table = new DataTable();
        table.Columns.Add("Id", typeof(Guid));
        table.Columns.Add("name", typeof(string));
        table.Columns.Add("mfr", typeof(string));
        table.Columns.Add("type", typeof(string));
        table.Columns.Add("calories", typeof(int));
        table.Columns.Add("protein", typeof(int));
        table.Columns.Add("fat", typeof(int));
        table.Columns.Add("sodium", typeof(int));
        table.Columns.Add("fiber", typeof(double));
        table.Columns.Add("carbo", typeof(double));
        table.Columns.Add("sugars", typeof(int));
        table.Columns.Add("potass", typeof(int));
        table.Columns.Add("vitamins", typeof(int));
        table.Columns.Add("shelf", typeof(int));
        table.Columns.Add("weight", typeof(double));
        table.Columns.Add("cups", typeof(double));
        table.Columns.Add("rating", typeof(double));

        // Step 3: Read CSV with CsvHelper
        var config = new CsvConfiguration(new CultureInfo("da-DK"))
        {
            Delimiter = ";",
            HasHeaderRecord = true
        };

        using (var reader = new StreamReader(csvFile))
        using (var csv = new CsvReader(reader, config))
        {
            csv.Read();
            csv.ReadHeader();
            csv.Read(); // skip type row

            while (csv.Read())
            {
                table.Rows.Add(
                    Guid.NewGuid(),                 // Id
                    csv.GetField("name"),
                    csv.GetField("mfr"),
                    csv.GetField("type"),
                    csv.GetField<int>("calories"),
                    csv.GetField<int>("protein"),
                    csv.GetField<int>("fat"),
                    csv.GetField<int>("sodium"),
                    csv.GetField<double>("fiber"),
                    csv.GetField<double>("carbo"),
                    csv.GetField<int>("sugars"),
                    csv.GetField<int>("potass"),
                    csv.GetField<int>("vitamins"),
                    csv.GetField<int>("shelf"),
                    csv.GetField<double>("weight"),
                    csv.GetField<double>("cups"),
                    csv.GetField<double>("rating")
                );
            }
        }

        // Step 4: Bulk copy with explicit column mappings
        using (SqlConnection conn = new SqlConnection(connectionString))
        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(conn))
        {
            bulkCopy.DestinationTableName = tableName;

            // Explicit column mapping
            bulkCopy.ColumnMappings.Add("Id", "Id");
            bulkCopy.ColumnMappings.Add("name", "name");
            bulkCopy.ColumnMappings.Add("mfr", "mfr");
            bulkCopy.ColumnMappings.Add("type", "type");
            bulkCopy.ColumnMappings.Add("calories", "calories");
            bulkCopy.ColumnMappings.Add("protein", "protein");
            bulkCopy.ColumnMappings.Add("fat", "fat");
            bulkCopy.ColumnMappings.Add("sodium", "sodium");
            bulkCopy.ColumnMappings.Add("fiber", "fiber");
            bulkCopy.ColumnMappings.Add("carbo", "carbo");
            bulkCopy.ColumnMappings.Add("sugars", "sugars");
            bulkCopy.ColumnMappings.Add("potass", "potass");
            bulkCopy.ColumnMappings.Add("vitamins", "vitamins");
            bulkCopy.ColumnMappings.Add("shelf", "shelf");
            bulkCopy.ColumnMappings.Add("weight", "weight");
            bulkCopy.ColumnMappings.Add("cups", "cups");
            bulkCopy.ColumnMappings.Add("rating", "rating");

            conn.Open();
            bulkCopy.WriteToServer(table);
        }

        Console.WriteLine("CSV imported successfully with GUID Ids!");
    }
}
