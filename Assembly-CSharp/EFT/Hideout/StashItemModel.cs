using System;
using EFT.AssetsManager;
using EFT.UI.WeaponModding;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200145D RID: 5213
	public class StashItemModel : MonoBehaviour
	{
		// Token: 0x0600A712 RID: 42770 RVA: 0x004F59A4 File Offset: 0x004F3BA4
		public virtual void Init(GameObject prefab)
		{
			if (prefab == null)
			{
				return;
			}
			this._prefab = prefab;
			this.lodgroup_0 = this._prefab.GetComponent<LODGroup>();
			this._prefab.transform.localPosition = Vector3.zero;
			if (this.lodgroup_0)
			{
				this.lodgroup_0.enabled = false;
			}
			Transform parent = base.transform.parent;
			Quaternion localRotation = base.transform.localRotation;
			base.transform.SetParent(null, false);
			base.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
			if (this._rotationPivot == null)
			{
				this._rotationPivot = new GameObject("RotationPivot").transform;
				this._rotationPivot.SetParent(base.transform, false);
			}
			this._rotationPivot.localPosition = Vector3.zero;
			this._rotationPivot.localRotation = Quaternion.Euler(0f, 0f, 0f);
			this._prefab.transform.SetParent(this._rotationPivot, false);
			this.method_0(prefab, parent, localRotation);
			this.method_1(this._prefab.transform, 0);
			base.gameObject.SetActive(false);
			this._prefab.SetActive(true);
		}

		// Token: 0x0600A713 RID: 42771 RVA: 0x004F5AF4 File Offset: 0x004F3CF4
		public void method_0(GameObject prefab, Transform parent, Quaternion originalRotation)
		{
			this._prefab.transform.localRotation = this.ConfigurePrefabRotation(prefab);
			Bounds bounds = WeaponPreview.GetBounds(this._prefab);
			Vector3 size = bounds.max - bounds.min;
			Vector3 localBoundsMin = this._rotationPivot.InverseTransformPoint(bounds.min);
			this._prefab.transform.localPosition = this.ConfigurePrefabPosition(localBoundsMin, size);
			this._rotationPivot.localPosition = this.ConfigureRotationPivotPosition(size);
			base.transform.SetParent(parent, false);
			base.transform.localRotation = originalRotation;
		}

		// Token: 0x0600A714 RID: 42772 RVA: 0x004F5B90 File Offset: 0x004F3D90
		public virtual Quaternion ConfigurePrefabRotation(GameObject prefab)
		{
			PreviewPivot previewPivot;
			prefab.TryGetComponent<PreviewPivot>(out previewPivot);
			if (!(previewPivot != null))
			{
				return Quaternion.identity;
			}
			return previewPivot.pivotRotation;
		}

		// Token: 0x0600A715 RID: 42773 RVA: 0x004F5BBC File Offset: 0x004F3DBC
		public virtual Vector3 ConfigurePrefabPosition(Vector3 localBoundsMin, Vector3 size)
		{
			return new Vector3(-localBoundsMin.x - size.x / 2f, -localBoundsMin.y - size.y / 2f, -localBoundsMin.z - size.z / 2f);
		}

		// Token: 0x0600A716 RID: 42774 RVA: 0x001E6EAE File Offset: 0x001E50AE
		public virtual Vector3 ConfigureRotationPivotPosition(Vector3 size)
		{
			return new Vector3(0f, size.y / 2f, 0f);
		}

		// Token: 0x0600A717 RID: 42775 RVA: 0x001E6ECB File Offset: 0x001E50CB
		public virtual void SetRotation(ItemRotation rotation)
		{
			this._rotationPivot.localRotation = Quaternion.identity;
		}

		// Token: 0x0600A718 RID: 42776 RVA: 0x004F5C0C File Offset: 0x004F3E0C
		public void method_1(Transform root, int layer)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = layer;
			}
		}

		// Token: 0x0600A719 RID: 42777 RVA: 0x001E6EDD File Offset: 0x001E50DD
		public void Dispose()
		{
			if (this.lodgroup_0)
			{
				this.lodgroup_0.enabled = true;
			}
			if (this._prefab != null)
			{
				AssetPoolObject.ReturnToPool(this._prefab, true);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x04008721 RID: 34593
		protected GameObject _prefab;

		// Token: 0x04008722 RID: 34594
		protected Transform _rotationPivot;

		// Token: 0x04008723 RID: 34595
		private LODGroup lodgroup_0;
	}
}
