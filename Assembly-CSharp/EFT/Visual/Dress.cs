using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Visual
{
	// Token: 0x02001343 RID: 4931
	public class Dress : MonoBehaviour, GInterface236
	{
		// Token: 0x06009E36 RID: 40502 RVA: 0x004DCD7C File Offset: 0x004DAF7C
		public virtual void Init(PlayerBody playerBody)
		{
			this.CompositeDisposable.Dispose();
			this.PlayerBody = playerBody;
			if (this.Renderers == null || this.Renderers.Length == 0)
			{
				this.Renderers = this.GetRenderers().ToArray<Renderer>();
			}
			Renderer[] renderers = this.Renderers;
			for (int i = 0; i < renderers.Length; i++)
			{
				CustomItem customItem;
				if (renderers[i].TryGetComponent<CustomItem>(out customItem))
				{
					customItem.Init(playerBody);
				}
			}
			this.CompositeDisposable.BindState<EPointOfView>(this.PlayerBody.PointOfView, new Action<EPointOfView>(this.AdjustShadowMode));
		}

		// Token: 0x06009E37 RID: 40503 RVA: 0x004DCE08 File Offset: 0x004DB008
		public void Skin(Transform playerTransform, Transform meshTransform)
		{
			this.OnSkin(playerTransform, meshTransform);
			foreach (LODGroup lodgroup in base.GetComponentsInChildren<LODGroup>())
			{
				float size = lodgroup.size;
				lodgroup.RecalculateBounds();
				lodgroup.size = size;
			}
		}

		// Token: 0x06009E38 RID: 40504 RVA: 0x001E1151 File Offset: 0x001DF351
		public virtual void Init(Item item, bool isAnimated)
		{
		}

		// Token: 0x06009E39 RID: 40505 RVA: 0x001E1153 File Offset: 0x001DF353
		public virtual void Deinit()
		{
			this.AdjustShadowMode(EPointOfView.ThirdPerson);
		}

		// Token: 0x06009E3A RID: 40506 RVA: 0x001E115C File Offset: 0x001DF35C
		public virtual void OnSkin(Transform playerTransform, Transform meshTransform)
		{
		}

		// Token: 0x06009E3B RID: 40507 RVA: 0x001E115E File Offset: 0x001DF35E
		public virtual void Unskin()
		{
			this.CompositeDisposable.Dispose();
			this.PlayerBody = null;
		}

		// Token: 0x06009E3C RID: 40508 RVA: 0x004DCE48 File Offset: 0x004DB048
		public BodyRendererDataStruct GetBodyRenderer()
		{
			return new BodyRendererDataStruct
			{
				DecalType = this.DecalTextureType,
				Renderers = this.Renderers
			};
		}

		// Token: 0x06009E3D RID: 40509 RVA: 0x001E1172 File Offset: 0x001DF372
		public virtual IEnumerable<Renderer> GetRenderers()
		{
			return this.Renderers;
		}

		// Token: 0x06009E3E RID: 40510 RVA: 0x004DCE78 File Offset: 0x004DB078
		public virtual void AdjustShadowMode(EPointOfView pointOfView)
		{
			foreach (Renderer renderer in this.GetRenderers())
			{
				renderer.shadowCastingMode = ((pointOfView == EPointOfView.FirstPerson) ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On);
			}
		}

		// Token: 0x04008094 RID: 32916
		public EDecalTextureType DecalTextureType;

		// Token: 0x04008095 RID: 32917
		protected PlayerBody PlayerBody;

		// Token: 0x04008096 RID: 32918
		protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x04008097 RID: 32919
		[SerializeField]
		protected Renderer[] Renderers;
	}
}
