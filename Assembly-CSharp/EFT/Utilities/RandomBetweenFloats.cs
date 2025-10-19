using System;
using UnityEngine;

namespace EFT.Utilities
{
	// Token: 0x02001594 RID: 5524
	[Serializable]
	public class RandomBetweenFloats
	{
		// Token: 0x17001AC5 RID: 6853
		// (get) Token: 0x0600AED9 RID: 44761 RVA: 0x001EC5E9 File Offset: 0x001EA7E9
		public float Result
		{
			get
			{
				return UnityEngine.Random.Range(this.From, this.To);
			}
		}

		// Token: 0x0600AEDA RID: 44762 RVA: 0x001EC5FC File Offset: 0x001EA7FC
		public RandomBetweenFloats(float from, float to)
		{
			this.From = from;
			this.To = to;
		}

		// Token: 0x04008D98 RID: 36248
		public float From;

		// Token: 0x04008D99 RID: 36249
		public float To;
	}
}
