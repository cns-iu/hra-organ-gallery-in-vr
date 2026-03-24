/// <summary>
/// Minimal, UI-safe representation of a single cell summary entry.
/// This file must stay dumb and dependency-free.
/// </summary>
public readonly struct CellSummaryDTO
{
    public readonly string Organ;
    public readonly string Sex;
    public readonly string AsLabel;
    public readonly string Tool;

    public CellSummaryDTO(string organ, string sex, string asLabel, string tool)
    {
        Organ = organ;
        Sex   = sex;
        AsLabel = asLabel;
        Tool  = tool;
    }
}
