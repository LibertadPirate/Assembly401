using System;
using System.Runtime.CompilerServices;
using EFT.Hideout;

// Token: 0x02001398 RID: 5016
public abstract class GClass2415
{
	// Token: 0x17001795 RID: 6037
	// (get) Token: 0x0600A03B RID: 41019 RVA: 0x001E288A File Offset: 0x001E0A8A
	// (set) Token: 0x0600A03C RID: 41020 RVA: 0x001E2892 File Offset: 0x001E0A92
	public bool MainObject { get; set; }

	// Token: 0x17001796 RID: 6038
	// (get) Token: 0x0600A03D RID: 41021 RVA: 0x001E289B File Offset: 0x001E0A9B
	// (set) Token: 0x0600A03E RID: 41022 RVA: 0x001E28A3 File Offset: 0x001E0AA3
	public MultiObjectAmbiance.AmbianceAffectedObjects Parent { get; set; }

	// Token: 0x0600A03F RID: 41023
	public abstract void PerformTransition();

	// Token: 0x0600A040 RID: 41024
	public abstract void Destroy();

	// Token: 0x0600A041 RID: 41025
	public abstract void Disable();

	// Token: 0x0600A042 RID: 41026 RVA: 0x001E28AC File Offset: 0x001E0AAC
	public GClass2415()
	{
	}

	// Token: 0x040082E1 RID: 33505
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040082E2 RID: 33506
	[CompilerGenerated]
	[NonSerialized]
	public MultiObjectAmbiance.AmbianceAffectedObjects AmbianceAffectedObjects_0;
}
