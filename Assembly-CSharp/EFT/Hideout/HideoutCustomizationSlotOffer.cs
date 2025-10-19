using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x020013B3 RID: 5043
	[Serializable]
	public class HideoutCustomizationSlotOffer : HideoutCustomizationOffer
	{
		// Token: 0x04008396 RID: 33686
		[JsonProperty("slotId")]
		public string SlotId;

		// Token: 0x04008397 RID: 33687
		[JsonProperty("areaTypeId")]
		public EAreaType AreaType;
	}
}
