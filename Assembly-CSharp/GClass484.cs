using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x020003CD RID: 973
public abstract class GClass484 : GClass429
{
	// Token: 0x17000530 RID: 1328
	// (get) Token: 0x06001F5E RID: 8030 RVA: 0x0018BBCC File Offset: 0x00189DCC
	// (set) Token: 0x06001F5F RID: 8031 RVA: 0x0018BBE1 File Offset: 0x00189DE1
	public bool Using
	{
		get
		{
			return this.Bool_0 && !this.Bool_1;
		}
		set
		{
			this.Bool_0 = value;
			if (this.Bool_0)
			{
				this.Bool_1 = false;
			}
			Action<bool> action_ = this.Action_0;
			if (action_ == null)
			{
				return;
			}
			action_(this.Bool_0);
		}
	}

	// Token: 0x06001F60 RID: 8032 RVA: 0x0018BC0F File Offset: 0x00189E0F
	public GClass484(BotOwner owner, Action<bool> callback) : base(owner)
	{
		this.Action_0 = callback;
	}

	// Token: 0x06001F61 RID: 8033 RVA: 0x0018BC2A File Offset: 0x00189E2A
	public virtual void Activate()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction += this.method_0;
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x002F3D30 File Offset: 0x002F1F30
	public void CancelCurrent()
	{
		if (this.Bool_1)
		{
			return;
		}
		if (this.Bool_0)
		{
			if (this.Float_0 < Time.time + 3f)
			{
				this.Float_0 += 5f;
			}
			this.Bool_1 = true;
			this.BotOwner_0.WeaponManager.Selector.TakePrevWeapon();
		}
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x0018BC48 File Offset: 0x00189E48
	public void method_0(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		this.CancelCurrent();
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x0018BC50 File Offset: 0x00189E50
	public virtual void Dispose()
	{
		this.BotOwner_0.GetPlayer.BeingHitAction -= this.method_0;
	}

	// Token: 0x040016A2 RID: 5794
	[NonSerialized]
	public List<MedsItemClass> List_0 = new List<MedsItemClass>();

	// Token: 0x040016A3 RID: 5795
	[NonSerialized]
	public Action<bool> Action_0;

	// Token: 0x040016A4 RID: 5796
	[NonSerialized]
	public float Float_0;

	// Token: 0x040016A5 RID: 5797
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040016A6 RID: 5798
	[NonSerialized]
	public bool Bool_1;
}
