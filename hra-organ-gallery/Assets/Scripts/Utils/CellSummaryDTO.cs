/// <summary>
/// Minimal, UI-safe representation of a single cell summary entry.
/// This file must stay dumb and dependency-free.
/// </summary>
public readonly struct CellSummaryDTO
{
    public readonly string Organ;
    public readonly string Sex;
    public readonly string Tool;

    public CellSummaryDTO(string organ, string sex, string tool)
    {
        Organ = organ;
        Sex   = sex;
        Tool  = tool;
    }
}
