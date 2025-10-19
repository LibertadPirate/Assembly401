using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001457 RID: 5207
	[Serializable]
	public class QuestRequirement : Requirement
	{
		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x0600A6DA RID: 42714 RVA: 0x001E6C8B File Offset: 0x001E4E8B
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.QuestComplete;
			}
		}

		// Token: 0x040086FB RID: 34555
		[JsonProperty("questId")]
		public string QuestId;
	}
}
