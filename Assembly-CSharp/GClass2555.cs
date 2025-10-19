using System;
using System.Runtime.CompilerServices;
using EFT.Communications;
using UnityEngine;

// Token: 0x020014EA RID: 5354
public class GClass2555 : GClass2554
{
	// Token: 0x170019AF RID: 6575
	// (get) Token: 0x0600AAA5 RID: 43685 RVA: 0x001E9923 File Offset: 0x001E7B23
	public override Color? BackgroundColor
	{
		get
		{
			return new Color?(new Color32(35, 35, 15, 200));
		}
	}

	// Token: 0x170019B0 RID: 6576
	// (get) Token: 0x0600AAA6 RID: 43686 RVA: 0x001E993F File Offset: 0x001E7B3F
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Quest;
		}
	}

	// Token: 0x170019B1 RID: 6577
	// (get) Token: 0x0600AAA7 RID: 43687 RVA: 0x001E9942 File Offset: 0x001E7B42
	// (set) Token: 0x0600AAA8 RID: 43688 RVA: 0x001E994A File Offset: 0x001E7B4A
	public override bool ShowImmediately { get; set; }

	// Token: 0x040089A0 RID: 35232
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
