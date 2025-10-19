using System;
using System.Collections.Generic;
using EFT.Communications;
using Newtonsoft.Json;

// Token: 0x020014DC RID: 5340
public class GClass2517 : GClass2516
{
	// Token: 0x1700199B RID: 6555
	// (get) Token: 0x0600AA81 RID: 43649 RVA: 0x001E9772 File Offset: 0x001E7972
	public override ENotificationIconType Icon
	{
		get
		{
			return ENotificationIconType.Friend;
		}
	}

	// Token: 0x1700199C RID: 6556
	// (get) Token: 0x0600AA82 RID: 43650 RVA: 0x001E9775 File Offset: 0x001E7975
	public override string Description
	{
		get
		{
			return string.Format("{0} wants to invite you to friends list".Localized(null), "Player".Localized(null));
		}
	}

	// Token: 0x1700199D RID: 6557
	// (get) Token: 0x0600AA83 RID: 43651 RVA: 0x001E9792 File Offset: 0x001E7992
	public override HashSet<string> RequestsCache
	{
		get
		{
			return GClass2517.HashSet_0;
		}
	}

	// Token: 0x04008993 RID: 35219
	[NonSerialized]
	public static HashSet<string> HashSet_0 = new HashSet<string>();

	// Token: 0x04008994 RID: 35220
	[JsonProperty("_id")]
	public string Id;
}
