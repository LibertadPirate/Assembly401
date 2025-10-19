using System;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020014EF RID: 5359
public class GClass2538 : NotificationAbstractClass
{
	// Token: 0x170019B9 RID: 6585
	// (get) Token: 0x0600AAB6 RID: 43702 RVA: 0x004FDF04 File Offset: 0x004FC104
	public override string Description
	{
		get
		{
			switch (this.BanType)
			{
			case EBanType.Chat:
				return "Reports/Chat/UnBanMessage".Localized(null);
			case EBanType.RagFair:
				return "Reports/Ragfair/UnBanMessage".Localized(null);
			case EBanType.Voip:
				return "Reports/Voip/UnBanMessage".Localized(null);
			case EBanType.Trading:
				return "Reports/Trading/UnBanMessage".Localized(null);
			case EBanType.Online:
				return "Reports/Online/UnBanMessage".Localized(null);
			case EBanType.Friends:
				return "Reports/Friends/UnBanMessage".Localized(null);
			case EBanType.ChangeNickname:
				return "Reports/ChangeNickname/UnBanMessage".Localized(null);
			default:
			{
				string text = "Unknown BanType - BanType";
				Debug.LogError(text);
				return text;
			}
			}
		}
	}

	// Token: 0x040089A6 RID: 35238
	[JsonProperty("banType")]
	public EBanType BanType;
}
