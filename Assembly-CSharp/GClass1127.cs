using System;
using System.Runtime.CompilerServices;

// Token: 0x02000A89 RID: 2697
public class GClass1127 : IDisposable
{
	// Token: 0x17000C74 RID: 3188
	// (get) Token: 0x060056A8 RID: 22184 RVA: 0x001B2153 File Offset: 0x001B0353
	// (set) Token: 0x060056A9 RID: 22185 RVA: 0x001B215B File Offset: 0x001B035B
	public float HighPassResonance { get; set; } = 1f;

	// Token: 0x17000C75 RID: 3189
	// (get) Token: 0x060056AA RID: 22186 RVA: 0x001B2164 File Offset: 0x001B0364
	// (set) Token: 0x060056AB RID: 22187 RVA: 0x001B216C File Offset: 0x001B036C
	public float LowPassResonance { get; set; } = 1f;

	// Token: 0x17000C76 RID: 3190
	// (get) Token: 0x060056AC RID: 22188 RVA: 0x001B2175 File Offset: 0x001B0375
	// (set) Token: 0x060056AD RID: 22189 RVA: 0x001B217D File Offset: 0x001B037D
	public float OcclusionRolloffScale { get; set; } = 1f;

	// Token: 0x060056AE RID: 22190 RVA: 0x003E03E0 File Offset: 0x003DE5E0
	public void Apply(GClass1127 parameters)
	{
		this.OcclusionVolumeFactor = parameters.OcclusionVolumeFactor;
		this.DistanceHiCutFrequency = parameters.DistanceHiCutFrequency;
		this.DistanceLowCutFrequency = parameters.DistanceLowCutFrequency;
		this.DistancePercentage = parameters.DistancePercentage;
		this.HighPassResonance = parameters.HighPassResonance;
		this.LowPassResonance = parameters.LowPassResonance;
		this.OcclusionRolloffScale = parameters.OcclusionRolloffScale;
		this.IsolationFactor = parameters.IsolationFactor;
	}

	// Token: 0x060056AF RID: 22191 RVA: 0x003E0450 File Offset: 0x003DE650
	public void Dispose()
	{
		this.DistancePercentage = 0f;
		this.DistanceHiCutFrequency = 22000f;
		this.DistanceLowCutFrequency = 0f;
		this.OcclusionVolumeFactor = 1f;
		this.ObstructionVolumeFactor = 1f;
		this.PropagationVolumeFactor = 1f;
		this.HighPassResonance = 1f;
		this.LowPassResonance = 1f;
		this.OcclusionRolloffScale = 1f;
		this.IsolationFactor = 0f;
	}

	// Token: 0x04004C3E RID: 19518
	public float ObstructionVolumeFactor = 1f;

	// Token: 0x04004C3F RID: 19519
	public float PropagationVolumeFactor = 1f;

	// Token: 0x04004C40 RID: 19520
	public float OcclusionVolumeFactor = 1f;

	// Token: 0x04004C41 RID: 19521
	public float DistanceHiCutFrequency = 22000f;

	// Token: 0x04004C42 RID: 19522
	public float DistanceLowCutFrequency;

	// Token: 0x04004C43 RID: 19523
	public float DistancePercentage;

	// Token: 0x04004C44 RID: 19524
	public float IsolationFactor;

	// Token: 0x04004C45 RID: 19525
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004C46 RID: 19526
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004C47 RID: 19527
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;
}
