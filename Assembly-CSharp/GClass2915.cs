using System;

// Token: 0x020017BC RID: 6076
public class GClass2915 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600C0DD RID: 49373 RVA: 0x001F7EB1 File Offset: 0x001F60B1
	public static GClass2915 CreateInstance()
	{
		return new GClass2915();
	}

	// Token: 0x17001EDA RID: 7898
	// (get) Token: 0x0600C0DE RID: 49374 RVA: 0x001F7EB8 File Offset: 0x001F60B8
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C0DF RID: 49375 RVA: 0x001F7EBB File Offset: 0x001F60BB
	public override GInterface320 Start(GStruct334 input)
	{
		this.method_0();
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C0E0 RID: 49376 RVA: 0x001F7ECD File Offset: 0x001F60CD
	public void method_0()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeFire(FirearmsAnimator.EGrenadeFire.Idle);
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeAltFire(FirearmsAnimator.EGrenadeFire.Idle);
	}

	// Token: 0x0600C0E1 RID: 49377 RVA: 0x001F7EF1 File Offset: 0x001F60F1
	public override void FastForward()
	{
	}
}
