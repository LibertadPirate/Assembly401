using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001347 RID: 4935
	public class HoodedDress : MonoBehaviour
	{
		// Token: 0x17001768 RID: 5992
		// (get) Token: 0x06009E4F RID: 40527 RVA: 0x001E129A File Offset: 0x001DF49A
		// (set) Token: 0x06009E50 RID: 40528 RVA: 0x001E12A2 File Offset: 0x001DF4A2
		public bool IsHooded { get; set; }

		// Token: 0x06009E51 RID: 40529 RVA: 0x004DD0D4 File Offset: 0x004DB2D4
		public void SetHooded(bool hooded)
		{
			if (hooded == this.IsHooded)
			{
				return;
			}
			this.IsHooded = hooded;
			GameObject[] array = this._hooded;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(hooded);
			}
			array = this._notHooded;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(!hooded);
			}
		}

		// Token: 0x040080A8 RID: 32936
		[SerializeField]
		private GameObject[] _hooded;

		// Token: 0x040080A9 RID: 32937
		[SerializeField]
		private GameObject[] _notHooded;

		// Token: 0x040080AA RID: 32938
		[CompilerGenerated]
		private bool bool_0;
	}
}
