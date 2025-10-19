using System;
using EFT;
using UnityEngine;

// Token: 0x0200077E RID: 1918
public class ObservedStunGrenade : StunGrenade
{
	// Token: 0x06003FBF RID: 16319 RVA: 0x001A2067 File Offset: 0x001A0267
	public override GClass833 GetVisibilityChecker()
	{
		return Grenade.GetVisibilityCheckerForObserved(this);
	}

	// Token: 0x06003FC0 RID: 16320 RVA: 0x001A206F File Offset: 0x001A026F
	public override void StartTimer()
	{
		this._behaviourTimerCoroutine = this.StartBehaviourTimer(base.WeaponSource.GetExplDelay * 2f, new Action(this.method_7));
	}

	// Token: 0x06003FC1 RID: 16321 RVA: 0x001A209A File Offset: 0x001A029A
	public void method_7()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003FC2 RID: 16322 RVA: 0x001A20A7 File Offset: 0x001A02A7
	public override void OnDoneFromNet()
	{
		base.InvokeBlowUpEvent();
	}

	// Token: 0x170009F5 RID: 2549
	// (get) Token: 0x06003FC3 RID: 16323 RVA: 0x001A20AF File Offset: 0x001A02AF
	public override float PhysicsQuality
	{
		get
		{
			return Grenade.PhysicsQualityForObserved;
		}
	}
}
