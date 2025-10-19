using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C09 RID: 3081
	public class SharedOccluder : MonoBehaviour
	{
		// Token: 0x06005F61 RID: 24417 RVA: 0x001B7B30 File Offset: 0x001B5D30
		public void Awake()
		{
			base.gameObject.SetActive(false);
		}

		// Token: 0x06005F62 RID: 24418 RVA: 0x001B7B3E File Offset: 0x001B5D3E
		public List<Renderer> GetRenderers()
		{
			return new List<Renderer>(base.GetComponentsInChildren<MeshRenderer>());
		}
	}
}
