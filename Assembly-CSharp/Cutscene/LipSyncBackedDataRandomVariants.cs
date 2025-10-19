using System;
using uLipSync;
using UnityEngine;

namespace Cutscene
{
	// Token: 0x020009FA RID: 2554
	[CreateAssetMenu(menuName = "uLipSync/Backed data with random variants")]
	public class LipSyncBackedDataRandomVariants : ScriptableObject
	{
		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x0600531C RID: 21276 RVA: 0x001AF7F1 File Offset: 0x001AD9F1
		public BakedData[] BakedData
		{
			get
			{
				return this.bakedData;
			}
		}

		// Token: 0x040049AA RID: 18858
		[SerializeField]
		private BakedData[] bakedData;
	}
}
