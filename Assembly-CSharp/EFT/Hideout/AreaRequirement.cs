using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001450 RID: 5200
	[Serializable]
	public class AreaRequirement : Requirement
	{
		// Token: 0x170018FE RID: 6398
		// (get) Token: 0x0600A6AB RID: 42667 RVA: 0x001E6AA0 File Offset: 0x001E4CA0
		// (set) Token: 0x0600A6AC RID: 42668 RVA: 0x001E6AA8 File Offset: 0x001E4CA8
		[JsonIgnore]
		public AreaData AreaData { get; set; }

		// Token: 0x170018FF RID: 6399
		// (get) Token: 0x0600A6AD RID: 42669 RVA: 0x001E6AB1 File Offset: 0x001E4CB1
		public override ERequirementType Type
		{
			get
			{
				return ERequirementType.Area;
			}
		}

		// Token: 0x0600A6AE RID: 42670 RVA: 0x001E6AB4 File Offset: 0x001E4CB4
		public void Test(Dictionary<EAreaType, AreaData> areaData)
		{
			this.AreaData = areaData[this.AreaType];
			if (this.AreaData == null)
			{
				return;
			}
			base.TestRequirement(this.AreaData.CurrentLevel, this.RequiredLevel);
		}

		// Token: 0x040086E5 RID: 34533
		[JsonProperty("areaType")]
		public EAreaType AreaType;

		// Token: 0x040086E6 RID: 34534
		[JsonProperty("requiredLevel")]
		public int RequiredLevel;
	}
}
