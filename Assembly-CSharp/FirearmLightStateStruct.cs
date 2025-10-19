using System;
using BitPacking;

// Token: 0x020010BE RID: 4286
public struct FirearmLightStateStruct
{
	// Token: 0x06008626 RID: 34342 RVA: 0x001D160D File Offset: 0x001CF80D
	public static void Serialize(ISerializer stream, ref FirearmLightStateStruct tacticalComboStatus)
	{
		stream.SerializeLimitedString(ref tacticalComboStatus.Id, ' ', 'z', BitPackingTag.TacticalComboStatusId, new uint?(1600U));
		stream.Serialize(ref tacticalComboStatus.IsActive);
		stream.SerializeLimitedInt32(ref tacticalComboStatus.LightMode, 0, 7, BitPackingTag.SelectedMode);
	}

	// Token: 0x06008627 RID: 34343 RVA: 0x001D164D File Offset: 0x001CF84D
	public override string ToString()
	{
		return string.Format("[ID: {0} Active: {1} LightMode: {2}]", this.Id, this.IsActive, this.LightMode);
	}

	// Token: 0x04006FE0 RID: 28640
	public string Id;

	// Token: 0x04006FE1 RID: 28641
	public bool IsActive;

	// Token: 0x04006FE2 RID: 28642
	public int LightMode;
}
