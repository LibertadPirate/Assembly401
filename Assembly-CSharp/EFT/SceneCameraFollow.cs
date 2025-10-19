using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012FD RID: 4861
	public class SceneCameraFollow : MonoBehaviour
	{
		// Token: 0x17001739 RID: 5945
		// (get) Token: 0x06009C72 RID: 40050 RVA: 0x001DFB9E File Offset: 0x001DDD9E
		public Camera Camera_0
		{
			get
			{
				if (this.camera_0 == null)
				{
					this.camera_0 = base.GetComponent<Camera>();
				}
				return this.camera_0;
			}
		}

		// Token: 0x06009C73 RID: 40051 RVA: 0x001DFBC0 File Offset: 0x001DDDC0
		public void Update()
		{
		}

		// Token: 0x06009C74 RID: 40052 RVA: 0x004D6890 File Offset: 0x004D4A90
		public static void smethod_0(Camera follower, Camera target)
		{
			Transform transform = target.transform;
			Transform transform2 = follower.transform;
			transform2.position = transform.position;
			transform2.rotation = transform.rotation;
		}

		// Token: 0x04007EE1 RID: 32481
		private Camera camera_0;
	}
}
