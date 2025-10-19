using System;
using EFT;
using UnityEngine;

// Token: 0x020001AB RID: 427
public class GClass293 : GClass177<GClass26>
{
	// Token: 0x060009F9 RID: 2553 RVA: 0x0017C301 File Offset: 0x0017A501
	public GClass293(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x0028F014 File Offset: 0x0028D214
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (!this.Bool_0)
		{
			this.method_0();
			return;
		}
		if (this.BotOwner_0.WeaponManager.Grenades.ReadyToThrow)
		{
			return;
		}
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 5f;
			if (this.Transform_0 != null)
			{
				this.BotOwner_0.WeaponManager.Grenades.CanThrowGrenade(this.BotOwner_0.Memory.CurCustomCoverPoint.FirePosition + Vector3.up, this.Transform_0.position + Vector3.up * 1.4f);
			}
		}
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x0028F0C8 File Offset: 0x0028D2C8
	public void method_0()
	{
		if (GameObject.Find("ShootPractice") != null)
		{
			GameObject gameObject = GameObject.Find("ShootPracticeTarget");
			this.Transform_0 = gameObject.transform;
		}
		if (this.Transform_0 == null && this.BotOwner_0.Memory.GoalEnemy != null)
		{
			this.Transform_0 = this.BotOwner_0.Transform.Original;
		}
		if (this.Transform_0 != null)
		{
			this.Bool_0 = true;
		}
	}

	// Token: 0x04000841 RID: 2113
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000842 RID: 2114
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04000843 RID: 2115
	[NonSerialized]
	public bool Bool_0;
}
