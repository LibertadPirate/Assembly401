using System;
using System.Runtime.CompilerServices;
using EFT;
using JsonType;

// Token: 0x0200101B RID: 4123
public struct TransitionStatusStruct
{
	// Token: 0x17001301 RID: 4865
	// (get) Token: 0x06007FCA RID: 32714 RVA: 0x001CD097 File Offset: 0x001CB297
	public readonly bool InTransition { get; }

	// Token: 0x17001302 RID: 4866
	// (get) Token: 0x06007FCB RID: 32715 RVA: 0x001CD09F File Offset: 0x001CB29F
	public readonly string Location { get; }

	// Token: 0x17001303 RID: 4867
	// (get) Token: 0x06007FCC RID: 32716 RVA: 0x001CD0A7 File Offset: 0x001CB2A7
	public readonly bool Training { get; }

	// Token: 0x17001304 RID: 4868
	// (get) Token: 0x06007FCD RID: 32717 RVA: 0x001CD0AF File Offset: 0x001CB2AF
	public readonly ESideType Side { get; }

	// Token: 0x17001305 RID: 4869
	// (get) Token: 0x06007FCE RID: 32718 RVA: 0x001CD0B7 File Offset: 0x001CB2B7
	public readonly ERaidMode Mode { get; }

	// Token: 0x17001306 RID: 4870
	// (get) Token: 0x06007FCF RID: 32719 RVA: 0x001CD0BF File Offset: 0x001CB2BF
	public readonly EDateTime Time { get; }

	// Token: 0x06007FD0 RID: 32720 RVA: 0x001CD0C7 File Offset: 0x001CB2C7
	public TransitionStatusStruct(string targetLocation, bool training, ESideType side, ERaidMode mode, EDateTime time)
	{
		this.InTransition = 1;
		this.Location = targetLocation;
		this.Training = training;
		this.Side = side;
		this.Mode = mode;
		this.Time = time;
	}

	// Token: 0x04006BFD RID: 27645
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04006BFE RID: 27646
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04006BFF RID: 27647
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04006C00 RID: 27648
	[CompilerGenerated]
	[NonSerialized]
	public ESideType EsideType_0;

	// Token: 0x04006C01 RID: 27649
	[CompilerGenerated]
	[NonSerialized]
	public ERaidMode EraidMode_0;

	// Token: 0x04006C02 RID: 27650
	[CompilerGenerated]
	[NonSerialized]
	public EDateTime EdateTime_0;
}
