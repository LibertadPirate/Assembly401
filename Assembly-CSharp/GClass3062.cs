using System;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x02001874 RID: 6260
public class GClass3062 : HealthValue
{
	// Token: 0x17001F41 RID: 8001
	// (get) Token: 0x0600C407 RID: 50183 RVA: 0x001F948F File Offset: 0x001F768F
	// (set) Token: 0x0600C408 RID: 50184 RVA: 0x00548D34 File Offset: 0x00546F34
	public override float Current
	{
		get
		{
			return this.Value.Current;
		}
		set
		{
			float current = this.Value.Current;
			this.Float_1 += value - current;
			this.Value.Current = Mathf.Clamp(this.Float_0 + this.Float_1, this.Value.Minimum, this.Value.Maximum);
			base.LastDiff = this.Value.Current - current;
		}
	}

	// Token: 0x0600C409 RID: 50185 RVA: 0x001F949C File Offset: 0x001F769C
	public GClass3062(float cur, float max, float min = 0f) : base(cur, max, min)
	{
		this.Float_0 = this.Value.Current;
	}

	// Token: 0x0600C40A RID: 50186 RVA: 0x001F94B8 File Offset: 0x001F76B8
	public GClass3062(Profile.ProfileHealthClass.ValueInfo valueInfo) : base(valueInfo)
	{
		this.Float_0 = this.Value.Current;
	}

	// Token: 0x04009ACF RID: 39631
	[NonSerialized]
	public float Float_0;

	// Token: 0x04009AD0 RID: 39632
	[NonSerialized]
	public float Float_1;
}
