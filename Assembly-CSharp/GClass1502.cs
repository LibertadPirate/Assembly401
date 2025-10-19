using System;
using System.Collections.Generic;
using EFT;

// Token: 0x02000E4D RID: 3661
public class GClass1502
{
	// Token: 0x060071B2 RID: 29106 RVA: 0x001C44D7 File Offset: 0x001C26D7
	public GClass1502()
	{
		this.method_0();
		this.Gclass1493_0 = new GClass1493();
		this.Gclass1493_0.SetTargetCount(16);
	}

	// Token: 0x060071B3 RID: 29107 RVA: 0x0044D770 File Offset: 0x0044B970
	public void AddHealthEffect(IEffect healthEffect)
	{
		if (!this.List_1.Contains(healthEffect.Type))
		{
			return;
		}
		if (this.List_0.Count == 0)
		{
			this.Gclass1493_0.ResetCounter();
		}
		if (!this.List_0.Contains(healthEffect))
		{
			this.List_0.Add(healthEffect);
			this.Gclass1493_0.SetTargetCount(16 * this.List_0.Count);
		}
	}

	// Token: 0x060071B4 RID: 29108 RVA: 0x0044D7DC File Offset: 0x0044B9DC
	public void RemoveHealthEffect(IEffect healthEffect)
	{
		if (!this.List_1.Contains(healthEffect.Type))
		{
			return;
		}
		this.List_0.Remove(healthEffect);
		if (this.List_0.Count == 0)
		{
			this.Gclass1493_0.ResetCounter();
			return;
		}
		this.Gclass1493_0.SetTargetCount(16 * this.List_0.Count);
	}

	// Token: 0x060071B5 RID: 29109 RVA: 0x001C4513 File Offset: 0x001C2713
	public bool TryReachThreshold(EDamageType damageType)
	{
		return damageType.IsSelfInflicted() && this.Gclass1493_0.TryReachThreshold();
	}

	// Token: 0x060071B6 RID: 29110 RVA: 0x0044D83C File Offset: 0x0044BA3C
	public void method_0()
	{
		this.List_1.Add(typeof(GInterface377));
		this.List_1.Add(typeof(GInterface346));
		this.List_1.Add(typeof(GInterface340));
		this.List_1.Add(typeof(GInterface339));
		this.List_1.Add(typeof(GInterface343));
		this.List_1.Add(typeof(GInterface344));
		this.List_1.Add(typeof(GInterface345));
		this.List_1.Add(typeof(GInterface348));
		this.List_1.Add(typeof(GInterface347));
	}

	// Token: 0x04006283 RID: 25219
	[NonSerialized]
	public const int Int_0 = 16;

	// Token: 0x04006284 RID: 25220
	[NonSerialized]
	public List<IEffect> List_0 = new List<IEffect>();

	// Token: 0x04006285 RID: 25221
	[NonSerialized]
	public List<Type> List_1 = new List<Type>();

	// Token: 0x04006286 RID: 25222
	[NonSerialized]
	public GClass1493 Gclass1493_0;
}
