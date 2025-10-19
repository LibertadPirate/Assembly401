using System;
using EFT;

// Token: 0x020017B8 RID: 6072
public class GClass2911 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600C0CB RID: 49355 RVA: 0x001F7DCC File Offset: 0x001F5FCC
	public static GClass2911 CreateInstance()
	{
		return new GClass2911();
	}

	// Token: 0x0600C0CC RID: 49356 RVA: 0x001F7DD3 File Offset: 0x001F5FD3
	public override GInterface320 Start(GStruct334 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetFire(false);
		this.BaseAnimationHandsController_0.BodyAnimator.SetInteger(PlayerAnimator.FIRST_PERSON_ACTION, 0);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C0CD RID: 49357 RVA: 0x001F7E06 File Offset: 0x001F6006
	public override void FastForward()
	{
	}
}
