using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x020008DD RID: 2269
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Pixelation : MonoBehaviour
{
	// Token: 0x0600497D RID: 18813 RVA: 0x001A8B70 File Offset: 0x001A6D70
	public void Awake()
	{
		this.camera_0 = base.GetComponent<Camera>();
	}

	// Token: 0x0600497E RID: 18814 RVA: 0x003A058C File Offset: 0x0039E78C
	public void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (this.On)
		{
			if (this.Mode != Pixelation.PixelationMode.None)
			{
				this.method_1();
				if (this.Mode != Pixelation.PixelationMode.None)
				{
					DebugGraphics.Blit(source, destanation, this.method_0(), (int)this.Mode);
				}
				return;
			}
		}
		GClass860.BlitOrCopy(source, destanation);
	}

	// Token: 0x0600497F RID: 18815 RVA: 0x003A05D8 File Offset: 0x0039E7D8
	public Material method_0()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this._pixelationShader);
	}

	// Token: 0x06004980 RID: 18816 RVA: 0x003A0610 File Offset: 0x0039E810
	public void method_1()
	{
		Material material = this.method_0();
		Vector2 vector = new Vector2(this._blockCount, this._blockCount / this.camera_0.aspect);
		Vector2 v = new Vector2(1f / vector.x, 1f / vector.y);
		material.SetVector(Pixelation.int_0, vector);
		material.SetVector(Pixelation.int_1, v);
		material.SetTexture(Pixelation.int_2, this._pixelationMask);
		material.SetFloat(Pixelation.int_3, this._alpha);
	}

	// Token: 0x04003F4F RID: 16207
	public bool On;

	// Token: 0x04003F50 RID: 16208
	public Pixelation.PixelationMode Mode;

	// Token: 0x04003F51 RID: 16209
	[SerializeField]
	private Shader _pixelationShader;

	// Token: 0x04003F52 RID: 16210
	[SerializeField]
	[Range(2f, 2048f)]
	private float _blockCount = 256f;

	// Token: 0x04003F53 RID: 16211
	[SerializeField]
	[Range(0f, 1f)]
	private float _alpha = 1f;

	// Token: 0x04003F54 RID: 16212
	[SerializeField]
	private Texture _pixelationMask;

	// Token: 0x04003F55 RID: 16213
	private Camera camera_0;

	// Token: 0x04003F56 RID: 16214
	private Material material_0;

	// Token: 0x04003F57 RID: 16215
	private static readonly int int_0 = Shader.PropertyToID("_PixelBlockCount");

	// Token: 0x04003F58 RID: 16216
	private static readonly int int_1 = Shader.PropertyToID("_PixelBlockSize");

	// Token: 0x04003F59 RID: 16217
	private static readonly int int_2 = Shader.PropertyToID("_PixelationMask");

	// Token: 0x04003F5A RID: 16218
	private static readonly int int_3 = Shader.PropertyToID("_Alpha");

	// Token: 0x02002597 RID: 9623
	public enum PixelationMode
	{
		// Token: 0x0400DD54 RID: 56660
		Point,
		// Token: 0x0400DD55 RID: 56661
		CRT,
		// Token: 0x0400DD56 RID: 56662
		None = 10
	}
}
