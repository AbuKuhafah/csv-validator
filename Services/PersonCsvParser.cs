using ir_coding_task_csv_validator.Models;
using CsvHelper;
using System.Globalization;

namespace ir_coding_task_csv_validator.Services;

public class PersonCsvParser
{
    public List<Person> Parse(Stream stream)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        return csv.GetRecords<Person>().ToList();
    }
}