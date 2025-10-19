using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C61 RID: 3169
	[RequireComponent(typeof(Camera))]
	public class GPUInstancerCameraHandler : MonoBehaviour
	{
		// Token: 0x06006225 RID: 25125 RVA: 0x001B9640 File Offset: 0x001B7840
		public void OnEnable()
		{
			if (!this.camera_0)
			{
				this.camera_0 = base.GetComponent<Camera>();
			}
			this.bool_0 = false;
		}

		// Token: 0x06006226 RID: 25126 RVA: 0x001B9662 File Offset: 0x001B7862
		public void OnDisable()
		{
			this.bool_0 = false;
		}

		// Token: 0x06006227 RID: 25127 RVA: 0x0040F9FC File Offset: 0x0040DBFC
		public void Update()
		{
			if (this.camera_0.isActiveAndEnabled && !this.bool_0)
			{
				GClass1257.SetCamera(this.camera_0);
				this.bool_0 = true;
				return;
			}
			if (!this.camera_0.isActiveAndEnabled && this.bool_0)
			{
				this.bool_0 = false;
			}
		}

		// Token: 0x04005799 RID: 22425
		private Camera camera_0;

		// Token: 0x0400579A RID: 22426
		private bool bool_0;
	}
}
