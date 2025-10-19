using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT.Autotest
{
	// Token: 0x02000C2A RID: 3114
	public class PerfectCullingAutoTestCamera : MonoBehaviour
	{
		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06006072 RID: 24690 RVA: 0x001B8590 File Offset: 0x001B6790
		public int RenderTextureSize
		{
			get
			{
				return this._renderTextureSize;
			}
		}

		// Token: 0x040054BE RID: 21694
		[SerializeField]
		private int _renderTextureSize = 2048;
	}
}
