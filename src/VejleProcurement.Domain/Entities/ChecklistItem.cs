namespace VejleProcurement.Domain.Entities;

public sealed class ChecklistItem
{
    private ChecklistItem()
    {
    }

    public ChecklistItem(Guid id, string text, bool isRequired)
    {
        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("Checklist text is required.", nameof(text));

        Id = id;
        Text = text.Trim();
        IsRequired = isRequired;
    }

    public Guid Id { get; private set; }
    public string Text { get; private set; } = null!;
    public bool IsRequired { get; private set; }
    public bool IsComplete { get; private set; }

    public void MarkComplete() => IsComplete = true;
}
