using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C64 RID: 3172
	public class GPUInstancerFloatingOriginHandler : MonoBehaviour
	{
		// Token: 0x06006255 RID: 25173 RVA: 0x001B97E9 File Offset: 0x001B79E9
		public void OnEnable()
		{
			this.vector3_0 = base.transform.position;
			base.transform.hasChanged = false;
		}

		// Token: 0x06006256 RID: 25174 RVA: 0x004119FC File Offset: 0x0040FBFC
		public void Update()
		{
			if (base.transform.hasChanged && base.transform.position != this.vector3_0)
			{
				foreach (GPUInstancerManager gpuinstancerManager in this.gPUIManagers)
				{
					if (gpuinstancerManager != null)
					{
						GClass1257.SetGlobalPositionOffset(gpuinstancerManager, base.transform.position - this.vector3_0);
					}
				}
				this.vector3_0 = base.transform.position;
				base.transform.hasChanged = false;
			}
		}

		// Token: 0x040057AC RID: 22444
		public List<GPUInstancerManager> gPUIManagers;

		// Token: 0x040057AD RID: 22445
		private Vector3 vector3_0;
	}
}
