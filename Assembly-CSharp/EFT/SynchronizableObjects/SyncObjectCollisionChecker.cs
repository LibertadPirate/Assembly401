using System;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B4 RID: 5556
	public class SyncObjectCollisionChecker : MonoBehaviour
	{
		// Token: 0x0600AF8E RID: 44942 RVA: 0x001ECC25 File Offset: 0x001EAE25
		public void Awake()
		{
			if (this._synchronizableObject == null)
			{
				this._synchronizableObject = base.transform.parent.GetComponent<SynchronizableObject>();
			}
		}

		// Token: 0x0600AF8F RID: 44943 RVA: 0x001ECC4B File Offset: 0x001EAE4B
		public void OnTriggerEnter(Collider colliderComponent)
		{
			this._synchronizableObject.CollisionEnter(colliderComponent);
		}

		// Token: 0x04008E32 RID: 36402
		[SerializeField]
		private SynchronizableObject _synchronizableObject;
	}
}
