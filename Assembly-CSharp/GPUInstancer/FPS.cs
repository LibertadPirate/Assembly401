using System;
using System.Collections;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C3A RID: 3130
	public class FPS : MonoBehaviour
	{
		// Token: 0x060060EA RID: 24810 RVA: 0x001B8AF2 File Offset: 0x001B6CF2
		public IEnumerator Start()
		{
			FPS.Class873 @class = new FPS.Class873(0);
			@class.fps_0 = this;
			return @class;
		}

		// Token: 0x0400558B RID: 21899
		public float FPSCount;
	}
}
