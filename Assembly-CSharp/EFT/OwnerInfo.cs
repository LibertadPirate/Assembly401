using System;
using EFT.InventoryLogic;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001258 RID: 4696
	[Serializable]
	public class OwnerInfo
	{
		// Token: 0x060094A6 RID: 38054 RVA: 0x001DB57F File Offset: 0x001D977F
		public OwnerInfo(string id, EOwnerType type)
		{
			this.Id = id;
			this.Type = type;
		}

		// Token: 0x04007BA4 RID: 31652
		[JsonProperty("id")]
		public readonly string Id;

		// Token: 0x04007BA5 RID: 31653
		[JsonProperty("type")]
		public readonly EOwnerType Type;
	}
}
