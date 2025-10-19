using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using UnityEngine;

// Token: 0x02001C81 RID: 7297
public class GClass3685 : GInterface39
{
	// Token: 0x17002656 RID: 9814
	// (get) Token: 0x0600DCAA RID: 56490 RVA: 0x00209F22 File Offset: 0x00208122
	public int Hash { get; }

	// Token: 0x17002657 RID: 9815
	// (get) Token: 0x0600DCAB RID: 56491 RVA: 0x00209F2A File Offset: 0x0020812A
	// (set) Token: 0x0600DCAC RID: 56492 RVA: 0x00209F32 File Offset: 0x00208132
	public Sprite Sprite { get; set; }

	// Token: 0x17002658 RID: 9816
	// (get) Token: 0x0600DCAD RID: 56493 RVA: 0x00209F3B File Offset: 0x0020813B
	public BindableEvent Changed { get; }

	// Token: 0x0600DCAE RID: 56494 RVA: 0x00209F43 File Offset: 0x00208143
	public GClass3685(int hash)
	{
		this.Hash = hash;
		this.Changed = new BindableEvent();
	}

	// Token: 0x0400A82D RID: 43053
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A82E RID: 43054
	[CompilerGenerated]
	[NonSerialized]
	public Sprite Sprite_0;

	// Token: 0x0400A82F RID: 43055
	[CompilerGenerated]
	[NonSerialized]
	public BindableEvent BindableEvent_0;
}
