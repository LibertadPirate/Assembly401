using System;
using EFT;

// Token: 0x020017E2 RID: 6114
public class GClass2952 : GClass2905<GClass2892, GInterface320>
{
	// Token: 0x0600C18E RID: 49550 RVA: 0x001F854E File Offset: 0x001F674E
	public static GClass2952 CreateInstance()
	{
		return new GClass2952();
	}

	// Token: 0x0600C18F RID: 49551 RVA: 0x001F8555 File Offset: 0x001F6755
	public override GInterface320 Start(GClass2892 input)
	{
		this.BaseAnimationHandsController_0.BodyAnimator.SetInteger(PlayerAnimator.ATTACK_VARIANT, (int)input.AttackVariant);
		this.BaseAnimationHandsController_0.BodyAnimator.SetTrigger(PlayerAnimator.IS_ATTACKING);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C190 RID: 49552 RVA: 0x001F8591 File Offset: 0x001F6791
	public override void FastForward()
	{
	}
}
