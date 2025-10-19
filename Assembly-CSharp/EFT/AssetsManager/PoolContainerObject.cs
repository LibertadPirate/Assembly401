using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.AssetsManager
{
	// Token: 0x020020D9 RID: 8409
	public class PoolContainerObject : MonoBehaviour
	{
		// Token: 0x17002B74 RID: 11124
		// (get) Token: 0x0601070B RID: 67339 RVA: 0x0022B0FD File Offset: 0x002292FD
		// (set) Token: 0x0601070C RID: 67340 RVA: 0x0022B105 File Offset: 0x00229305
		public GameObject OriginGameObject
		{
			get
			{
				return this._originGameObject;
			}
			set
			{
				this._originGameObject = value;
			}
		}

		// Token: 0x0601070D RID: 67341 RVA: 0x0022B10E File Offset: 0x0022930E
		public void AddToContainer(AssetPoolObject poolObject)
		{
			if (this == null)
			{
				return;
			}
			this.PoolObjects.Add(poolObject);
			poolObject.transform.SetParent(base.transform, false);
		}

		// Token: 0x0601070E RID: 67342 RVA: 0x0022B138 File Offset: 0x00229338
		public void RemoveFromContainer(AssetPoolObject poolObject)
		{
			this.PoolObjects.Remove(poolObject);
		}

		// Token: 0x0400CAAF RID: 51887
		[SerializeField]
		private GameObject _originGameObject;

		// Token: 0x0400CAB0 RID: 51888
		public List<AssetPoolObject> PoolObjects = new List<AssetPoolObject>(20);
	}
}
