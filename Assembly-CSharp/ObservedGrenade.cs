using System;
using EFT;
using UnityEngine;

// Token: 0x0200077C RID: 1916
public class ObservedGrenade : Grenade
{
	// Token: 0x06003FB3 RID: 16307 RVA: 0x001A1FDD File Offset: 0x001A01DD
	public override GClass833 GetVisibilityChecker()
	{
		return Grenade.GetVisibilityCheckerForObserved(this);
	}

	// Token: 0x06003FB4 RID: 16308 RVA: 0x001A1FE5 File Offset: 0x001A01E5
	public override void StartTimer()
	{
		this._behaviourTimerCoroutine = this.StartBehaviourTimer(base.WeaponSource.GetExplDelay * 3f, new Action(this.method_7));
	}

	// Token: 0x06003FB5 RID: 16309 RVA: 0x001A2010 File Offset: 0x001A0210
	public void method_7()
	{
		Debug.LogWarning("Grenade expired by time");
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003FB6 RID: 16310 RVA: 0x001A2027 File Offset: 0x001A0227
	public override void OnDoneFromNet()
	{
		base.OnDoneFromNet();
		base.InvokeBlowUpEvent();
	}

	// Token: 0x06003FB7 RID: 16311 RVA: 0x001A2035 File Offset: 0x001A0235
	public override void ProcessContactExplodeCollision(float impulse)
	{
	}

	// Token: 0x170009F3 RID: 2547
	// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x001A2037 File Offset: 0x001A0237
	public override float PhysicsQuality
	{
		get
		{
			return Grenade.PhysicsQualityForObserved;
		}
	}
}
