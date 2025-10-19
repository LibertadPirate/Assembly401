using System;
using UnityEngine;

namespace EFT.Impostors
{
	// Token: 0x02001556 RID: 5462
	[Serializable]
	public struct ImpostorVertex
	{
		// Token: 0x17001A5F RID: 6751
		// (get) Token: 0x0600AD69 RID: 44393 RVA: 0x001EB368 File Offset: 0x001E9568
		public static int Stride
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x04008BB5 RID: 35765
		public Vector4 Vertex;
	}
}
