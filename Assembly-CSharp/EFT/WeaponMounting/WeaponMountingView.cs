using System;
using UnityEngine;

namespace EFT.WeaponMounting
{
	// Token: 0x020015E2 RID: 5602
	public class WeaponMountingView : MonoBehaviour
	{
		// Token: 0x17001B74 RID: 7028
		// (get) Token: 0x0600B19A RID: 45466 RVA: 0x001EDF36 File Offset: 0x001EC136
		// (set) Token: 0x0600B19B RID: 45467 RVA: 0x001EDF3E File Offset: 0x001EC13E
		public Transform GridRoot { get; set; }

		// Token: 0x0600B19C RID: 45468 RVA: 0x001EDF47 File Offset: 0x001EC147
		public void OnDestroy()
		{
			base.StopAllCoroutines();
		}
	}
}
