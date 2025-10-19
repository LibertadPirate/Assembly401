using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x020000BB RID: 187
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera God Rays")]
public class TOD_Rays : TOD_ImageEffect
{
	// Token: 0x0600042B RID: 1067 RVA: 0x002781FC File Offset: 0x002763FC
	public void OnEnable()
	{
		if (!this.GodRayShader)
		{
			this.GodRayShader = GClass872.Find("Hidden/Time of Day/God Rays");
		}
		if (!this.ScreenClearShader)
		{
			this.ScreenClearShader = GClass872.Find("Hidden/Time of Day/Screen Clear");
		}
		this.material_0 = base.CreateMaterial(this.GodRayShader);
		this.material_1 = base.CreateMaterial(this.ScreenClearShader);
	}

	// Token: 0x0600042C RID: 1068 RVA: 0x0017841C File Offset: 0x0017661C
	public void OnDisable()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
		if (this.material_1)
		{
			UnityEngine.Object.DestroyImmediate(this.material_1);
		}
	}

	// Token: 0x0600042D RID: 1069 RVA: 0x00278268 File Offset: 0x00276468
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!base.CheckSupport(this.UseDepthTexture, false))
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.Sky.Components.Rays = this;
		int width;
		int height;
		int depthBuffer;
		if (this.Resolution == TOD_Rays.ResolutionType.High)
		{
			width = source.width;
			height = source.height;
			depthBuffer = 0;
		}
		else if (this.Resolution == TOD_Rays.ResolutionType.Normal)
		{
			width = source.width / 2;
			height = source.height / 2;
			depthBuffer = 0;
		}
		else
		{
			width = source.width / 4;
			height = source.height / 4;
			depthBuffer = 0;
		}
		Vector3 vector = this.cam.WorldToViewportPoint(base.Sky.Components.LightTransform.position);
		this.material_0.SetVector(TOD_Rays.int_1, new Vector4(1f, 1f, 0f, 0f) * this.BlurRadius);
		this.material_0.SetVector(TOD_Rays.int_2, new Vector4(vector.x, vector.y, vector.z, this.MaxRadius));
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, depthBuffer);
		if (this.UseDepthTexture)
		{
			DebugGraphics.Blit(source, temporary, this.material_0, 2);
		}
		else
		{
			DebugGraphics.Blit(source, temporary, this.material_0, 3);
		}
		base.DrawBorder(temporary, this.material_1);
		float num = this.BlurRadius * 0.0013020834f;
		this.material_0.SetVector(TOD_Rays.int_1, new Vector4(num, num, 0f, 0f));
		this.material_0.SetVector(TOD_Rays.int_2, new Vector4(vector.x, vector.y, vector.z, this.MaxRadius));
		for (int i = 0; i < this.BlurIterations; i++)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, depthBuffer);
			DebugGraphics.Blit(temporary, temporary2, this.material_0, 1);
			RenderTexture.ReleaseTemporary(temporary);
			num = this.BlurRadius * (((float)i * 2f + 1f) * 6f) / 768f;
			this.material_0.SetVector(TOD_Rays.int_1, new Vector4(num, num, 0f, 0f));
			temporary = RenderTexture.GetTemporary(width, height, depthBuffer);
			DebugGraphics.Blit(temporary2, temporary, this.material_0, 1);
			RenderTexture.ReleaseTemporary(temporary2);
			num = this.BlurRadius * (((float)i * 2f + 2f) * 6f) / 768f;
			this.material_0.SetVector(TOD_Rays.int_1, new Vector4(num, num, 0f, 0f));
		}
		Vector4 value = ((double)vector.z >= 0.0) ? (this.Intensity * base.Sky.RayColor) : Vector4.zero;
		this.material_0.SetVector(TOD_Rays.int_3, value);
		this.material_0.SetTexture(TOD_Rays.int_4, temporary);
		if (this.BlendMode == TOD_Rays.BlendModeType.Screen)
		{
			DebugGraphics.Blit(source, destination, this.material_0, 0);
		}
		else
		{
			DebugGraphics.Blit(source, destination, this.material_0, 4);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x040003CD RID: 973
	public Shader GodRayShader;

	// Token: 0x040003CE RID: 974
	public Shader ScreenClearShader;

	// Token: 0x040003CF RID: 975
	public TOD_Rays.ResolutionType Resolution = TOD_Rays.ResolutionType.Normal;

	// Token: 0x040003D0 RID: 976
	public TOD_Rays.BlendModeType BlendMode;

	// Token: 0x040003D1 RID: 977
	[GAttribute2(0f, 4f)]
	public int BlurIterations = 2;

	// Token: 0x040003D2 RID: 978
	[GAttribute0(0f)]
	public float BlurRadius = 2f;

	// Token: 0x040003D3 RID: 979
	[GAttribute0(0f)]
	public float Intensity = 1f;

	// Token: 0x040003D4 RID: 980
	[GAttribute0(0f)]
	public float MaxRadius = 0.5f;

	// Token: 0x040003D5 RID: 981
	public bool UseDepthTexture = true;

	// Token: 0x040003D6 RID: 982
	private Material material_0;

	// Token: 0x040003D7 RID: 983
	private Material material_1;

	// Token: 0x040003D8 RID: 984
	private static readonly int int_1 = Shader.PropertyToID("_BlurRadius4");

	// Token: 0x040003D9 RID: 985
	private static readonly int int_2 = Shader.PropertyToID("_LightPosition");

	// Token: 0x040003DA RID: 986
	private static readonly int int_3 = Shader.PropertyToID("_LightColor");

	// Token: 0x040003DB RID: 987
	private static readonly int int_4 = Shader.PropertyToID("_ColorBuffer");

	// Token: 0x040003DC RID: 988
	private const int int_5 = 2;

	// Token: 0x040003DD RID: 989
	private const int int_6 = 3;

	// Token: 0x040003DE RID: 990
	private const int int_7 = 1;

	// Token: 0x040003DF RID: 991
	private const int int_8 = 0;

	// Token: 0x040003E0 RID: 992
	private const int int_9 = 4;

	// Token: 0x020021F2 RID: 8690
	public enum ResolutionType
	{
		// Token: 0x0400CF4C RID: 53068
		Low,
		// Token: 0x0400CF4D RID: 53069
		Normal,
		// Token: 0x0400CF4E RID: 53070
		High
	}

	// Token: 0x020021F3 RID: 8691
	public enum BlendModeType
	{
		// Token: 0x0400CF50 RID: 53072
		Screen,
		// Token: 0x0400CF51 RID: 53073
		Add
	}
}
