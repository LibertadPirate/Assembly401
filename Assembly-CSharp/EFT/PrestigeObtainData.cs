using System;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02001254 RID: 4692
	[Serializable]
	public class PrestigeObtainData
	{
		// Token: 0x060093D2 RID: 37842 RVA: 0x001DB0D5 File Offset: 0x001D92D5
		public PrestigeObtainData(MongoID itemId, LocationInGrid locationInGrid)
		{
			this.ItemId = itemId;
			this.LocationInGrid = locationInGrid;
		}

		// Token: 0x04007B69 RID: 31593
		[JsonProperty("id")]
		public MongoID ItemId;

		// Token: 0x04007B6A RID: 31594
		[JsonProperty("location")]
		public LocationInGrid LocationInGrid;
	}
}
