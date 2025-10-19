using System;

// Token: 0x020017C5 RID: 6085
public class GClass2926 : GClass2905<bool, GInterface320>
{
	// Token: 0x0600C10A RID: 49418 RVA: 0x001F8065 File Offset: 0x001F6265
	public static GClass2926 CreateInstance()
	{
		return new GClass2926();
	}

	// Token: 0x0600C10B RID: 49419 RVA: 0x0053D210 File Offset: 0x0053B410
	public override GInterface320 Start(bool InInventory)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.ResetLeftHand();
		this.BaseAnimationHandsController_0.HandsAnimator.SetLActionIndex(1);
		this.BaseAnimationHandsController_0.HandsAnimator.SetInventory(InInventory);
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAlternativeFire(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetQuickFire(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetActiveParam(true, true);
		this.BaseAnimationHandsController_0.HandsAnimator.LoadOneTrigger(false);
		this.BaseAnimationHandsController_0.HandsAnimator.Discharge(false);
		this.BaseAnimationHandsController_0.HandsAnimator.SetCanReload(false);
		this.BaseAnimationHandsController_0.HandsAnimator.Rechamber(false);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C10C RID: 49420 RVA: 0x001F806C File Offset: 0x001F626C
	public override void FastForward()
	{
	}
}
