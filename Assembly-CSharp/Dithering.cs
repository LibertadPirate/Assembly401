using System;
using UnityEngine;

// Token: 0x02000887 RID: 2183
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Dithering")]
public class Dithering : MonoBehaviour
{
	// Token: 0x060046F1 RID: 18161 RVA: 0x0038D134 File Offset: 0x0038B334
	public void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shader == null)
		{
			Debug.Log("Noise shaders are not set up! Disabling noise effect.");
			base.enabled = false;
			return;
		}
		if (!this.shader.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000AB5 RID: 2741
	// (get) Token: 0x060046F2 RID: 18162 RVA: 0x001A6DAD File Offset: 0x001A4FAD
	public Material Material_0
	{
		get
		{
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.shader);
				this.material_0.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.material_0;
		}
	}

	// Token: 0x060046F3 RID: 18163 RVA: 0x001A6DE1 File Offset: 0x001A4FE1
	public void OnDisable()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
	}

	// Token: 0x060046F4 RID: 18164 RVA: 0x0038D184 File Offset: 0x0038B384
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Material material = this.Material_0;
		material.SetTexture(Dithering.int_0, this.DitTex);
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x04003B60 RID: 15200
	public Texture DitTex;

	// Token: 0x04003B61 RID: 15201
	public Shader shader;

	// Token: 0x04003B62 RID: 15202
	private Material material_0;

	// Token: 0x04003B63 RID: 15203
	private static readonly int int_0 = Shader.PropertyToID("_DitheringTexture");
}
