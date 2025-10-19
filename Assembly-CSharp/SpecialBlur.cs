using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x0200086B RID: 2155
public class SpecialBlur : MonoBehaviour
{
	// Token: 0x060045B3 RID: 17843 RVA: 0x001A6054 File Offset: 0x001A4254
	public void Start()
	{
		this.OnValidate();
	}

	// Token: 0x060045B4 RID: 17844 RVA: 0x001A605C File Offset: 0x001A425C
	public void OnValidate()
	{
		base.GetComponent<Camera>().aspect = this.Aspect;
		this.method_1(this.From, this.To);
	}

	// Token: 0x060045B5 RID: 17845 RVA: 0x00385BB4 File Offset: 0x00383DB4
	public Material method_0()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this.Shader);
	}

	// Token: 0x060045B6 RID: 17846 RVA: 0x00385BEC File Offset: 0x00383DEC
	public void method_1(RenderTexture from, RenderTexture to)
	{
		if (this.Target != null)
		{
			int num = (int)this.Target.rect.width;
			int num2 = (int)this.Target.rect.height;
			if (num != from.width || num2 != from.height)
			{
				from.Release();
				from.width = num;
				from.height = num2;
				from.Create();
				to.Release();
				to.width = num;
				to.height = num2;
				to.Create();
			}
		}
	}

	// Token: 0x060045B7 RID: 17847 RVA: 0x00385C7C File Offset: 0x00383E7C
	public void method_2(RenderTexture from, RenderTexture to)
	{
		this.method_1(from, to);
		int num = to.width >> 1;
		int num2 = to.height >> 1;
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.ARGB32);
		temporary.name = "SpecialBlur RT";
		Graphics.Blit(from, to);
		Material material = this.method_0();
		for (int i = 0; i < this.BlurIterations; i++)
		{
			float num3 = (float)(1 << i);
			material.SetVector(SpecialBlur.int_0, new Vector4(this.Snrength * num3 / (float)num, 0f, 0f, 0f));
			DebugGraphics.Blit(to, temporary, material, 0);
			material.SetVector(SpecialBlur.int_0, new Vector4(0f, this.Snrength * num3 / (float)num2, 0f, 0f));
			DebugGraphics.Blit(temporary, to, material, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x060045B8 RID: 17848 RVA: 0x001A6081 File Offset: 0x001A4281
	public void OnPostRender()
	{
		this.method_2(this.From, this.To);
	}

	// Token: 0x04003A28 RID: 14888
	public Shader Shader;

	// Token: 0x04003A29 RID: 14889
	public RenderTexture From;

	// Token: 0x04003A2A RID: 14890
	public RenderTexture To;

	// Token: 0x04003A2B RID: 14891
	public RectTransform Target;

	// Token: 0x04003A2C RID: 14892
	public int BlurIterations = 1;

	// Token: 0x04003A2D RID: 14893
	public float Snrength = 1f;

	// Token: 0x04003A2E RID: 14894
	public float Aspect = 1f;

	// Token: 0x04003A2F RID: 14895
	private Material material_0;

	// Token: 0x04003A30 RID: 14896
	private static readonly int int_0 = Shader.PropertyToID("offsets");
}
