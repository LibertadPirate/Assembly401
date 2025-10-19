using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012DB RID: 4827
	public class StaticCameraObservationPoint : MonoBehaviour
	{
		// Token: 0x17001731 RID: 5937
		// (get) Token: 0x06009BEB RID: 39915 RVA: 0x001DF634 File Offset: 0x001DD834
		public Vector3 MaxAngles
		{
			get
			{
				return this._maxAngles;
			}
		}

		// Token: 0x04007E46 RID: 32326
		[SerializeField]
		private Vector3 _maxAngles = new Vector3(40f, 50f, 20f);
	}
}
