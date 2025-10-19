using System;
using System.Collections;
using System.Collections.Generic;

namespace EFT.Hideout
{
	// Token: 0x02001440 RID: 5184
	[Serializable]
	public class RelatedImprovement : RelatedData, IEnumerable<GClass2427>, IEnumerable
	{
		// Token: 0x170018E2 RID: 6370
		// (get) Token: 0x0600A662 RID: 42594 RVA: 0x001E675D File Offset: 0x001E495D
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Count > 0;
			}
		}

		// Token: 0x170018E3 RID: 6371
		// (get) Token: 0x0600A663 RID: 42595 RVA: 0x001E6777 File Offset: 0x001E4977
		public override EPanelType Type
		{
			get
			{
				return EPanelType.Improvement;
			}
		}

		// Token: 0x170018E4 RID: 6372
		// (get) Token: 0x0600A664 RID: 42596 RVA: 0x001E677A File Offset: 0x001E497A
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x0600A665 RID: 42597 RVA: 0x001E6782 File Offset: 0x001E4982
		public IEnumerator<GClass2427> GetEnumerator()
		{
			return this.Data.GetEnumerator();
		}

		// Token: 0x0600A666 RID: 42598 RVA: 0x001E6794 File Offset: 0x001E4994
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040086AA RID: 34474
		public List<GClass2427> Data = new List<GClass2427>();
	}
}
