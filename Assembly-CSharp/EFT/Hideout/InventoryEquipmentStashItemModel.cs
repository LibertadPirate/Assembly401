using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001460 RID: 5216
	public class InventoryEquipmentStashItemModel : StashItemModel, PlayerBody.GInterface233
	{
		// Token: 0x0600A724 RID: 42788 RVA: 0x001E700A File Offset: 0x001E520A
		public override void Init(GameObject prefab)
		{
			base.Init(prefab);
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600A725 RID: 42789 RVA: 0x004F5C90 File Offset: 0x004F3E90
		public override Vector3 ConfigurePrefabPosition(Vector3 localBoundsMin, Vector3 size)
		{
			return new Vector3(-localBoundsMin.x - size.x / 2f, -localBoundsMin.y - size.y + size.y / 2f, -localBoundsMin.z - size.z);
		}

		// Token: 0x0600A726 RID: 42790 RVA: 0x001E701F File Offset: 0x001E521F
		public override Quaternion ConfigurePrefabRotation(GameObject prefab)
		{
			return Quaternion.Inverse(prefab.GetComponent<PreviewPivot>().pivotRotation);
		}

		// Token: 0x0600A727 RID: 42791 RVA: 0x001E7031 File Offset: 0x001E5231
		public override Vector3 ConfigureRotationPivotPosition(Vector3 size)
		{
			return new Vector3(0f, 0f, 0f);
		}

		// Token: 0x0600A728 RID: 42792 RVA: 0x001E7047 File Offset: 0x001E5247
		public override void SetRotation(ItemRotation rotation)
		{
			this._rotationPivot.localRotation = ((rotation == ItemRotation.Horizontal) ? Quaternion.identity : Quaternion.Euler(0f, 0f, -90f));
		}
	}
}
