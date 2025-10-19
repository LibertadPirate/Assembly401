using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001114 RID: 4372
	public interface IExplosiveItem
	{
		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x06008861 RID: 34913
		Vector3 Blindness { get; }

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x06008862 RID: 34914
		Vector3 Contusion { get; }

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x06008863 RID: 34915
		Vector3 ArmorDistanceDistanceDamage { get; }

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x06008864 RID: 34916
		float MinExplosionDistance { get; }

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06008865 RID: 34917
		float MaxExplosionDistance { get; }

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06008866 RID: 34918
		int FragmentsCount { get; }

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06008867 RID: 34919
		float GetStrength { get; }

		// Token: 0x06008868 RID: 34920
		AmmoItemClass CreateFragment();

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06008869 RID: 34921
		bool IsDummy { get; }
	}
}
