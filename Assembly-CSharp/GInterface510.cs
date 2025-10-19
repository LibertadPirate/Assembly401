using System;

// Token: 0x0200210E RID: 8462
public interface GInterface510
{
	// Token: 0x0601089E RID: 67742
	void Initialize(GInterface510 settings);

	// Token: 0x17002BB7 RID: 11191
	// (get) Token: 0x0601089F RID: 67743
	GInterface509 ComputableUnitSettings { get; }

	// Token: 0x17002BB8 RID: 11192
	// (get) Token: 0x060108A0 RID: 67744
	GInterface511 PhysicalSettings { get; }

	// Token: 0x17002BB9 RID: 11193
	// (get) Token: 0x060108A1 RID: 67745
	GInterface512 VisualSettings { get; }

	// Token: 0x17002BBA RID: 11194
	// (get) Token: 0x060108A2 RID: 67746
	GInterface508 BackBlastSettings { get; }
}
