using CsvHelper;
using ir_coding_task_csv_validator.Models;
using System.Globalization;

namespace ir_coding_task_csv_validator.Services;

public class JobTitleService
{
    private Dictionary<int, string> _jobTitles = [];

    public void Load(Stream stream)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        _jobTitles = csv.GetRecords<Job>().ToDictionary(j => j.JobCode, j => j.JobTitle);
    }

    
    public void ApplyJobTitles(List<Person> persons)
    {
        foreach (var person in persons)
        {
            if (person.JobCode.HasValue && _jobTitles.TryGetValue(person.JobCode.Value, out var title))
            {
                person.JobTitle = title;
            }
                
        }
    }

    public bool IsValidJobCode(int jobCode)
    {
        return _jobTitles.ContainsKey(jobCode);
    } 
}