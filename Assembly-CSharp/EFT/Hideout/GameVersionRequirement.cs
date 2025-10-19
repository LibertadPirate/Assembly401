using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001458 RID: 5208
	[Serializable]
	public class GameVersionRequirement : Requirement
	{
		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x0600A6DC RID: 42716 RVA: 0x001E6C96 File Offset: 0x001E4E96
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.GameVersion;
			}
		}

		// Token: 0x040086FC RID: 34556
		[JsonProperty("GameVersions")]
		public string[] GameVersions;
	}
}
