using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BE3 RID: 3043
	public class CullingGridContent : MonoBehaviour
	{
		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06005E9E RID: 24222 RVA: 0x001B7418 File Offset: 0x001B5618
		public CullingGridCellContent[] CellContent
		{
			get
			{
				return this._cellContent;
			}
		}

		// Token: 0x040053AF RID: 21423
		[SerializeField]
		private CullingGridCellContent[] _cellContent;
	}
}
