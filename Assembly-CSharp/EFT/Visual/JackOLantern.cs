using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x02001348 RID: 4936
	public class JackOLantern : Dress
	{
		// Token: 0x06009E53 RID: 40531 RVA: 0x004DD134 File Offset: 0x004DB334
		public override void OnSkin(Transform playerTransform, Transform meshTransform)
		{
			Transform transform = base.transform;
			this.transform_0 = transform.parent;
			transform.SetParent(this.PlayerBody.PlayerBones.Head.Original, false);
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}

		// Token: 0x06009E54 RID: 40532 RVA: 0x001E12B3 File Offset: 0x001DF4B3
		public override void Unskin()
		{
			base.transform.SetParent(this.transform_0, false);
			base.Unskin();
		}

		// Token: 0x06009E55 RID: 40533 RVA: 0x001E12CD File Offset: 0x001DF4CD
		public override IEnumerable<Renderer> GetRenderers()
		{
			return base.GetComponentsInChildren<MeshRenderer>(true);
		}

		// Token: 0x06009E56 RID: 40534 RVA: 0x004DD188 File Offset: 0x004DB388
		public override void AdjustShadowMode(EPointOfView pointOfView)
		{
			base.AdjustShadowMode(pointOfView);
			if (this._volumetricLight == null)
			{
				return;
			}
			if (pointOfView == EPointOfView.ThirdPerson)
			{
				this._volumetricLight.enabled = true;
				return;
			}
			this._volumetricLight.enabled = false;
			this._volumetricLight.Light.RemoveAllCommandBuffers();
		}

		// Token: 0x040080AB RID: 32939
		[SerializeField]
		private VolumetricLight _volumetricLight;

		// Token: 0x040080AC RID: 32940
		private Transform transform_0;
	}
}
