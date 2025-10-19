using System;
using System.Collections;
using System.Collections.Generic;

namespace EFT.Hideout
{
	// Token: 0x0200143B RID: 5179
	[Serializable]
	public class RelatedBonuses : RelatedData, IEnumerable<SkillBonusAbstractClass>, IEnumerable
	{
		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x0600A64B RID: 42571 RVA: 0x001E663C File Offset: 0x001E483C
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Count > 0;
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x0600A64C RID: 42572 RVA: 0x001E6656 File Offset: 0x001E4856
		public override EPanelType Type
		{
			get
			{
				return EPanelType.Bonuses;
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x0600A64D RID: 42573 RVA: 0x001E6659 File Offset: 0x001E4859
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x0600A64E RID: 42574 RVA: 0x001E6661 File Offset: 0x001E4861
		public IEnumerator<SkillBonusAbstractClass> GetEnumerator()
		{
			return this.Data.GetEnumerator();
		}

		// Token: 0x0600A64F RID: 42575 RVA: 0x001E6673 File Offset: 0x001E4873
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040086A4 RID: 34468
		public List<SkillBonusAbstractClass> Data = new List<SkillBonusAbstractClass>();
	}
}
