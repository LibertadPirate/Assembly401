using System;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BF2 RID: 3058
	public class PerfectCullingPostProcess : MonoBehaviour
	{
		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06005EDA RID: 24282 RVA: 0x001B7691 File Offset: 0x001B5891
		// (set) Token: 0x06005EDB RID: 24283 RVA: 0x001B7699 File Offset: 0x001B5899
		public bool ShouldRemove
		{
			get
			{
				return this._remove;
			}
			set
			{
				this._remove = value;
			}
		}

		// Token: 0x040053EE RID: 21486
		[SerializeField]
		private bool _remove = true;
	}
}
