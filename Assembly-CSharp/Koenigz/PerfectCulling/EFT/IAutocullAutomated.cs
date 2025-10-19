using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BE7 RID: 3047
	public interface IAutocullAutomated
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06005EC5 RID: 24261
		// (set) Token: 0x06005EC6 RID: 24262
		bool IsAutocullVisible { get; set; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06005EC7 RID: 24263
		Bounds AutocullObjectBounds { get; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06005EC8 RID: 24264
		bool IsDynamicCullingObject { get; }
	}
}
