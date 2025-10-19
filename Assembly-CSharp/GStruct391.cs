using System;

// Token: 0x02001808 RID: 6152
public struct GStruct391
{
	// Token: 0x17001EE8 RID: 7912
	// (get) Token: 0x0600C1C8 RID: 49608 RVA: 0x001F8874 File Offset: 0x001F6A74
	public bool HasCommandsForHands
	{
		get
		{
			return this.ExamineWeapon || this.ToggleAim || this.HideItem || this.Gesture != EInteraction.None || this.EnableInventoryPacket.EnableInventory || this.CompassPacket.Toggle;
		}
	}

	// Token: 0x040099C3 RID: 39363
	public bool ExamineWeapon;

	// Token: 0x040099C4 RID: 39364
	public EInteraction Gesture;

	// Token: 0x040099C5 RID: 39365
	public bool ToggleAim;

	// Token: 0x040099C6 RID: 39366
	public bool IsAiming;

	// Token: 0x040099C7 RID: 39367
	public bool HideItem;

	// Token: 0x040099C8 RID: 39368
	public GStruct372 EnableInventoryPacket;

	// Token: 0x040099C9 RID: 39369
	public GStruct367 CompassPacket;
}
