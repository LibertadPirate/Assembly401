using System;

// Token: 0x020017D0 RID: 6096
public class GClass2935 : GClass2905<GStruct334, GInterface320>
{
	// Token: 0x0600C136 RID: 49462 RVA: 0x001F81B4 File Offset: 0x001F63B4
	public static GClass2935 CreateInstance()
	{
		return new GClass2935();
	}

	// Token: 0x17001EDE RID: 7902
	// (get) Token: 0x0600C137 RID: 49463 RVA: 0x001F81BB File Offset: 0x001F63BB
	public override bool CanFastForward
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600C138 RID: 49464 RVA: 0x001F81BE File Offset: 0x001F63BE
	public override GInterface320 Start(GStruct334 input)
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeFire(FirearmsAnimator.EGrenadeFire.Throw);
		return GStruct333.CompletedInstance();
	}

	// Token: 0x0600C139 RID: 49465 RVA: 0x001F81DB File Offset: 0x001F63DB
	public override void FastForward()
	{
	}
}
