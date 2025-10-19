using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BDC RID: 3036
	public class AdaptiveGridGenerationParams : MonoBehaviour
	{
		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06005E8B RID: 24203 RVA: 0x001B7310 File Offset: 0x001B5510
		public bool DisableHierarchy
		{
			get
			{
				return this._disableHierarchy;
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06005E8C RID: 24204 RVA: 0x001B7318 File Offset: 0x001B5518
		public float VerticalOffset
		{
			get
			{
				return this._verticalOffset;
			}
		}

		// Token: 0x06005E8D RID: 24205 RVA: 0x001B7320 File Offset: 0x001B5520
		public void Apply()
		{
			if (this._disableHierarchy)
			{
				base.gameObject.SetActive(false);
			}
			base.transform.position += Vector3.up * this._verticalOffset;
		}

		// Token: 0x06005E8E RID: 24206 RVA: 0x001B735C File Offset: 0x001B555C
		public void Revert()
		{
			if (this._disableHierarchy)
			{
				base.gameObject.SetActive(true);
			}
			base.transform.position -= Vector3.up * this._verticalOffset;
		}

		// Token: 0x0400539F RID: 21407
		[SerializeField]
		private bool _disableHierarchy;

		// Token: 0x040053A0 RID: 21408
		[SerializeField]
		private float _verticalOffset;
	}
}
