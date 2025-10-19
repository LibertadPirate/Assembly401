using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200145E RID: 5214
	public class StashWeaponItemModel : StashItemModel
	{
		// Token: 0x0600A71B RID: 42779 RVA: 0x004F5C40 File Offset: 0x004F3E40
		public override Vector3 ConfigurePrefabPosition(Vector3 localBoundsMin, Vector3 size)
		{
			return new Vector3(-localBoundsMin.x - size.x / 2f, -localBoundsMin.y - size.y + size.y / 2f, -localBoundsMin.z - size.z);
		}

		// Token: 0x0600A71C RID: 42780 RVA: 0x001E6F25 File Offset: 0x001E5125
		public override Quaternion ConfigurePrefabRotation(GameObject prefab)
		{
			return Quaternion.Inverse(prefab.GetComponent<PreviewPivot>().pivotRotation);
		}

		// Token: 0x0600A71D RID: 42781 RVA: 0x001E6F37 File Offset: 0x001E5137
		public override Vector3 ConfigureRotationPivotPosition(Vector3 size)
		{
			return new Vector3(size.x / 2f, -size.y / 2f, 0f);
		}

		// Token: 0x0600A71E RID: 42782 RVA: 0x001E6F5C File Offset: 0x001E515C
		public override void SetRotation(ItemRotation rotation)
		{
			this._rotationPivot.localRotation = ((rotation == ItemRotation.Horizontal) ? Quaternion.identity : Quaternion.Euler(0f, 0f, -90f));
		}
	}
}
