using System;
using System.Runtime.CompilerServices;

// Token: 0x0200121C RID: 4636
public class GClass2300
{
	// Token: 0x17001610 RID: 5648
	// (get) Token: 0x0600919E RID: 37278 RVA: 0x001D9927 File Offset: 0x001D7B27
	public string SessionId { get; }

	// Token: 0x17001611 RID: 5649
	// (get) Token: 0x0600919F RID: 37279 RVA: 0x001D992F File Offset: 0x001D7B2F
	public string EncodedLogin { get; }

	// Token: 0x17001612 RID: 5650
	// (get) Token: 0x060091A0 RID: 37280 RVA: 0x001D9937 File Offset: 0x001D7B37
	public string ConfigPatch { get; }

	// Token: 0x17001613 RID: 5651
	// (get) Token: 0x060091A1 RID: 37281 RVA: 0x001D993F File Offset: 0x001D7B3F
	public string SelectedGame { get; }

	// Token: 0x060091A2 RID: 37282 RVA: 0x004B1F28 File Offset: 0x004B0128
	public GClass2300()
	{
		GClass1676 gclass = GClass1676.Create();
		this.SessionId = gclass.GetString("token", string.Empty);
		this.ConfigPatch = gclass.GetString("config", string.Empty);
		this.EncodedLogin = gclass.GetString(Class1481.smethod_0(), string.Empty);
		this.SelectedGame = gclass.GetString("game", "eft");
	}

	// Token: 0x040079C7 RID: 31175
	[NonSerialized]
	public const string String_0 = "game";

	// Token: 0x040079C8 RID: 31176
	[NonSerialized]
	public const string String_1 = "token";

	// Token: 0x040079C9 RID: 31177
	[NonSerialized]
	public const string String_2 = "config";

	// Token: 0x040079CA RID: 31178
	public const string EFT_NAME = "eft";

	// Token: 0x040079CB RID: 31179
	public const string ARENA_NAME = "arena";

	// Token: 0x040079CC RID: 31180
	[CompilerGenerated]
	[NonSerialized]
	public string String_3;

	// Token: 0x040079CD RID: 31181
	[CompilerGenerated]
	[NonSerialized]
	public string String_4;

	// Token: 0x040079CE RID: 31182
	[CompilerGenerated]
	[NonSerialized]
	public string String_5;

	// Token: 0x040079CF RID: 31183
	[CompilerGenerated]
	[NonSerialized]
	public string String_6;
}
