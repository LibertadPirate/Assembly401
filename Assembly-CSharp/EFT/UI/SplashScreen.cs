using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E91 RID: 7825
	public class SplashScreen : MonoBehaviour
	{
		// Token: 0x0600F165 RID: 61797 RVA: 0x0021A107 File Offset: 0x00218307
		public void Show()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600F166 RID: 61798 RVA: 0x0021A115 File Offset: 0x00218315
		public void Hide()
		{
			base.gameObject.SetActive(false);
		}
	}
}
