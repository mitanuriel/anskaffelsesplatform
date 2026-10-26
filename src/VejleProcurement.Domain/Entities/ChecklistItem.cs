namespace VejleProcurement.Domain.Entities;

public sealed class ChecklistItem
{
    public ChecklistItem(Guid id, string text, bool isRequired)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Checklist text is required.", nameof(text));

        Id = id;
        Text = text.Trim();
        IsRequired = isRequired;
    }

    public Guid Id { get; }
    public string Text { get; }
    public bool IsRequired { get; }
    public bool IsComplete { get; private set; }

    public void MarkComplete() => IsComplete = true;
}
