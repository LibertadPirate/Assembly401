using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Vaulting.Models
{
	// Token: 0x0200164C RID: 5708
	public interface IGridPointsModelDebug : GInterface297
	{
		// Token: 0x17001C9A RID: 7322
		// (get) Token: 0x0600B558 RID: 46424
		Vector3 GridRootPosition { get; }

		// Token: 0x17001C9B RID: 7323
		// (get) Token: 0x0600B559 RID: 46425
		List<Vector3> FrontFromPositions { get; }

		// Token: 0x17001C9C RID: 7324
		// (get) Token: 0x0600B55A RID: 46426
		List<Vector3> TopFromPositions { get; }
	}
}
