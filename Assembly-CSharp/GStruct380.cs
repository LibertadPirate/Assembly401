using System;

// Token: 0x020017FA RID: 6138
public struct GStruct380
{
	// Token: 0x17001EE5 RID: 7909
	// (get) Token: 0x0600C1B5 RID: 49589 RVA: 0x0053FCF8 File Offset: 0x0053DEF8
	public bool HasCommandsForHands
	{
		get
		{
			return this.ExamineWeapon || this.BrakeCombo || this.MakeKnifeKick || this.Gesture != EInteraction.None || this.AlternativeKick || this.EnableInventoryPacket.EnableInventory || this.HitsForApproval.Length > 0 || this.CompassPacket.Toggle;
		}
	}

	// Token: 0x0400998E RID: 39310
	public bool ExamineWeapon;

	// Token: 0x0400998F RID: 39311
	public bool BrakeCombo;

	// Token: 0x04009990 RID: 39312
	public bool MakeKnifeKick;

	// Token: 0x04009991 RID: 39313
	public bool AlternativeKick;

	// Token: 0x04009992 RID: 39314
	public EInteraction Gesture;

	// Token: 0x04009993 RID: 39315
	public GStruct372 EnableInventoryPacket;

	// Token: 0x04009994 RID: 39316
	public GStruct382<GStruct379> HitsForApproval;

	// Token: 0x04009995 RID: 39317
	public GStruct367 CompassPacket;
}
