using System;
using EFT;

// Token: 0x020017CF RID: 6095
public class GClass2934 : GClass2905<GClass2871, GInterface320>
{
	// Token: 0x0600C132 RID: 49458 RVA: 0x001F81A3 File Offset: 0x001F63A3
	public static GClass2934 CreateInstance()
	{
		return new GClass2934();
	}

	// Token: 0x0600C133 RID: 49459 RVA: 0x0053DC80 File Offset: 0x0053BE80
	public override GInterface320 Start(GClass2871 input)
	{
		GClass2904 callbacks = base.Callbacks;
		callbacks.OnFiringBullet = (Action)Delegate.Combine(callbacks.OnFiringBullet, input.ActionOnFireBullet);
		GClass2904 callbacks2 = base.Callbacks;
		callbacks2.OnFireEnd = (Action)Delegate.Combine(callbacks2.OnFireEnd, input.ActionOnFireEnd);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, 1f);
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(input.Fire);
		this.BaseAnimationHandsController_0.HandsAnimator.SetAlternativeFire(input.AltFire);
		this.BaseAnimationHandsController_0.HandsAnimator.SetQuickFire(input.QuickFire);
		this.BaseAnimationHandsController_0.HandsAnimator.SetMeleeSpeed(input.MeleeAttackSpeed);
		this.BaseAnimationHandsController_0.BodyAnimator.SetFloat(PlayerAnimator.SWING_SPEED_PARAM_HASH, input.MeleeAttackSpeed);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C134 RID: 49460 RVA: 0x001F81AA File Offset: 0x001F63AA
	public override void FastForward()
	{
	}
}
