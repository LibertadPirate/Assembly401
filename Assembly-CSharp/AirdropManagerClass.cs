using System;
using EFT.Communications;
using UnityEngine;

// Token: 0x020015C8 RID: 5576
public class AirdropManagerClass : AirdropManagerAbstractClass, IDisposable
{
	// Token: 0x0600B05C RID: 45148 RVA: 0x001ED58B File Offset: 0x001EB78B
	public override void ManualUpdate(float deltaTime)
	{
		base.ManualUpdate(deltaTime);
		this.Gclass2655_0.ManualUpdate(deltaTime);
	}

	// Token: 0x0600B05D RID: 45149 RVA: 0x001ED5A0 File Offset: 0x001EB7A0
	public override void Init(bool enableAirdrops)
	{
		base.Init(enableAirdrops);
		this.Gclass2655_0 = new GClass2655();
	}

	// Token: 0x0600B05E RID: 45150 RVA: 0x005147C8 File Offset: 0x005129C8
	public override void OnFlareSuccessEvent(bool canSendAirdrop)
	{
		if (canSendAirdrop)
		{
			return;
		}
		NotificationManagerClass.DisplayNotification(new GClass2551("AirplaneDelayMessage".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null));
	}

	// Token: 0x0600B05F RID: 45151 RVA: 0x001ED5B4 File Offset: 0x001EB7B4
	public override void AddProjectile(GameObject projectile, float expiredTime)
	{
		this.Gclass2655_0.AddProjectile(projectile, expiredTime);
	}

	// Token: 0x0600B060 RID: 45152 RVA: 0x001ED5C3 File Offset: 0x001EB7C3
	public override void Dispose()
	{
		base.Dispose();
		this.Gclass2655_0.Dispose();
	}

	// Token: 0x04008EE5 RID: 36581
	[NonSerialized]
	public const string String_0 = "AirplaneDelayMessage";

	// Token: 0x04008EE6 RID: 36582
	[NonSerialized]
	public GClass2655 Gclass2655_0;

	// Token: 0x04008EE7 RID: 36583
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008EE8 RID: 36584
	[NonSerialized]
	public int Int_1;
}
