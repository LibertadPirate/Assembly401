using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001453 RID: 5203
	[Serializable]
	public class ResourceRequirement : Requirement
	{
		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x0600A6CA RID: 42698 RVA: 0x001E6BBC File Offset: 0x001E4DBC
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Resource;
			}
		}

		// Token: 0x040086F1 RID: 34545
		[JsonProperty("templateId")]
		public string TemplateId;

		// Token: 0x040086F2 RID: 34546
		[JsonProperty("resource")]
		public int Resource;
	}
}
