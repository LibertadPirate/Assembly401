using System;
using UnityEngine;

namespace EFT.PrefabSettings
{
	// Token: 0x020016E9 RID: 5865
	public class TripwireVisual : MonoBehaviour
	{
		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x0600B90C RID: 47372 RVA: 0x001F1A34 File Offset: 0x001EFC34
		public Transform PivotPosition
		{
			get
			{
				return this._pivotPosition;
			}
		}

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x0600B90D RID: 47373 RVA: 0x001F1A3C File Offset: 0x001EFC3C
		public GameObject GrenadeModel
		{
			get
			{
				return this._grenadeModel;
			}
		}

		// Token: 0x0400949C RID: 38044
		[SerializeField]
		private Transform _pivotPosition;

		// Token: 0x0400949D RID: 38045
		[SerializeField]
		private GameObject _grenadeModel;
	}
}
