using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Impostors;

// Token: 0x0200154E RID: 5454
public class Class2101
{
	// Token: 0x17001A56 RID: 6742
	// (get) Token: 0x0600AD24 RID: 44324 RVA: 0x001EAFA6 File Offset: 0x001E91A6
	public uint UInt32_0 { get; }

	// Token: 0x17001A57 RID: 6743
	// (get) Token: 0x0600AD25 RID: 44325 RVA: 0x001EAFAE File Offset: 0x001E91AE
	public List<AmplifyImpostorsArrayElement> List_0 { get; }

	// Token: 0x0600AD26 RID: 44326 RVA: 0x001EAFB6 File Offset: 0x001E91B6
	public Class2101(uint id)
	{
		this.UInt32_0 = id;
		this.List_0 = new List<AmplifyImpostorsArrayElement>();
	}

	// Token: 0x04008B80 RID: 35712
	[CompilerGenerated]
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04008B81 RID: 35713
	[CompilerGenerated]
	[NonSerialized]
	public List<AmplifyImpostorsArrayElement> List_0_1;
}
