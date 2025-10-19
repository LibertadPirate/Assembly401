using System;

// Token: 0x020017C3 RID: 6083
public class GClass2922 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600C0FD RID: 49405 RVA: 0x001F7FF4 File Offset: 0x001F61F4
	public static GClass2922 CreateInstance()
	{
		return new GClass2922();
	}

	// Token: 0x17001EDC RID: 7900
	// (get) Token: 0x0600C0FE RID: 49406 RVA: 0x001F7FFB File Offset: 0x001F61FB
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C0FF RID: 49407 RVA: 0x001F7FFE File Offset: 0x001F61FE
	public override GInterface320 Start(GStruct334 input)
	{
		this.SetGrenadeFireHold();
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C100 RID: 49408 RVA: 0x001F8010 File Offset: 0x001F6210
	public virtual void SetGrenadeFireHold()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeFire(FirearmsAnimator.EGrenadeFire.Hold);
	}

	// Token: 0x0600C101 RID: 49409 RVA: 0x001F8023 File Offset: 0x001F6223
	public override void FastForward()
	{
	}
}
