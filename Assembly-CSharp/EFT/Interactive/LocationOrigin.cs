using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CBE RID: 7358
	[DisallowMultipleComponent]
	public class LocationOrigin : MonoBehaviour
	{
		// Token: 0x0600E0D5 RID: 57557 RVA: 0x0020D92A File Offset: 0x0020BB2A
		public bool ContainLocation(string location)
		{
			return this._locations.Contains(location);
		}

		// Token: 0x0600E0D6 RID: 57558 RVA: 0x005983A0 File Offset: 0x005965A0
		public float GetDistanceSqr(Vector3 position)
		{
			return (position - base.transform.position).sqrMagnitude;
		}

		// Token: 0x0400A9D4 RID: 43476
		[SerializeField]
		private List<string> _locations;
	}
}
