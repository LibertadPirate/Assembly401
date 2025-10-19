using System;

// Token: 0x020017CB RID: 6091
public class GClass2923 : GClass2922
{
	// Token: 0x0600C123 RID: 49443 RVA: 0x001F812C File Offset: 0x001F632C
	public new static GClass2923 CreateInstance()
	{
		return new GClass2923();
	}

	// Token: 0x0600C124 RID: 49444 RVA: 0x001F8133 File Offset: 0x001F6333
	public override void SetGrenadeFireHold()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeAltFire(FirearmsAnimator.EGrenadeFire.Hold);
	}
}
