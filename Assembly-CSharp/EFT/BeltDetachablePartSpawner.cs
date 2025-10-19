using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200111E RID: 4382
	public class BeltDetachablePartSpawner : MonoBehaviour
	{
		// Token: 0x0600889C RID: 34972 RVA: 0x004956B0 File Offset: 0x004938B0
		public void SpawnBeltDetachablePart()
		{
			BeltDetachablePart beltDetachablePart = UnityEngine.Object.Instantiate<BeltDetachablePart>(this._beltDetachablePart);
			beltDetachablePart.transform.position = this._positionForSpawn.position;
			beltDetachablePart.transform.rotation = this._positionForSpawn.rotation;
			beltDetachablePart.transform.localRotation *= Quaternion.Euler(90f, 0f, 0f);
			beltDetachablePart.transform.SetParent(this._positionForSpawn, true);
			beltDetachablePart.transform.parent = null;
			beltDetachablePart.Spawn();
		}

		// Token: 0x040071C6 RID: 29126
		[SerializeField]
		private BeltDetachablePart _beltDetachablePart;

		// Token: 0x040071C7 RID: 29127
		[SerializeField]
		private Transform _positionForSpawn;
	}
}
