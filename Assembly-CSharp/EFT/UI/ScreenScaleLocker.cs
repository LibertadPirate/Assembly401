using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EC0 RID: 7872
	public class ScreenScaleLocker : MonoBehaviour
	{
		// Token: 0x0600F29E RID: 62110 RVA: 0x005DC630 File Offset: 0x005DA830
		public void Update()
		{
			if (base.transform.lossyScale != this._scaleLocked)
			{
				base.transform.localScale = new Vector3(base.transform.localScale.x / base.transform.lossyScale.x * this._scaleLocked.x, base.transform.localScale.y / base.transform.lossyScale.y * this._scaleLocked.y, base.transform.localScale.y / base.transform.lossyScale.y * this._scaleLocked.z);
			}
		}

		// Token: 0x0400B95D RID: 47453
		[SerializeField]
		private Vector3 _scaleLocked = Vector3.one;
	}
}
