using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x02000CD6 RID: 3286
public class MoveAllOperationClass : GClass1320
{
	// Token: 0x060065B7 RID: 26039 RVA: 0x001BC1C4 File Offset: 0x001BA3C4
	public MoveAllOperationClass(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimParam, List<TransitionClass> outTransitions, List<GClass1326> blendSettings) : base(name, hash, speedMultiplier, speedAnimParam, outTransitions)
	{
		this.List_1 = blendSettings;
		this.method_3();
	}

	// Token: 0x060065B8 RID: 26040 RVA: 0x001BC1E1 File Offset: 0x001BA3E1
	public MoveAllOperationClass(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimParam, List<GClass1326> blendSettings) : base(name, hash, speedMultiplier, speedAnimParam)
	{
		this.List_1 = blendSettings;
		this.method_3();
	}

	// Token: 0x060065B9 RID: 26041 RVA: 0x00421504 File Offset: 0x0041F704
	public void method_3()
	{
		this.Float_2 = float.MinValue;
		this.Bool_5 = (this.List_1.Count > 0);
		for (int i = 0; i < this.List_1.Count; i++)
		{
			GClass1326 gclass = this.List_1[i];
			this.Float_2 = Math.Max(this.Float_2, gclass.Duration);
			this.Bool_5 &= gclass.IsLooped;
		}
	}

	// Token: 0x060065BA RID: 26042 RVA: 0x001BC1FC File Offset: 0x001BA3FC
	public override string ToString()
	{
		return string.Format("{0}, [{1}]", base.ToString(), this.method_4());
	}

	// Token: 0x17000E3A RID: 3642
	// (get) Token: 0x060065BB RID: 26043 RVA: 0x001BC214 File Offset: 0x001BA414
	public List<GClass1326> BlendSettings
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x17000E3B RID: 3643
	// (get) Token: 0x060065BC RID: 26044 RVA: 0x001BC21C File Offset: 0x001BA41C
	public override bool Loop
	{
		get
		{
			if (!this.Bool_4)
			{
				return this.Bool_5;
			}
			return base.Loop;
		}
	}

	// Token: 0x17000E3C RID: 3644
	// (get) Token: 0x060065BD RID: 26045 RVA: 0x001BC233 File Offset: 0x001BA433
	public override float RealMotionDuration
	{
		get
		{
			if (!this.Bool_4)
			{
				return this.Float_2;
			}
			return base.RealMotionDuration;
		}
	}

	// Token: 0x060065BE RID: 26046 RVA: 0x00421580 File Offset: 0x0041F780
	public string method_4()
	{
		if (string.IsNullOrEmpty(this.String_0))
		{
			string[] value = this.List_1.Select(new Func<GClass1326, string>(MoveAllOperationClass.Class907.class907_0.method_0)).ToArray<string>();
			this.String_0 = string.Join(", ", value);
		}
		return this.String_0;
	}

	// Token: 0x060065BF RID: 26047 RVA: 0x004215E4 File Offset: 0x0041F7E4
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			for (int i = 0; i < this.List_1.Count; i++)
			{
				this.List_1[i] = null;
			}
		}
		base.Dispose(disposing);
	}

	// Token: 0x04005985 RID: 22917
	[NonSerialized]
	public List<GClass1326> List_1;

	// Token: 0x04005986 RID: 22918
	[NonSerialized]
	public float Float_2;

	// Token: 0x04005987 RID: 22919
	[NonSerialized]
	public string String_0;

	// Token: 0x04005988 RID: 22920
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x02002766 RID: 10086
	[CompilerGenerated]
	[Serializable]
	public class Class907
	{
		// Token: 0x06011C3C RID: 72764 RVA: 0x00671A84 File Offset: 0x0066FC84
		public string method_0(GClass1326 x)
		{
			return (x.Name + ":" + x.Duration.ToString()).ToString();
		}

		// Token: 0x0400E48D RID: 58509
		public static readonly MoveAllOperationClass.Class907 class907_0 = new MoveAllOperationClass.Class907();

		// Token: 0x0400E48E RID: 58510
		public static Func<GClass1326, string> func_0;
	}
}
