using System;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CE6 RID: 7398
	[Serializable]
	public abstract class MaterialData
	{
		// Token: 0x170026FB RID: 9979
		// (get) Token: 0x0600E259 RID: 57945 RVA: 0x0020E8ED File Offset: 0x0020CAED
		[CanBeNull]
		public Material Material
		{
			get
			{
				if (!(this.Renderer == null))
				{
					return this.Renderer.sharedMaterials[this.MaterialId];
				}
				return null;
			}
		}

		// Token: 0x0600E25A RID: 57946 RVA: 0x0020E911 File Offset: 0x0020CB11
		public virtual void Init()
		{
			this.Mpb = new MaterialPropertyBlock();
		}

		// Token: 0x0600E25B RID: 57947
		public abstract void TurnLights(bool on);

		// Token: 0x0600E25C RID: 57948
		public abstract void SetIntensity(float intensity);

		// Token: 0x0600E25D RID: 57949 RVA: 0x0020E91E File Offset: 0x0020CB1E
		public MaterialData()
		{
		}

		// Token: 0x0400AB0A RID: 43786
		public Renderer Renderer;

		// Token: 0x0400AB0B RID: 43787
		public int MaterialId;

		// Token: 0x0400AB0C RID: 43788
		[NonSerialized]
		public MaterialPropertyBlock Mpb;
	}
}
