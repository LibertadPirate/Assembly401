using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CE2 RID: 7394
	[DisallowMultipleComponent]
	public class LootableContainersGroup : MonoBehaviour
	{
		// Token: 0x0600E215 RID: 57877 RVA: 0x0059CE54 File Offset: 0x0059B054
		public void OnValidate()
		{
			LootableContainer[] componentsInChildren = base.gameObject.GetComponentsInChildren<LootableContainer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].LootableContainersGroupId = this.Id;
			}
		}

		// Token: 0x0400AAE4 RID: 43748
		public string Id;

		// Token: 0x0400AAE5 RID: 43749
		public int Min;

		// Token: 0x0400AAE6 RID: 43750
		public int Max;
	}
}
