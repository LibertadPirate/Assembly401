using System;
using UnityEngine;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001317 RID: 4887
	[ExecuteAlways]
	[RequireComponent(typeof(CloudController))]
	public class CloudLayerAnimationBridge : AnimationBridge<CloudProxy, CloudLayer>
	{
		// Token: 0x06009CDF RID: 40159 RVA: 0x001E00FE File Offset: 0x001DE2FE
		public void Awake()
		{
			this.gparam_0 = base.gameObject.GetComponent<CloudController>().Settings;
		}
	}
}
