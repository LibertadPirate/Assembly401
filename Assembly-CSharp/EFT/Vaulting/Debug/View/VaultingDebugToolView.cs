using System;
using UnityEngine;

namespace EFT.Vaulting.Debug.View
{
	// Token: 0x02001617 RID: 5655
	public class VaultingDebugToolView : MonoBehaviour
	{
		// Token: 0x17001BC4 RID: 7108
		// (get) Token: 0x0600B322 RID: 45858 RVA: 0x001EEA3F File Offset: 0x001ECC3F
		public PageViewer PageViewer
		{
			get
			{
				return this.pageViewer_0;
			}
		}

		// Token: 0x0600B323 RID: 45859 RVA: 0x001EEA47 File Offset: 0x001ECC47
		public void OnEnable()
		{
			this.pageViewer_0 = base.gameObject.AddComponent<PageViewer>();
		}

		// Token: 0x0600B324 RID: 45860 RVA: 0x001EEA5A File Offset: 0x001ECC5A
		public void OnDestroy()
		{
			UnityEngine.Object.Destroy(this.pageViewer_0);
		}

		// Token: 0x04009054 RID: 36948
		private PageViewer pageViewer_0;
	}
}
