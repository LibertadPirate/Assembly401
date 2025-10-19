using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using UnityEngine;

// Token: 0x020007A6 RID: 1958
public class GClass929 : GInterface39
{
	// Token: 0x17000A35 RID: 2613
	// (get) Token: 0x06004163 RID: 16739 RVA: 0x001A3254 File Offset: 0x001A1454
	public int Hash { get; }

	// Token: 0x17000A36 RID: 2614
	// (get) Token: 0x06004164 RID: 16740 RVA: 0x001A325C File Offset: 0x001A145C
	// (set) Token: 0x06004165 RID: 16741 RVA: 0x001A3264 File Offset: 0x001A1464
	public Sprite Sprite { get; set; }

	// Token: 0x17000A37 RID: 2615
	// (get) Token: 0x06004166 RID: 16742 RVA: 0x001A326D File Offset: 0x001A146D
	public BindableEvent Changed { get; }

	// Token: 0x06004167 RID: 16743 RVA: 0x001A3275 File Offset: 0x001A1475
	public GClass929(int hash)
	{
		this.Hash = hash;
		this.Changed = new BindableEvent();
	}

	// Token: 0x040034F3 RID: 13555
	public bool IsGeneratedInRaid;

	// Token: 0x040034F4 RID: 13556
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x040034F5 RID: 13557
	[CompilerGenerated]
	[NonSerialized]
	public Sprite Sprite_0;

	// Token: 0x040034F6 RID: 13558
	[CompilerGenerated]
	[NonSerialized]
	public BindableEvent BindableEvent_0;
}
