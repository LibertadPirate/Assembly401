using System;
using EFT;

// Token: 0x0200077D RID: 1917
public class ObservedSmokeGrenade : SmokeGrenade
{
	// Token: 0x06003FBA RID: 16314 RVA: 0x001A2046 File Offset: 0x001A0246
	public override GClass833 GetVisibilityChecker()
	{
		return Grenade.GetVisibilityCheckerForObserved(this);
	}

	// Token: 0x06003FBB RID: 16315 RVA: 0x001A204E File Offset: 0x001A024E
	public override void OnDoneFromNet()
	{
		base.RemoveRigidbody();
	}

	// Token: 0x06003FBC RID: 16316 RVA: 0x001A2056 File Offset: 0x001A0256
	public override void RemoveRigidBodyOnVelocityDrop(Throwable grenade)
	{
	}

	// Token: 0x170009F4 RID: 2548
	// (get) Token: 0x06003FBD RID: 16317 RVA: 0x001A2058 File Offset: 0x001A0258
	public override float PhysicsQuality
	{
		get
		{
			return Grenade.PhysicsQualityForObserved;
		}
	}
}
