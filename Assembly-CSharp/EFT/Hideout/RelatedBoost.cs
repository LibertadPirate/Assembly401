using System;
using System.Collections.Generic;

namespace EFT.Hideout
{
	// Token: 0x0200143D RID: 5181
	[Serializable]
	public class RelatedBoost : RelatedData
	{
		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x0600A655 RID: 42581 RVA: 0x001E66A9 File Offset: 0x001E48A9
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Count > 0;
			}
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x0600A656 RID: 42582 RVA: 0x001E66C3 File Offset: 0x001E48C3
		public override EPanelType Type
		{
			get
			{
				return EPanelType.Boost;
			}
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x0600A657 RID: 42583 RVA: 0x001E66C6 File Offset: 0x001E48C6
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x040086A6 RID: 34470
		public List<Requirement> Data = new List<Requirement>();
	}
}
