using System;
using Comfort.Common;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B5 RID: 5557
	public class TripwireInteractionTrigger : MonoBehaviour, GInterface177
	{
		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x0600AF91 RID: 44945 RVA: 0x001ECC61 File Offset: 0x001EAE61
		public TripwireSynchronizableObject Tripwire
		{
			get
			{
				return this._tripwireSynchronizable;
			}
		}

		// Token: 0x0600AF92 RID: 44946 RVA: 0x0050FE80 File Offset: 0x0050E080
		public bool DistanceCheck(Vector3 position)
		{
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			float num = (instance != null) ? instance.TripwiresSettings.InteractionSqrDistance : new BackendConfigSettingsClass.TripwiresGlobalSettings().InteractionSqrDistance;
			return Vector3.SqrMagnitude(base.transform.position - position) <= num;
		}

		// Token: 0x04008E33 RID: 36403
		[SerializeField]
		private TripwireSynchronizableObject _tripwireSynchronizable;
	}
}
