using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020011CA RID: 4554
public struct GStruct269 : GInterface217<GStruct269>
{
	// Token: 0x170015B9 RID: 5561
	// (get) Token: 0x06008F0D RID: 36621 RVA: 0x001D7D34 File Offset: 0x001D5F34
	// (set) Token: 0x06008F0E RID: 36622 RVA: 0x001D7D3C File Offset: 0x001D5F3C
	public GInterface217<GStruct269> Nested { readonly get; set; }

	// Token: 0x040076B5 RID: 30389
	public NetworkPlayer.ClientShot[] ClientShots;

	// Token: 0x040076B6 RID: 30390
	[CompilerGenerated]
	[NonSerialized]
	public GInterface217<GStruct269> Ginterface217_0;
}
