using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FD1 RID: 4049
public class GClass1855 : GClass1854
{
	// Token: 0x1700129C RID: 4764
	// (get) Token: 0x06007D8B RID: 32139 RVA: 0x001CBCB7 File Offset: 0x001C9EB7
	public override HashSet<EBodyModelPart> AllowedParts { get; } = new HashSet<EBodyModelPart>
	{
		EBodyModelPart.Body,
		EBodyModelPart.Feet,
		EBodyModelPart.Head,
		EBodyModelPart.Hands
	};

	// Token: 0x04006AAC RID: 27308
	public static readonly GClass1855 Default = new GClass1855();

	// Token: 0x04006AAD RID: 27309
	[CompilerGenerated]
	[NonSerialized]
	public HashSet<EBodyModelPart> HashSet_0;
}
