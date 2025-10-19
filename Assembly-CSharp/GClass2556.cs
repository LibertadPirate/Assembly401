using System;
using EFT.Communications;
using EFT.UI;
using UnityEngine;

// Token: 0x020014EB RID: 5355
public class GClass2556 : GClass2554
{
	// Token: 0x170019B2 RID: 6578
	// (get) Token: 0x0600AAAA RID: 43690 RVA: 0x001E995B File Offset: 0x001E7B5B
	public override Color? BackgroundColor
	{
		get
		{
			return new Color?(new Color32(142, 142, 63, 200));
		}
	}

	// Token: 0x170019B3 RID: 6579
	// (get) Token: 0x0600AAAB RID: 43691 RVA: 0x001E997D File Offset: 0x001E7B7D
	public override bool ShowImmediately
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170019B4 RID: 6580
	// (get) Token: 0x0600AAAC RID: 43692 RVA: 0x001E9980 File Offset: 0x001E7B80
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Quest;
		}
	}

	// Token: 0x0600AAAD RID: 43693 RVA: 0x001E9983 File Offset: 0x001E7B83
	public GClass2556()
	{
		this.Duration = ENotificationDurationType.Long;
	}

	// Token: 0x0600AAAE RID: 43694 RVA: 0x001E9992 File Offset: 0x001E7B92
	public override BaseNotificationView CreateView(GInterface483 viewFactory)
	{
		return viewFactory.CreateNotificationView<GClass2556>(this);
	}

	// Token: 0x040089A1 RID: 35233
	public string Title;

	// Token: 0x040089A2 RID: 35234
	public EAchievementRarity Rarity;

	// Token: 0x040089A3 RID: 35235
	public Sprite Sprite;
}
