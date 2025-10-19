using System;

namespace EFT.Hideout
{
	// Token: 0x02001442 RID: 5186
	[Serializable]
	public class RelatedInteractions : RelatedData
	{
		// Token: 0x170018E5 RID: 6373
		// (get) Token: 0x0600A66B RID: 42603 RVA: 0x001E67C2 File Offset: 0x001E49C2
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Actions.Count > 0;
			}
		}

		// Token: 0x170018E6 RID: 6374
		// (get) Token: 0x0600A66C RID: 42604 RVA: 0x001E67E1 File Offset: 0x001E49E1
		public override EPanelType Type
		{
			get
			{
				return EPanelType.Interactions;
			}
		}

		// Token: 0x170018E7 RID: 6375
		// (get) Token: 0x0600A66D RID: 42605 RVA: 0x001E67E5 File Offset: 0x001E49E5
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x040086AC RID: 34476
		public ActionsReturnClass Data = new ActionsReturnClass();
	}
}
