using System;
using EFT;
using EFT.Customization;
using Newtonsoft.Json;

// Token: 0x02001C77 RID: 7287
public class GClass3679 : GClass3672
{
	// Token: 0x17002648 RID: 9800
	// (get) Token: 0x0600DC8F RID: 56463 RVA: 0x00209E6B File Offset: 0x0020806B
	public override ECustomizationItemCategory Category
	{
		get
		{
			return ECustomizationItemCategory.Hideout;
		}
	}

	// Token: 0x0400A80D RID: 43021
	[JsonProperty("AssetPath")]
	public ResourceKey Prefab;

	// Token: 0x0400A80E RID: 43022
	[JsonProperty("hideGarbage")]
	public bool HideGarbage;
}
