using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001236 RID: 4662
	public class AudioListenerConsistencyManager : MonoBehaviour
	{
		// Token: 0x06009323 RID: 37667 RVA: 0x001DA8AD File Offset: 0x001D8AAD
		public void Awake()
		{
			this.transform_1 = base.transform;
			this.Reset();
		}

		// Token: 0x06009324 RID: 37668 RVA: 0x001DA8C1 File Offset: 0x001D8AC1
		public void Follow(Transform target)
		{
			this.transform_0 = target;
			if (this.transform_0 == null)
			{
				this.Reset();
			}
		}

		// Token: 0x06009325 RID: 37669 RVA: 0x001DA8DE File Offset: 0x001D8ADE
		public void Update()
		{
			if (this.transform_0 != null)
			{
				this.transform_1.SetPositionAndRotation(this.transform_0.position, this.transform_0.rotation);
			}
		}

		// Token: 0x06009326 RID: 37670 RVA: 0x001DA90F File Offset: 0x001D8B0F
		public void Reset()
		{
			this.transform_0 = null;
			if (this.transform_1 != null)
			{
				this.transform_1.SetPositionAndRotation(this.vector3_0, Quaternion.identity);
			}
		}

		// Token: 0x04007A98 RID: 31384
		private Transform transform_0;

		// Token: 0x04007A99 RID: 31385
		private Transform transform_1;

		// Token: 0x04007A9A RID: 31386
		private readonly Vector3 vector3_0 = new Vector3(0f, -1000f, 0f);
	}
}
