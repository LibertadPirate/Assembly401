using System;
using Cinemachine;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013AF RID: 5039
	public class HideoutCustomizationItemModelSpawnPoint : StashItemModelSpawnPoint
	{
		// Token: 0x0600A125 RID: 41253 RVA: 0x001E3329 File Offset: 0x001E1529
		public void Awake()
		{
			this._camera = base.gameObject.GetComponentInChildren<CinemachineVirtualCamera>();
		}

		// Token: 0x0600A126 RID: 41254 RVA: 0x001E333C File Offset: 0x001E153C
		public void FocusCamera(bool focus)
		{
			this._camera.Priority = (focus ? 100 : 0);
		}

		// Token: 0x0600A127 RID: 41255 RVA: 0x004E40D8 File Offset: 0x004E22D8
		public override void Clear()
		{
			foreach (StashItemModel stashItemModel in this._items)
			{
				UnityEngine.Object.Destroy(stashItemModel.gameObject);
			}
			base.Clear();
		}

		// Token: 0x0400837C RID: 33660
		[SerializeField]
		private CinemachineVirtualCamera _camera;
	}
}
