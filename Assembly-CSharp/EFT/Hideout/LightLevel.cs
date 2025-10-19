using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013C4 RID: 5060
	public class LightLevel : SerializedMonoBehaviour
	{
		// Token: 0x170017EC RID: 6124
		// (set) Token: 0x0600A20E RID: 41486 RVA: 0x004E78BC File Offset: 0x004E5ABC
		public bool Enabled
		{
			set
			{
				foreach (GInterface467 ginterface in this._lightSwitchers)
				{
					ginterface.Enabled = value;
				}
			}
		}

		// Token: 0x04008409 RID: 33801
		[SerializeField]
		private List<GInterface467> _lightSwitchers;
	}
}
