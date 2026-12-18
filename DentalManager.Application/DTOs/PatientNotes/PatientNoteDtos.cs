namespace DentalManager.Application.DTOs.PatientNotes;

public class PatientNoteDto
{
    public int Id { get; set; }
    public long PatientId { get; set; }
    public string Author { get; set; } = "";
    public string Content { get; set; } = "";
    public string Priority { get; set; } = "medium"; // high | medium | low
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class PatientNoteCreateDto
{
    public string Content { get; set; } = "";
    public string Priority { get; set; } = "medium";
    public string? Author { get; set; }
}

public class PatientNoteUpdateDto
{
    public string? Content { get; set; }
    public string? Priority { get; set; }
}

public class PatientNotePriorityDto
{
    public string Priority { get; set; } = "medium";
}