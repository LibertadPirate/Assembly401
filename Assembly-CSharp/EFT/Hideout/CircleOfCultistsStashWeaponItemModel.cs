using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200145F RID: 5215
	public class CircleOfCultistsStashWeaponItemModel : StashItemModel
	{
		// Token: 0x0600A720 RID: 42784 RVA: 0x001E6F8F File Offset: 0x001E518F
		public override Quaternion ConfigurePrefabRotation(GameObject prefab)
		{
			return Quaternion.Inverse(prefab.GetComponent<PreviewPivot>().pivotRotation) * Quaternion.Euler(180f, 0f, 90f);
		}

		// Token: 0x0600A721 RID: 42785 RVA: 0x001E6FBA File Offset: 0x001E51BA
		public override Vector3 ConfigureRotationPivotPosition(Vector3 size)
		{
			return new Vector3(0f, size.y / 2f, 0f);
		}

		// Token: 0x0600A722 RID: 42786 RVA: 0x001E6FD7 File Offset: 0x001E51D7
		public override void SetRotation(ItemRotation rotation)
		{
			this._rotationPivot.localRotation = ((rotation == ItemRotation.Horizontal) ? Quaternion.identity : Quaternion.Euler(0f, 0f, -90f));
		}
	}
}
