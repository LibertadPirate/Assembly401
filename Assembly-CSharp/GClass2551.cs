using System;
using System.Runtime.CompilerServices;
using EFT.Communications;
using UnityEngine;

// Token: 0x02001500 RID: 5376
public class GClass2551 : NotificationAbstractClass
{
	// Token: 0x170019D9 RID: 6617
	// (get) Token: 0x0600AAEB RID: 43755 RVA: 0x001E9C2A File Offset: 0x001E7E2A
	public override string Description { get; }

	// Token: 0x170019DA RID: 6618
	// (get) Token: 0x0600AAEC RID: 43756 RVA: 0x001E9C32 File Offset: 0x001E7E32
	public override ENotificationIconType Icon { get; }

	// Token: 0x170019DB RID: 6619
	// (get) Token: 0x0600AAED RID: 43757 RVA: 0x001E9C3A File Offset: 0x001E7E3A
	public override Color? TextColor { get; }

	// Token: 0x0600AAEE RID: 43758 RVA: 0x001E9C42 File Offset: 0x001E7E42
	public GClass2551(string description, ENotificationDurationType duration = ENotificationDurationType.Default, ENotificationIconType icon = ENotificationIconType.Default, Color? textColor = null)
	{
		this.Description = description;
		this.Duration = duration;
		this.Icon = icon;
		this.TextColor = textColor;
	}

	// Token: 0x040089BA RID: 35258
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040089BB RID: 35259
	[CompilerGenerated]
	[NonSerialized]
	public ENotificationIconType EnotificationIconType_0;

	// Token: 0x040089BC RID: 35260
	[CompilerGenerated]
	[NonSerialized]
	public Color? Nullable_0;
}
