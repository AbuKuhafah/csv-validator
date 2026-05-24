using ir_coding_task_csv_validator.Models;

namespace ir_coding_task_csv_validator.Services;

public class ValidateService
{
    private readonly PersonCsvParser _personCsvParser;
    private readonly JobTitleService _jobTitleService;

    public ValidateService(PersonCsvParser personCsvParser, JobTitleService jobTitleService)
    {
        _personCsvParser = personCsvParser;
        _jobTitleService = jobTitleService;
    }

    public List<ValidationResult> ValidateAll(Stream csvStream, Stream jobTitleStream)
    {
        var persons = _personCsvParser.Parse(csvStream);

        _jobTitleService.Load(jobTitleStream);
        _jobTitleService.ApplyJobTitles(persons);

        var results = new List<ValidationResult>();

        foreach (var person in persons)
        {
            var warnings = new List<ValidationIssue?>();
            var errors = new List<ValidationIssue?>();

            warnings.Add(ValidateNameLength(person.FirstName, "FirstName"));
            warnings.Add(ValidateNameLength(person.LastName, "LastName"));
            warnings.Add(ValidateSalary(person.Salary, "Salary"));
            warnings.Add(ValidatePostcodeState(person.Postcode, person.State, "Postcode"));

            errors.Add(ValidateJobCode(person.JobCode, "JobCode"));
            errors.Add(ValidatePostCodeExist(person.Postcode, "Postcode"));

            results.Add(new ValidationResult
            {
                PersonData = person,
                Warnings = warnings.Where(w => w != null).Cast<ValidationIssue>().ToList(),
                Errors = errors.Where(e => e != null).Cast<ValidationIssue>().ToList()
            });
        }

        return results;
    }

    private ValidationIssue? ValidateNameLength(string? name, string fieldName)
    {
        if (string.IsNullOrEmpty(name) || name.Length >= 4)
            return null;

        return new ValidationIssue
        {
            Field = fieldName,
            Message = $"{fieldName} '{name}' is less than 4 characters"
        };
    }

    private ValidationIssue? ValidateJobCode(int? jobCode, string fieldName)
    {
        if (jobCode == null || !_jobTitleService.IsValidJobCode(jobCode.Value))
        {
            return new ValidationIssue
            {
                Field = fieldName,
                Message = $"{fieldName} is not missing"
            };
        }
        return null;
    }

    private ValidationIssue? ValidateSalary(decimal salary, string fieldName)
    {
        if (salary > 0)
        {
            return null;
        }
        return new ValidationIssue
        {
            Field = fieldName,
            Message = $"{fieldName} '{salary}' is not a positive value"
        };

    }

    private ValidationIssue? ValidatePostCodeExist(string? postCode, string fieldName)
    {
        if (string.IsNullOrEmpty(postCode))
        {
            return new ValidationIssue
            {
                Field = fieldName,
                Message = $"{fieldName} '{postCode}' is null or empty"
            };
        }
        return null;
    }

    private ValidationIssue? ValidatePostcodeState(string? postcode, string? state, string fieldName)
    {
        if (string.IsNullOrEmpty(postcode) || string.IsNullOrEmpty(state))
        { 
            return null; 
        }

        if (!int.TryParse(postcode, out var postcodeInt))
        { 
            return null; 
        }

        if (_postcodeRanges.TryGetValue(state.ToUpper(), out var ranges) && 
            !ranges.Any(r => postcodeInt >= r.Min && postcodeInt <= r.Max))
        {
            return new ValidationIssue
            {
                Field = fieldName,
                Message = $"Postcode '{postcode}' is not valid for state '{state}'"
            };
        }

        return null;
    }

    private static readonly Dictionary<string, (int Min, int Max)[]> _postcodeRanges = new()
    {
        { "NSW", [(1000, 2599), (2620, 2899), (2921, 2999)] },
        { "VIC", [(3000, 3999), (8000, 8999)] },
        { "QLD", [(4000, 4999), (9000, 9999)] },
        { "SA",  [(5000, 5999)] },
        { "WA",  [(6000, 6999)] },
        { "TAS", [(7000, 7999)] },
        { "ACT", [(200, 299), (2600, 2619), (2900, 2920)] },
        { "NT",  [(800, 999)] }
    };

}