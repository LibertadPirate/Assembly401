using System;

// Token: 0x020017C7 RID: 6087
public class GClass2928 : GClass2905<bool, GInterface320>
{
	// Token: 0x0600C113 RID: 49427 RVA: 0x001F80A6 File Offset: 0x001F62A6
	public static GClass2928 CreateInstance()
	{
		return new GClass2928();
	}

	// Token: 0x0600C114 RID: 49428 RVA: 0x001F80AD File Offset: 0x001F62AD
	public override GInterface320 Start(bool inventoryOpen)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(inventoryOpen);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C115 RID: 49429 RVA: 0x001F80DA File Offset: 0x001F62DA
	public override void FastForward()
	{
	}
}
