using System;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x02000999 RID: 2457
	[RequireComponent(typeof(Camera))]
	public class ScreenColorBlender : MonoBehaviour
	{
		// Token: 0x06005085 RID: 20613 RVA: 0x003C90B4 File Offset: 0x003C72B4
		public void Start()
		{
			if (!SystemInfo.supportsImageEffects)
			{
				base.enabled = false;
				return;
			}
			if (this._shader == null)
			{
				Debug.Log("Screenspace color blender shader are not set up! Disabling screen space color blending.");
				base.enabled = false;
			}
			else if (!this._shader.isSupported)
			{
				base.enabled = false;
			}
			this.material_0 = new Material(this._shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
			this.GenerateTextureAndReassignMaterial();
		}

		// Token: 0x06005086 RID: 20614 RVA: 0x001AD916 File Offset: 0x001ABB16
		public void OnDestroy()
		{
			if (this.material_0 != null)
			{
				UnityEngine.Object.DestroyImmediate(this.material_0);
			}
			if (!this._useExistingTexture)
			{
				this._blendTexture = null;
			}
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x001AD940 File Offset: 0x001ABB40
		public void OnRenderImage(RenderTexture source, RenderTexture destanation)
		{
			this.material_0.SetFloat(ScreenColorBlender.int_0, Mathf.Clamp01(this._blendValue));
			Graphics.Blit(source, destanation, this.material_0);
		}

		// Token: 0x06005088 RID: 20616 RVA: 0x003C9124 File Offset: 0x003C7324
		public void GenerateTextureAndReassignMaterial()
		{
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this._shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			if (!this._useExistingTexture)
			{
				int num = (int)Mathf.Pow(2f, (float)this._downsamplingValue);
				this.texture_0 = GClass1022.GetRadialTexture(Screen.width / num, Screen.height / num, this._color1, this._color2, this._curve);
			}
			else
			{
				this.texture_0 = this._blendTexture;
			}
			this.material_0.SetTexture(ScreenColorBlender.int_1, this.texture_0);
		}

		// Token: 0x04004723 RID: 18211
		[SerializeField]
		private Shader _shader;

		// Token: 0x04004724 RID: 18212
		[SerializeField]
		private Color _color1;

		// Token: 0x04004725 RID: 18213
		[SerializeField]
		private Color _color2;

		// Token: 0x04004726 RID: 18214
		[SerializeField]
		private AnimationCurve _curve;

		// Token: 0x04004727 RID: 18215
		[Range(0f, 12f)]
		[SerializeField]
		private int _downsamplingValue;

		// Token: 0x04004728 RID: 18216
		[SerializeField]
		private bool _useExistingTexture;

		// Token: 0x04004729 RID: 18217
		[SerializeField]
		private Texture2D _blendTexture;

		// Token: 0x0400472A RID: 18218
		[Range(0f, 1f)]
		[SerializeField]
		private float _blendValue;

		// Token: 0x0400472B RID: 18219
		private Material material_0;

		// Token: 0x0400472C RID: 18220
		private Texture texture_0;

		// Token: 0x0400472D RID: 18221
		private static readonly int int_0 = Shader.PropertyToID("_BlendValue");

		// Token: 0x0400472E RID: 18222
		private static readonly int int_1 = Shader.PropertyToID("_BlendTex");
	}
}
