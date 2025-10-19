using System;

namespace EFT.Hideout
{
	// Token: 0x0200143C RID: 5180
	[Serializable]
	public class RelatedConstructionTime : RelatedData
	{
		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x0600A651 RID: 42577 RVA: 0x001E668E File Offset: 0x001E488E
		public override bool IsActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x0600A652 RID: 42578 RVA: 0x001E6691 File Offset: 0x001E4891
		public override EPanelType Type
		{
			get
			{
				return EPanelType.ConstructionTime;
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x0600A653 RID: 42579 RVA: 0x001E6694 File Offset: 0x001E4894
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x040086A5 RID: 34469
		public float Data;
	}
}
