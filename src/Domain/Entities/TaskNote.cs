using Domain.Exceptions;

namespace Domain.Entities;

public class TaskNote
{
    public int Id { get; private set; }

    public bool Done { get; private set; }

    public string Note { get; private set; }

    private TaskNote()
    {
    }

    internal TaskNote(string note)
    {
        ValidateNote(note);
        
        Note = note;
        Done = false;
    }

    internal void Update(string note)
    {
        ValidateNote(note);
        
        Note = note;
    }

    internal void MarkAsDone()
    {
        Done = true;
    }

    internal void MarkAsUndone()
    {
        Done = false;
    }
    
    private static void ValidateNote(string note)
    {
        if (string.IsNullOrWhiteSpace(note))
            throw new DomainException("The note cannot be empty.");
        
        if (note.Length > 1000)
            throw new DomainException("The note cannot exceed 1000 characters.");
    }
}