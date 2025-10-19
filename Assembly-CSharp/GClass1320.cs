using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000CD7 RID: 3287
public abstract class GClass1320 : CurrentStateAbstractClass
{
	// Token: 0x17000E3D RID: 3645
	// (get) Token: 0x060065C0 RID: 26048 RVA: 0x001BC24A File Offset: 0x001BA44A
	public override float RealMotionDuration
	{
		get
		{
			GClass1448 gclass1448_ = this.Gclass1448_0;
			if (gclass1448_ == null)
			{
				return 0f;
			}
			return gclass1448_.ComputeClipTime(this.Gclass1342_0);
		}
	}

	// Token: 0x17000E3E RID: 3646
	// (get) Token: 0x060065C1 RID: 26049 RVA: 0x001BC267 File Offset: 0x001BA467
	public override bool Loop
	{
		get
		{
			GClass1448 gclass1448_ = this.Gclass1448_0;
			return gclass1448_ != null && gclass1448_.IsLooping;
		}
	}

	// Token: 0x060065C2 RID: 26050 RVA: 0x001BC27A File Offset: 0x001BA47A
	public GClass1320(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimParam, List<TransitionClass> outTransitions) : base(name, hash, outTransitions, speedMultiplier, speedAnimParam)
	{
	}

	// Token: 0x060065C3 RID: 26051 RVA: 0x001BC289 File Offset: 0x001BA489
	public GClass1320(string name, int hash, float speedMultiplier, SpeedAnimParamClass speedAnimParam) : base(name, hash, speedMultiplier, speedAnimParam)
	{
	}

	// Token: 0x060065C4 RID: 26052 RVA: 0x001BC296 File Offset: 0x001BA496
	public void InitParametersCacheAndRootMotionTable(GInterface134 parametersCache, GClass1448 computedNode)
	{
		this.Bool_4 = true;
		this.Gclass1342_0 = (parametersCache as FastAnimatorProcessorClass.GClass1342);
		this.Gclass1448_0 = computedNode;
		GClass1448.ProcessParameterRec(this.Gclass1448_0, new Action<int>(this.method_1));
	}

	// Token: 0x060065C5 RID: 26053 RVA: 0x001BC2C9 File Offset: 0x001BA4C9
	public override void Dispose(bool disposing)
	{
		if (disposing && this.Gclass1448_0 != null)
		{
			GClass1448.ProcessParameterRec(this.Gclass1448_0, new Action<int>(this.method_2));
		}
		base.Dispose(disposing);
	}

	// Token: 0x060065C6 RID: 26054 RVA: 0x001BC2F4 File Offset: 0x001BA4F4
	[CompilerGenerated]
	public void method_1(int parameterHash)
	{
		this.Gclass1342_0.AddDependencyToParameter(parameterHash, this);
	}

	// Token: 0x060065C7 RID: 26055 RVA: 0x001BC303 File Offset: 0x001BA503
	[CompilerGenerated]
	public void method_2(int parameterHash)
	{
		this.Gclass1342_0.RemoveDependencyFromParameter(parameterHash, this);
	}

	// Token: 0x04005989 RID: 22921
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400598A RID: 22922
	[NonSerialized]
	public FastAnimatorProcessorClass.GClass1342 Gclass1342_0;

	// Token: 0x0400598B RID: 22923
	[NonSerialized]
	public GClass1448 Gclass1448_0;
}
