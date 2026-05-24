namespace ir_coding_task_csv_validator.Models;

public class ValidationResult
{
    public Person PersonData { get; set; }
    public List<ValidationIssue> Warnings { get; set; } = [];
    public List<ValidationIssue> Errors { get; set; } = [];

}