using System;

namespace EFT.Hideout
{
	// Token: 0x0200143F RID: 5183
	[Serializable]
	public class RelatedProduction : RelatedData
	{
		// Token: 0x0600A65D RID: 42589 RVA: 0x001E6719 File Offset: 0x001E4919
		public RelatedProduction()
		{
			this.Type = 6;
		}

		// Token: 0x0600A65E RID: 42590 RVA: 0x001E6728 File Offset: 0x001E4928
		public RelatedProduction(EPanelType panelType)
		{
			this.Type = panelType;
		}

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x0600A65F RID: 42591 RVA: 0x001E6737 File Offset: 0x001E4937
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Length != 0;
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x0600A660 RID: 42592 RVA: 0x001E674D File Offset: 0x001E494D
		public override EPanelType Type { get; }

		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x0600A661 RID: 42593 RVA: 0x001E6755 File Offset: 0x001E4955
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x040086A8 RID: 34472
		public ProductionBuildAbstractClass[] Data;
	}
}
