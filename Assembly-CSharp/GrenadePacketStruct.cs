using System;

// Token: 0x020017F4 RID: 6132
public struct GrenadePacketStruct
{
	// Token: 0x17001EE3 RID: 7907
	// (get) Token: 0x0600C1AE RID: 49582 RVA: 0x0053FAC0 File Offset: 0x0053DCC0
	public bool HasCommandsForHands
	{
		get
		{
			return this.LowThrow || this.PullRingForLowThrow || this.PlantTripwire || this.ChangeFireModeToPlant || this.ChangeFireModeToIdle || this.ExamineWeapon || this.PullRingForHighThrow || this.HighThrow || this.HideGrenade || this.EnableInventoryPacket.EnableInventory || this.GrenadeThrowData.HasThrowData || this.DiscardThrow || this.Cook || this.Gesture != EInteraction.None || this.CompassPacket.Toggle;
		}
	}

	// Token: 0x0600C1AF RID: 49583 RVA: 0x0053FB54 File Offset: 0x0053DD54
	public override string ToString()
	{
		return string.Format("LowThrow: {0}, PullRingForLowThrow: {1}, ExamineWeapon: {2}, PullRingForHighThrow: {3}, HideGrenade: {4}, HighThrow: {5}, Cook: {6}, DiscardThrow: {7}, GrenadeThrowData: {8}, EnableInventoryPacket: {9}, PlantTripwire: {10}", new object[]
		{
			this.LowThrow,
			this.PullRingForLowThrow,
			this.ExamineWeapon,
			this.PullRingForHighThrow,
			this.HideGrenade,
			this.HighThrow,
			this.Cook,
			this.DiscardThrow,
			this.GrenadeThrowData,
			this.EnableInventoryPacket,
			this.PlantTripwire
		});
	}

	// Token: 0x04009962 RID: 39266
	public bool PlantTripwire;

	// Token: 0x04009963 RID: 39267
	public bool ChangeFireModeToIdle;

	// Token: 0x04009964 RID: 39268
	public bool ChangeFireModeToPlant;

	// Token: 0x04009965 RID: 39269
	public bool LowThrow;

	// Token: 0x04009966 RID: 39270
	public bool PullRingForLowThrow;

	// Token: 0x04009967 RID: 39271
	public bool ExamineWeapon;

	// Token: 0x04009968 RID: 39272
	public bool PullRingForHighThrow;

	// Token: 0x04009969 RID: 39273
	public bool HideGrenade;

	// Token: 0x0400996A RID: 39274
	public bool HighThrow;

	// Token: 0x0400996B RID: 39275
	public bool Cook;

	// Token: 0x0400996C RID: 39276
	public bool DiscardThrow;

	// Token: 0x0400996D RID: 39277
	public GStruct375 GrenadeThrowData;

	// Token: 0x0400996E RID: 39278
	public GStruct372 EnableInventoryPacket;

	// Token: 0x0400996F RID: 39279
	public GStruct367 CompassPacket;

	// Token: 0x04009970 RID: 39280
	public EInteraction Gesture;
}
