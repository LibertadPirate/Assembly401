using System;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CE8 RID: 7400
	[Serializable]
	public class MaterialEmission : MaterialData
	{
		// Token: 0x0600E261 RID: 57953 RVA: 0x0020E92E File Offset: 0x0020CB2E
		public override void Init()
		{
			base.Init();
			if (base.Material == null)
			{
				return;
			}
			if (this._maxEmissionVisibility < 0f)
			{
				this._maxEmissionVisibility = base.Material.GetFloat(MaterialEmission.EmissionVisibility);
			}
		}

		// Token: 0x0600E262 RID: 57954 RVA: 0x0059DFEC File Offset: 0x0059C1EC
		public override void TurnLights(bool on)
		{
			if (this.Renderer != null && this.Mpb != null)
			{
				this.Mpb.SetFloat(MaterialEmission.EmissionVisibility, on ? this._maxEmissionVisibility : 0f);
				this.Renderer.SetPropertyBlock(this.Mpb);
			}
		}

		// Token: 0x0600E263 RID: 57955 RVA: 0x0059E040 File Offset: 0x0059C240
		public override void SetIntensity(float intensity)
		{
			if (this.Renderer != null && this.Mpb != null)
			{
				this.Mpb.SetFloat(MaterialEmission.EmissionVisibility, this._maxEmissionVisibility * intensity);
				this.Renderer.SetPropertyBlock(this.Mpb);
			}
		}

		// Token: 0x0600E264 RID: 57956 RVA: 0x0020E968 File Offset: 0x0020CB68
		public void SetMaxEmissionVisibility(float value)
		{
			this._maxEmissionVisibility = value;
		}

		// Token: 0x0400AB10 RID: 43792
		[SerializeField]
		public float _maxEmissionVisibility = -1f;

		// Token: 0x0400AB11 RID: 43793
		[NonSerialized]
		public static int EmissionVisibility = Shader.PropertyToID("_EmissionVisibility");
	}
}
