using System;
using UnityEngine;

namespace MultiFlare
{
	// Token: 0x020009A3 RID: 2467
	[Serializable]
	public class FlareOverlapSettings : BatchSettings
	{
		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x060050E7 RID: 20711 RVA: 0x001ADDD4 File Offset: 0x001ABFD4
		public int MaxNeighborCount
		{
			get
			{
				return this._maxNeighborCount;
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x060050E8 RID: 20712 RVA: 0x001ADDDC File Offset: 0x001ABFDC
		public float SearchRange
		{
			get
			{
				return this._searchRange;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x060050E9 RID: 20713 RVA: 0x001ADDE4 File Offset: 0x001ABFE4
		public float MaxScaleMultiplier
		{
			get
			{
				return this._maxScaleMultiplier;
			}
		}

		// Token: 0x0400479B RID: 18331
		[SerializeField]
		public int _maxNeighborCount;

		// Token: 0x0400479C RID: 18332
		[SerializeField]
		public float _searchRange;

		// Token: 0x0400479D RID: 18333
		[SerializeField]
		public float _maxScaleMultiplier;
	}
}
