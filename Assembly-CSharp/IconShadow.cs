using System;
using UnityEngine;

// Token: 0x02000702 RID: 1794
[RequireComponent(typeof(Camera))]
public class IconShadow : MonoBehaviour
{
	// Token: 0x17000969 RID: 2409
	// (get) Token: 0x06003B47 RID: 15175 RVA: 0x0035DC44 File Offset: 0x0035BE44
	public Material Material_0
	{
		get
		{
			if (this.material_0 != null)
			{
				return this.material_0;
			}
			Shader shader = GClass872.Find("p0/IconShadow");
			if (shader == null || !shader.isSupported)
			{
				base.enabled = false;
			}
			this.material_0 = ((shader != null) ? new Material(shader) : null);
			if (this.material_0 == null)
			{
				base.enabled = false;
			}
			else
			{
				this.material_0.SetVector(IconShadow.int_0, this.vector4_0);
				this.material_0.SetVector(IconShadow.int_1, new Vector4(this._shadowOffset.x, this._shadowOffset.y));
				this.material_0.SetVector(IconShadow.int_2, this._shadowColor);
			}
			return this.material_0;
		}
	}

	// Token: 0x1700096A RID: 2410
	// (get) Token: 0x06003B48 RID: 15176 RVA: 0x0035DD1C File Offset: 0x0035BF1C
	public Material Material_1
	{
		get
		{
			if (this.material_1 != null)
			{
				return this.material_1;
			}
			Shader shader = GClass872.Find("p0/IconShadowBlit");
			if (shader == null || !shader.isSupported)
			{
				base.enabled = false;
			}
			this.material_1 = ((shader != null) ? new Material(shader) : null);
			if (this.material_1 == null)
			{
				base.enabled = false;
			}
			return this.material_1;
		}
	}

	// Token: 0x06003B49 RID: 15177 RVA: 0x0019EC61 File Offset: 0x0019CE61
	public void SetTexDimension(int width, int height)
	{
		this.vector4_0 = new Vector4((float)width, (float)height);
	}

	// Token: 0x06003B4A RID: 15178 RVA: 0x0035DD94 File Offset: 0x0035BF94
	public void OnRenderImage(RenderTexture source, RenderTexture dest)
	{
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this.camera_0.targetTexture.width, this.camera_0.targetTexture.height);
		RenderTexture temporary2 = RenderTexture.GetTemporary(this.camera_0.targetTexture.width / 4, this.camera_0.targetTexture.height / 4);
		Graphics.Blit(source, temporary, this.Material_0);
		for (int i = 0; i < 8; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		this.Material_1.SetTexture(IconShadow.int_3, temporary);
		Graphics.Blit(source, dest, this.Material_1);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x040030C2 RID: 12482
	[SerializeField]
	private Color _shadowColor = Color.black;

	// Token: 0x040030C3 RID: 12483
	[SerializeField]
	private Vector2 _shadowOffset = new Vector2(-5f, 5f);

	// Token: 0x040030C4 RID: 12484
	private Material material_0;

	// Token: 0x040030C5 RID: 12485
	private Material material_1;

	// Token: 0x040030C6 RID: 12486
	private Vector4 vector4_0;

	// Token: 0x040030C7 RID: 12487
	private Camera camera_0;

	// Token: 0x040030C8 RID: 12488
	private static readonly int int_0 = Shader.PropertyToID("_TextureSize");

	// Token: 0x040030C9 RID: 12489
	private static readonly int int_1 = Shader.PropertyToID("_ShadowOffset");

	// Token: 0x040030CA RID: 12490
	private static readonly int int_2 = Shader.PropertyToID("_Color");

	// Token: 0x040030CB RID: 12491
	private static readonly int int_3 = Shader.PropertyToID("_Shadow");
}
