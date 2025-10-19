using System;
using Diz.Binding;
using UnityEngine;

// Token: 0x020007A4 RID: 1956
public interface GInterface39
{
	// Token: 0x17000A32 RID: 2610
	// (get) Token: 0x0600415D RID: 16733
	int Hash { get; }

	// Token: 0x17000A33 RID: 2611
	// (get) Token: 0x0600415F RID: 16735
	// (set) Token: 0x0600415E RID: 16734
	Sprite Sprite { get; set; }

	// Token: 0x17000A34 RID: 2612
	// (get) Token: 0x06004160 RID: 16736
	BindableEvent Changed { get; }
}
