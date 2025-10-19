using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02000FD2 RID: 4050
public class GClass1856 : GClass1854
{
	// Token: 0x1700129D RID: 4765
	// (get) Token: 0x06007D8E RID: 32142 RVA: 0x001CBCFE File Offset: 0x001C9EFE
	public override HashSet<EBodyModelPart> AllowedParts { get; } = new HashSet<EBodyModelPart>
	{
		EBodyModelPart.Body,
		EBodyModelPart.Feet,
		EBodyModelPart.Head
	};

	// Token: 0x04006AAE RID: 27310
	public static readonly GClass1856 Default = new GClass1856();

	// Token: 0x04006AAF RID: 27311
	[CompilerGenerated]
	[NonSerialized]
	public HashSet<EBodyModelPart> HashSet_0;
}
