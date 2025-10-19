using System;

namespace EFT.Hideout
{
	// Token: 0x02001451 RID: 5201
	[Serializable]
	public class ToolRequirement : ItemRequirement
	{
		// Token: 0x17001900 RID: 6400
		// (get) Token: 0x0600A6B0 RID: 42672 RVA: 0x001E6AF0 File Offset: 0x001E4CF0
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Tool;
			}
		}
	}
}
