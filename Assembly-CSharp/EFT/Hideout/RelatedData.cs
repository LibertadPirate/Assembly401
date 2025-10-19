using System;
using Newtonsoft.Json;

namespace EFT.Hideout
{
	// Token: 0x02001438 RID: 5176
	public abstract class RelatedData
	{
		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x0600A63C RID: 42556
		[JsonIgnore]
		public abstract bool IsActive { get; }

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x0600A63D RID: 42557
		[JsonIgnore]
		public abstract EPanelType Type { get; }

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x0600A63E RID: 42558
		[JsonIgnore]
		public abstract object Value { get; }

		// Token: 0x0600A63F RID: 42559 RVA: 0x001E65C7 File Offset: 0x001E47C7
		public RelatedData()
		{
		}
	}
}
