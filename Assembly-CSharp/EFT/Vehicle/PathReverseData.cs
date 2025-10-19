using System;
using System.Collections.Generic;

namespace EFT.Vehicle
{
	// Token: 0x02001B61 RID: 7009
	[Serializable]
	public struct PathReverseData
	{
		// Token: 0x0600D51E RID: 54558 RVA: 0x002050E9 File Offset: 0x002032E9
		public PathReversePart GetNext(int indexCurrent)
		{
			return this.reverseParts[indexCurrent + 1];
		}

		// Token: 0x0400A466 RID: 42086
		public List<PathReversePart> reverseParts;
	}
}
