using System;
using UnityEngine;

namespace EFT.Vaulting.Models
{
	// Token: 0x0200163A RID: 5690
	public struct VaultingPoint
	{
		// Token: 0x040090EF RID: 37103
		public int Index;

		// Token: 0x040090F0 RID: 37104
		public Vector3 LocalPoint;

		// Token: 0x040090F1 RID: 37105
		public Vector3 WorldPoint;

		// Token: 0x040090F2 RID: 37106
		public float Weight;

		// Token: 0x040090F3 RID: 37107
		public Collider Collider;
	}
}
