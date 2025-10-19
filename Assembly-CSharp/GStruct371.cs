using System;

// Token: 0x020017F1 RID: 6129
public struct GStruct371
{
	// Token: 0x17001EE2 RID: 7906
	// (get) Token: 0x0600C1AA RID: 49578 RVA: 0x001F86DF File Offset: 0x001F68DF
	public bool HasCommandsForHands
	{
		get
		{
			return this.Gesture != EInteraction.None || this.CompassPacket.Toggle || this.EnableInventoryPacket.EnableInventory;
		}
	}

	// Token: 0x04009959 RID: 39257
	public EInteraction Gesture;

	// Token: 0x0400995A RID: 39258
	public GStruct367 CompassPacket;

	// Token: 0x0400995B RID: 39259
	public GStruct372 EnableInventoryPacket;
}
