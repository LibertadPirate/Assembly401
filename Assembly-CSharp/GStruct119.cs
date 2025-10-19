using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CA6 RID: 3238
public struct GStruct119 : GInterface119
{
	// Token: 0x17000E22 RID: 3618
	// (get) Token: 0x0600647B RID: 25723 RVA: 0x001BADD9 File Offset: 0x001B8FD9
	// (set) Token: 0x0600647C RID: 25724 RVA: 0x001BADE1 File Offset: 0x001B8FE1
	public double remoteTime { readonly get; set; }

	// Token: 0x17000E23 RID: 3619
	// (get) Token: 0x0600647D RID: 25725 RVA: 0x001BADEA File Offset: 0x001B8FEA
	// (set) Token: 0x0600647E RID: 25726 RVA: 0x001BADF2 File Offset: 0x001B8FF2
	public double localTime { readonly get; set; }

	// Token: 0x0600647F RID: 25727 RVA: 0x001BADFB File Offset: 0x001B8FFB
	public GStruct119(double remoteTime, double localTime)
	{
		this.remoteTime = remoteTime;
		this.localTime = localTime;
	}

	// Token: 0x0400590E RID: 22798
	[CompilerGenerated]
	[NonSerialized]
	public double Double_0;

	// Token: 0x0400590F RID: 22799
	[CompilerGenerated]
	[NonSerialized]
	public double Double_1;
}
