using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001436 RID: 5174
	public class AreaPanelSettings : SerializedScriptableObject
	{
		// Token: 0x170018C9 RID: 6345
		public Sprite this[EAreaStatus status]
		{
			get
			{
				return this.StatusAreaMap[status];
			}
		}

		// Token: 0x04008694 RID: 34452
		public Dictionary<EAreaStatus, Sprite> StatusAreaMap;
	}
}
