using System;
using System.Collections.Generic;
using UnityEngine;

namespace BSG.CameraEffects
{
	// Token: 0x020009A0 RID: 2464
	[ExecuteInEditMode]
	[RequireComponent(typeof(Camera))]
	[AddComponentMenu("Image Effects/TextureMask")]
	public class TextureMask : MonoBehaviour
	{
		// Token: 0x060050BF RID: 20671 RVA: 0x001ADBA6 File Offset: 0x001ABDA6
		public void Awake()
		{
			base.TryGetComponent<Camera>(out this.camera_0);
			base.TryGetComponent<SSAA>(out this.ssaa_0);
			this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
		}

		// Token: 0x060050C0 RID: 20672 RVA: 0x001ADBCE File Offset: 0x001ABDCE
		public void OnEnable()
		{
			this.ApplySettings();
		}

		// Token: 0x060050C1 RID: 20673 RVA: 0x001ADBD6 File Offset: 0x001ABDD6
		public void OnValidate()
		{
			if (this.camera_0 == null)
			{
				base.TryGetComponent<Camera>(out this.camera_0);
			}
			if (this.ssaa_0 == null)
			{
				base.TryGetComponent<SSAA>(out this.ssaa_0);
			}
			this.ApplySettings();
		}

		// Token: 0x060050C2 RID: 20674 RVA: 0x003CA638 File Offset: 0x003C8838
		public Material method_0()
		{
			if (!(this.material_0 == null))
			{
				return this.material_0;
			}
			return this.material_0 = new Material(this.Shader);
		}

		// Token: 0x060050C3 RID: 20675 RVA: 0x003CA670 File Offset: 0x003C8870
		public void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.GetSourceDestination(out source, out destination);
			}
			Graphics.Blit(source, destination, this.method_0());
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
			}
		}

		// Token: 0x060050C4 RID: 20676 RVA: 0x003CA6D0 File Offset: 0x003C88D0
		public void ApplySettings()
		{
			Material material = this.method_0();
			material.SetColor(TextureMask.int_0, this.Color);
			material.SetTexture(TextureMask.int_1, this.Mask);
			float value = 1f / this.Size;
			material.SetFloat(TextureMask.int_2, value);
			float value2 = (this.Mask != null) ? ((float)this.Mask.height / (float)this.Mask.width) : 1f;
			material.SetFloat(TextureMask.int_3, value2);
			if (this.camera_0 == null)
			{
				base.TryGetComponent<Camera>(out this.camera_0);
			}
			float value3 = (this.camera_0 != null) ? this.camera_0.aspect : ((float)(Screen.width / Screen.height));
			material.SetFloat(TextureMask.int_4, value3);
			if (this.Stretch)
			{
				material.EnableKeyword("_STRETCH");
				return;
			}
			material.DisableKeyword("_STRETCH");
		}

		// Token: 0x060050C5 RID: 20677 RVA: 0x001ADC14 File Offset: 0x001ABE14
		public void TryToEnable(GInterface57 textureMaskHolder, bool on)
		{
			if (on)
			{
				this.hashSet_0.Add(textureMaskHolder);
			}
			else
			{
				this.hashSet_0.Remove(textureMaskHolder);
			}
			base.enabled = (this.hashSet_0.Count > 0);
		}

		// Token: 0x04004779 RID: 18297
		private const string string_0 = "_STRETCH";

		// Token: 0x0400477A RID: 18298
		public Shader Shader;

		// Token: 0x0400477B RID: 18299
		public Color Color;

		// Token: 0x0400477C RID: 18300
		public Texture Mask;

		// Token: 0x0400477D RID: 18301
		public bool Stretch;

		// Token: 0x0400477E RID: 18302
		public float Size = 1f;

		// Token: 0x0400477F RID: 18303
		private readonly HashSet<GInterface57> hashSet_0 = new HashSet<GInterface57>();

		// Token: 0x04004780 RID: 18304
		private Material material_0;

		// Token: 0x04004781 RID: 18305
		private Camera camera_0;

		// Token: 0x04004782 RID: 18306
		private SSAA ssaa_0;

		// Token: 0x04004783 RID: 18307
		private SSAAPropagator ssaapropagator_0;

		// Token: 0x04004784 RID: 18308
		private static readonly int int_0 = Shader.PropertyToID("_Color");

		// Token: 0x04004785 RID: 18309
		private static readonly int int_1 = Shader.PropertyToID("_Mask");

		// Token: 0x04004786 RID: 18310
		private static readonly int int_2 = Shader.PropertyToID("_InvMaskSize");

		// Token: 0x04004787 RID: 18311
		private static readonly int int_3 = Shader.PropertyToID("_InvAspect");

		// Token: 0x04004788 RID: 18312
		private static readonly int int_4 = Shader.PropertyToID("_CameraAspect");
	}
}
