using System;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling.EFT;
using UnityEngine;

// Token: 0x02000BC4 RID: 3012
public class GClass1221
{
	// Token: 0x17000D78 RID: 3448
	// (get) Token: 0x06005DE8 RID: 24040 RVA: 0x001B6BF2 File Offset: 0x001B4DF2
	// (set) Token: 0x06005DE9 RID: 24041 RVA: 0x001B6BFA File Offset: 0x001B4DFA
	public int[] CellIndices { get; set; }

	// Token: 0x17000D79 RID: 3449
	// (get) Token: 0x06005DEA RID: 24042 RVA: 0x001B6C03 File Offset: 0x001B4E03
	// (set) Token: 0x06005DEB RID: 24043 RVA: 0x001B6C0B File Offset: 0x001B4E0B
	public Vector3[] SamplingPoints { get; set; }

	// Token: 0x17000D7A RID: 3450
	// (get) Token: 0x06005DEC RID: 24044 RVA: 0x001B6C14 File Offset: 0x001B4E14
	// (set) Token: 0x06005DED RID: 24045 RVA: 0x001B6C1C File Offset: 0x001B4E1C
	public GInterface114 OutputData { get; set; }

	// Token: 0x17000D7B RID: 3451
	// (get) Token: 0x06005DEE RID: 24046 RVA: 0x001B6C25 File Offset: 0x001B4E25
	// (set) Token: 0x06005DEF RID: 24047 RVA: 0x001B6C2D File Offset: 0x001B4E2D
	public PerfectCullingSuperSamplingVolume OptionalVolume { get; set; }

	// Token: 0x06005DF0 RID: 24048 RVA: 0x001B6C36 File Offset: 0x001B4E36
	public void RemapIds()
	{
	}

	// Token: 0x17000D7C RID: 3452
	// (get) Token: 0x06005DF1 RID: 24049 RVA: 0x001B6C38 File Offset: 0x001B4E38
	// (set) Token: 0x06005DF2 RID: 24050 RVA: 0x001B6C40 File Offset: 0x001B4E40
	public GClass1221.Mode WriteMode { get; set; }

	// Token: 0x06005DF3 RID: 24051 RVA: 0x001B6C49 File Offset: 0x001B4E49
	public GClass1221(int[] cellIndices, Vector3[] samplingPoints, GClass1221.Mode writeMode, GInterface113 sampleSetFactory, PerfectCullingSuperSamplingVolume optionalVolume = null)
	{
		this.OptionalVolume = optionalVolume;
		this.CellIndices = cellIndices;
		this.SamplingPoints = samplingPoints;
		this.OutputData = sampleSetFactory.CreateSamplingTaskResult(this.CellIndices.Length);
		this.WriteMode = writeMode;
	}

	// Token: 0x06005DF4 RID: 24052 RVA: 0x001B6C83 File Offset: 0x001B4E83
	public void Dispose()
	{
		this.OptionalVolume = null;
		this.CellIndices = null;
		this.SamplingPoints = null;
		if (this.OutputData != null)
		{
			this.OutputData.Dispose();
		}
		this.OutputData = null;
	}

	// Token: 0x04005338 RID: 21304
	[CompilerGenerated]
	[NonSerialized]
	public int[] Int_0;

	// Token: 0x04005339 RID: 21305
	[CompilerGenerated]
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x0400533A RID: 21306
	[CompilerGenerated]
	[NonSerialized]
	public GInterface114 Ginterface114_0;

	// Token: 0x0400533B RID: 21307
	[CompilerGenerated]
	[NonSerialized]
	public PerfectCullingSuperSamplingVolume PerfectCullingSuperSamplingVolume_0;

	// Token: 0x0400533C RID: 21308
	[CompilerGenerated]
	[NonSerialized]
	public GClass1221.Mode Mode_0;

	// Token: 0x020026E3 RID: 9955
	public enum Mode
	{
		// Token: 0x0400E27A RID: 57978
		Overwrite,
		// Token: 0x0400E27B RID: 57979
		Append,
		// Token: 0x0400E27C RID: 57980
		Union,
		// Token: 0x0400E27D RID: 57981
		SuperSample
	}
}
