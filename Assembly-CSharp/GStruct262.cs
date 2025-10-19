using System;
using System.Runtime.CompilerServices;

// Token: 0x020011C2 RID: 4546
public struct GStruct262 : GInterface216<GStruct262>, GInterface217<GStruct262>
{
	// Token: 0x170015B4 RID: 5556
	// (get) Token: 0x06008EF9 RID: 36601 RVA: 0x001D7C3D File Offset: 0x001D5E3D
	// (set) Token: 0x06008EFA RID: 36602 RVA: 0x001D7C45 File Offset: 0x001D5E45
	public GInterface217<GStruct262> Nested { readonly get; set; }

	// Token: 0x06008EFB RID: 36603 RVA: 0x001D7C4E File Offset: 0x001D5E4E
	public bool TryUpdate(GStruct262 source)
	{
		if (this.GroupName != source.GroupName)
		{
			return false;
		}
		this.Value = source.Value;
		return true;
	}

	// Token: 0x040076A1 RID: 30369
	public string GroupName;

	// Token: 0x040076A2 RID: 30370
	public float Value;

	// Token: 0x040076A3 RID: 30371
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct262> Ginterface217_0;
}
