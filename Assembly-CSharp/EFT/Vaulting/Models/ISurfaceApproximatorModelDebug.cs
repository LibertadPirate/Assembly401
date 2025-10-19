using System;
using System.Collections.Generic;

namespace EFT.Vaulting.Models
{
	// Token: 0x02001649 RID: 5705
	public interface ISurfaceApproximatorModelDebug
	{
		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x0600B53C RID: 46396
		// (set) Token: 0x0600B53D RID: 46397
		float Tolerance { get; set; }

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x0600B53E RID: 46398
		List<VaultingPoint> ResultPoints { get; }

		// Token: 0x0600B53F RID: 46399
		List<VaultingPoint> Approximate(List<VaultingPoint> points);
	}
}
