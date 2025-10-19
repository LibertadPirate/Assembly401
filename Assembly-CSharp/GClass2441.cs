using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x020013DA RID: 5082
public class GClass2441 : ProductionBuildAbstractClass
{
	// Token: 0x1700183D RID: 6205
	// (get) Token: 0x0600A377 RID: 41847 RVA: 0x001E48CE File Offset: 0x001E2ACE
	public override EOwnerType SchemeOwnerType
	{
		get
		{
			return EOwnerType.ScavCase;
		}
	}

	// Token: 0x040084BA RID: 33978
	[JsonProperty("endProducts")]
	public GClass2444 endProducts;
}
