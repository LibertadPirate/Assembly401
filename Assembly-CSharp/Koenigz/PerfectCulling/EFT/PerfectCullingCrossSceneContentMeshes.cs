using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000BFE RID: 3070
	[DisallowMultipleComponent]
	public class PerfectCullingCrossSceneContentMeshes : PerfectCullingCrossSceneContent
	{
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06005F0F RID: 24335 RVA: 0x001B77FE File Offset: 0x001B59FE
		public Renderer[] Windows
		{
			get
			{
				return this._windows;
			}
		}

		// Token: 0x06005F10 RID: 24336 RVA: 0x003FBDDC File Offset: 0x003F9FDC
		public void FillWindows()
		{
			Renderer[] componentsInChildren = base.GetComponentsInChildren<Renderer>();
			List<Renderer> list = new List<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (!GClass1236.NotBatchedByWindowsManager(renderer))
				{
					list.Add(renderer);
				}
			}
			this._windows = list.ToArray();
		}

		// Token: 0x04005404 RID: 21508
		[SerializeField]
		private Renderer[] _windows;
	}
}
