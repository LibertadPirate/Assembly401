using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000DA3 RID: 3491
	public class TriggerEventBroadcaster : MonoBehaviour
	{
		// Token: 0x06006B58 RID: 27480 RVA: 0x001BF9FD File Offset: 0x001BDBFD
		public void OnTriggerEnter(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerEnter", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06006B59 RID: 27481 RVA: 0x001BFA1F File Offset: 0x001BDC1F
		public void OnTriggerStay(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerStay", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06006B5A RID: 27482 RVA: 0x001BFA41 File Offset: 0x001BDC41
		public void OnTriggerExit(Collider collider)
		{
			if (this.target != null)
			{
				this.target.SendMessage("OnTriggerExit", collider, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x04005E15 RID: 24085
		public GameObject target;
	}
}
