using System;
using EFT;
using EFT.Communications;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020014EE RID: 5358
public class GClass2537 : NotificationAbstractClass
{
	// Token: 0x170019B7 RID: 6583
	// (get) Token: 0x0600AAB3 RID: 43699 RVA: 0x001E99BB File Offset: 0x001E7BBB
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Alert;
		}
	}

	// Token: 0x170019B8 RID: 6584
	// (get) Token: 0x0600AAB4 RID: 43700 RVA: 0x004FDE6C File Offset: 0x004FC06C
	public override string Description
	{
		get
		{
			switch (this.BanType)
			{
			case EBanType.Chat:
				return "Reports/Chat/BanMessage".Localized(null);
			case EBanType.RagFair:
				return "Reports/Ragfair/BanMessage".Localized(null);
			case EBanType.Voip:
				return "Reports/Voip/BanMessage".Localized(null);
			case EBanType.Trading:
				return "Reports/Trading/BanMessage".Localized(null);
			case EBanType.Online:
				return "Reports/Online/BanMessage".Localized(null);
			case EBanType.Friends:
				return "Reports/Friends/BanMessage".Localized(null);
			case EBanType.ChangeNickname:
				return "Reports/ChangeNickname/BanMessage".Localized(null);
			default:
			{
				string text = "Unknown BanType - BanType";
				Debug.LogError(text);
				return text;
			}
			}
		}
	}

	// Token: 0x040089A4 RID: 35236
	[JsonProperty("banType")]
	public EBanType BanType;

	// Token: 0x040089A5 RID: 35237
	[JsonProperty("dateTime")]
	public long DateTime;
}
