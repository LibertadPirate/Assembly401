using System;
using UnityEngine;

namespace EFT.Animations
{
	// Token: 0x020016CC RID: 5836
	public class OneOffWeaponSettings : MonoBehaviour
	{
		// Token: 0x17001D40 RID: 7488
		// (get) Token: 0x0600B77B RID: 46971 RVA: 0x001F0B15 File Offset: 0x001EED15
		public GameObject SpawneAmmo
		{
			get
			{
				return this._ammo;
			}
		}

		// Token: 0x17001D41 RID: 7489
		// (get) Token: 0x0600B77C RID: 46972 RVA: 0x001F0B1D File Offset: 0x001EED1D
		public bool CanAim
		{
			get
			{
				return this._canAim;
			}
		}

		// Token: 0x040092E5 RID: 37605
		[SerializeField]
		private GameObject _ammo;

		// Token: 0x040092E6 RID: 37606
		[SerializeField]
		private bool _canAim;
	}
}
