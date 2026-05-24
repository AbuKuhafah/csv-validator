using CsvHelper.Configuration.Attributes;

namespace ir_coding_task_csv_validator.Models;

public class Person
{
    [Name("first name")]
    public string? FirstName { get; set; }

    [Name("last name")]
    public string? LastName { get; set; }

    [Name("date of birth")]
    [Format("yyyy-MM-dd")]
    public DateOnly? DOB { get; set; }

    [Name("email")]
    public string? Email { get; set; }

    [Name("phone number")]
    public string? PhoneNumber { get; set; }

    [Name("card number")]
    public string? CardNumber { get; set; }

    [Name("state")]
    public string? State { get; set; }

    [Name("postcode")]
    public string? Postcode { get; set; }

    [Name("job_code")]
    public int? JobCode { get; set; }

    [Name("salary")]
    public string? RawSalary { get; set; }

    [Name("notes")]
    public string? Notes { get; set; }

    [Ignore]
    public string? JobTitle { get; set; }

    [Ignore]
    public decimal Salary => decimal.TryParse(
        RawSalary?.Replace("$", "").Replace(",", "").Trim(), out var result) ? result : 0m;
}