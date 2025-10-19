using System;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001349 RID: 4937
	public class LegsView : MonoBehaviour
	{
		// Token: 0x17001769 RID: 5993
		// (get) Token: 0x06009E58 RID: 40536 RVA: 0x001E12DE File Offset: 0x001DF4DE
		public bool IsRightLegHolster
		{
			get
			{
				return this._isRightLeg;
			}
		}

		// Token: 0x06009E59 RID: 40537 RVA: 0x001E12E6 File Offset: 0x001DF4E6
		public void SetHolster(PlayerBody playerBody)
		{
			playerBody.PlayerBones.AdjustPistolHolster(this._holster, this._isRightLeg);
		}

		// Token: 0x040080AD RID: 32941
		[SerializeField]
		private bool _isRightLeg = true;

		// Token: 0x040080AE RID: 32942
		[SerializeField]
		private Transform _holster;
	}
}
