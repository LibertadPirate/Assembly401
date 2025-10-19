using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.PrefabSettings
{
	// Token: 0x020016E8 RID: 5864
	public class FlareCartridgeSettings : ThrowableSettings
	{
		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x0600B8FF RID: 47359 RVA: 0x001F19AF File Offset: 0x001EFBAF
		public GameObject ProjectileAmmo
		{
			get
			{
				return this._projectileAmmo;
			}
		}

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x0600B900 RID: 47360 RVA: 0x001F19B7 File Offset: 0x001EFBB7
		public float SuccesfullHeight
		{
			get
			{
				return this._succesfullHeight;
			}
		}

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x0600B901 RID: 47361 RVA: 0x001F19BF File Offset: 0x001EFBBF
		public FlareColorType FlareColorType
		{
			get
			{
				return this._flareColorType;
			}
		}

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x0600B902 RID: 47362 RVA: 0x001F19C7 File Offset: 0x001EFBC7
		public string AirDropTemplateId
		{
			get
			{
				if (string.IsNullOrEmpty(this._airDropTemplateId))
				{
					return null;
				}
				return this._airDropTemplateId;
			}
		}

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x0600B903 RID: 47363 RVA: 0x001F19DE File Offset: 0x001EFBDE
		public float InitialSpeed
		{
			get
			{
				return this._initialSpeed;
			}
		}

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x0600B904 RID: 47364 RVA: 0x001F19E6 File Offset: 0x001EFBE6
		public float FlareTimeAfterStart
		{
			get
			{
				return this._flareTimeAfterStart;
			}
		}

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x0600B905 RID: 47365 RVA: 0x001F19EE File Offset: 0x001EFBEE
		public float FlareLifetime
		{
			get
			{
				return this._flareLifetime;
			}
		}

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x0600B906 RID: 47366 RVA: 0x001F19F6 File Offset: 0x001EFBF6
		public float Weight
		{
			get
			{
				return this._weight;
			}
		}

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x0600B907 RID: 47367 RVA: 0x001F19FE File Offset: 0x001EFBFE
		public float RigidbodyDrag
		{
			get
			{
				return this._rigidbodyDrag;
			}
		}

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x0600B908 RID: 47368 RVA: 0x001F1A06 File Offset: 0x001EFC06
		public float CollisionDrag
		{
			get
			{
				return this._collisionDrag;
			}
		}

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x0600B909 RID: 47369 RVA: 0x001F1A0E File Offset: 0x001EFC0E
		public GameObject FlareEffectPrefab
		{
			get
			{
				return this._flareEffectPrefab;
			}
		}

		// Token: 0x0600B90A RID: 47370 RVA: 0x0052B1F0 File Offset: 0x005293F0
		public void SwitchMeshRenderersActive(bool value)
		{
			foreach (MeshRenderer meshRenderer in this._meshRenderers)
			{
				meshRenderer.enabled = value;
			}
		}

		// Token: 0x04009490 RID: 38032
		[SerializeField]
		private GameObject _projectileAmmo;

		// Token: 0x04009491 RID: 38033
		[SerializeField]
		private List<MeshRenderer> _meshRenderers = new List<MeshRenderer>();

		// Token: 0x04009492 RID: 38034
		[SerializeField]
		private float _succesfullHeight = 35f;

		// Token: 0x04009493 RID: 38035
		[SerializeField]
		private FlareColorType _flareColorType;

		// Token: 0x04009494 RID: 38036
		[SerializeField]
		private string _airDropTemplateId;

		// Token: 0x04009495 RID: 38037
		[SerializeField]
		private float _initialSpeed;

		// Token: 0x04009496 RID: 38038
		[SerializeField]
		private float _flareTimeAfterStart;

		// Token: 0x04009497 RID: 38039
		[SerializeField]
		private float _flareLifetime;

		// Token: 0x04009498 RID: 38040
		[SerializeField]
		private float _weight;

		// Token: 0x04009499 RID: 38041
		[SerializeField]
		private float _rigidbodyDrag;

		// Token: 0x0400949A RID: 38042
		[SerializeField]
		private float _collisionDrag;

		// Token: 0x0400949B RID: 38043
		[SerializeField]
		private GameObject _flareEffectPrefab;
	}
}
