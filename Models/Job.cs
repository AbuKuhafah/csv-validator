using CsvHelper.Configuration.Attributes;

namespace ir_coding_task_csv_validator.Models;

public class Job
{
    [Name("job code")]
    public int JobCode { get; set; }

    [Name("job title")]
    public string JobTitle { get; set; } = "";
}