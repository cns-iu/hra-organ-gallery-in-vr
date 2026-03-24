/// <summary>
/// Payload for active annotation toggle events.
/// </summary>
public readonly struct AnnotationToggleEvent
{
    public readonly string Tool;
    public readonly int SlotIndex;
    public readonly int InstanceId;
    public readonly bool IsOn;

    public AnnotationToggleEvent(string tool, int slotIndex, int instanceId, bool isOn)
    {
        Tool       = tool;
        SlotIndex  = slotIndex;
        InstanceId = instanceId;
        IsOn       = isOn;
    }
}
