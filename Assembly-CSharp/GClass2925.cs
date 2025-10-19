using System;

// Token: 0x020017CC RID: 6092
public class GClass2925 : GClass2924
{
	// Token: 0x0600C126 RID: 49446 RVA: 0x001F814E File Offset: 0x001F634E
	public new static GClass2925 CreateInstance()
	{
		return new GClass2925();
	}

	// Token: 0x0600C127 RID: 49447 RVA: 0x001F8155 File Offset: 0x001F6355
	public override void SetGrenadeFireThrow()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeAltFire(FirearmsAnimator.EGrenadeFire.Throw);
	}

	// Token: 0x0600C128 RID: 49448 RVA: 0x001F8168 File Offset: 0x001F6368
	public override void SetGrenadeFireIdle()
	{
		this.BaseAnimationHandsController_0.HandsAnimator.SetGrenadeAltFire(FirearmsAnimator.EGrenadeFire.Idle);
	}
}
