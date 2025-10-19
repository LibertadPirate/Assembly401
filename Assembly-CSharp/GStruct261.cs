using System;
using System.Runtime.CompilerServices;

// Token: 0x020011C1 RID: 4545
public struct GStruct261 : GInterface216<GStruct261>, GInterface217<GStruct261>
{
	// Token: 0x170015B3 RID: 5555
	// (get) Token: 0x06008EF6 RID: 36598 RVA: 0x001D7BF5 File Offset: 0x001D5DF5
	// (set) Token: 0x06008EF7 RID: 36599 RVA: 0x001D7BFD File Offset: 0x001D5DFD
	public GInterface217<GStruct261> Nested { readonly get; set; }

	// Token: 0x06008EF8 RID: 36600 RVA: 0x001D7C06 File Offset: 0x001D5E06
	public bool TryUpdate(GStruct261 source)
	{
		if (this.SkillId != source.SkillId)
		{
			return false;
		}
		this.Value = source.Value;
		this.Effectiveness = source.Effectiveness;
		this.PointsEarned = source.PointsEarned;
		return true;
	}

	// Token: 0x0400769C RID: 30364
	public byte SkillId;

	// Token: 0x0400769D RID: 30365
	public float Value;

	// Token: 0x0400769E RID: 30366
	public float Effectiveness;

	// Token: 0x0400769F RID: 30367
	public float PointsEarned;

	// Token: 0x040076A0 RID: 30368
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct261> Ginterface217_0;
}
