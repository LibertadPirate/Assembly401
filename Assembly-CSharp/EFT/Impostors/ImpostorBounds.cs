using System;
using UnityEngine;

namespace EFT.Impostors
{
	// Token: 0x02001546 RID: 5446
	[Serializable]
	public struct ImpostorBounds
	{
		// Token: 0x17001A43 RID: 6723
		// (get) Token: 0x0600ACF8 RID: 44280 RVA: 0x001EAEA8 File Offset: 0x001E90A8
		public static int Stride
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x04008B54 RID: 35668
		public Vector3 Center;

		// Token: 0x04008B55 RID: 35669
		public float Size;

		// Token: 0x04008B56 RID: 35670
		public float Near;

		// Token: 0x04008B57 RID: 35671
		public float Far;

		// Token: 0x04008B58 RID: 35672
		public Vector2 Padding;
	}
}
