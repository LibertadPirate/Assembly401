using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000860 RID: 2144
[ExecuteInEditMode]
public class FogLight : LightOverride
{
	// Token: 0x06004541 RID: 17729 RVA: 0x001A5B55 File Offset: 0x001A3D55
	public override bool GetForceOn()
	{
		return this.m_ForceOnForFog;
	}

	// Token: 0x06004542 RID: 17730 RVA: 0x00381FD8 File Offset: 0x003801D8
	public void method_1()
	{
		this.areaLight_1 = base.GetComponent<AreaLight>();
		if (this.bool_1 && this.areaLight_1 != null && this.areaLight_1.m_Negative)
		{
			LightManager<FogLight>.Remove(this);
			this.bool_1 = false;
			this.method_3();
		}
		if (!this.bool_1 && this.areaLight_1 != null && !this.areaLight_1.m_Negative)
		{
			this.bool_1 = LightManager<FogLight>.Add(this);
		}
	}

	// Token: 0x06004543 RID: 17731 RVA: 0x001A5B5D File Offset: 0x001A3D5D
	public void OnEnable()
	{
		this.method_1();
	}

	// Token: 0x06004544 RID: 17732 RVA: 0x001A5B65 File Offset: 0x001A3D65
	public new void Update()
	{
		this.method_1();
	}

	// Token: 0x06004545 RID: 17733 RVA: 0x001A5B6D File Offset: 0x001A3D6D
	public void OnDisable()
	{
		LightManager<FogLight>.Remove(this);
		this.bool_1 = false;
		this.method_3();
	}

	// Token: 0x17000A86 RID: 2694
	// (get) Token: 0x06004546 RID: 17734 RVA: 0x001A5B82 File Offset: 0x001A3D82
	public bool Boolean_0
	{
		get
		{
			return this.m_Shadows && base.type == LightOverride.Type.Directional;
		}
	}

	// Token: 0x06004547 RID: 17735 RVA: 0x00382058 File Offset: 0x00380258
	public void method_2()
	{
		if (this.commandBuffer_0 == null && this.Boolean_0)
		{
			Light component = base.GetComponent<Light>();
			this.commandBuffer_0 = new CommandBuffer();
			this.commandBuffer_0.name = "Grab shadowmap for Volumetric Fog";
			component.AddCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
			this.commandBuffer_1 = new CommandBuffer();
			this.commandBuffer_1.name = "Grab shadow params for Volumetric Fog";
			component.AddCommandBuffer(LightEvent.BeforeScreenspaceMask, this.commandBuffer_1);
			this.material_0 = new Material(this.m_BlurShadowmapShader);
			this.material_0.hideFlags = HideFlags.HideAndDontSave;
			this.material_1 = new Material(this.m_CopyShadowParamsShader);
			this.material_1.hideFlags = HideFlags.HideAndDontSave;
			return;
		}
	}

	// Token: 0x06004548 RID: 17736 RVA: 0x00382110 File Offset: 0x00380310
	public void UpdateDirectionalShadowmap()
	{
		this.method_2();
		if (this.commandBuffer_0 != null)
		{
			this.commandBuffer_0.Clear();
		}
		if (this.commandBuffer_1 != null)
		{
			this.commandBuffer_1.Clear();
		}
		if (!this.Boolean_0)
		{
			return;
		}
		if (this.computeBuffer_0 == null)
		{
			this.computeBuffer_0 = new ComputeBuffer(1, 336);
		}
		Graphics.SetRandomWriteTarget(2, this.computeBuffer_0);
		this.commandBuffer_1.DrawProcedural(Matrix4x4.identity, this.material_1, 0, MeshTopology.Points, 1);
		int num = 4096;
		int num2 = Mathf.Min((int)this.m_ShadowmapRes, 2048);
		int num3 = (int)Mathf.Log((float)(4096 / num2), 2f);
		RenderTargetIdentifier renderTargetIdentifier = BuiltinRenderTextureType.CurrentActive;
		this.commandBuffer_0.SetShadowSamplingMode(renderTargetIdentifier, ShadowSamplingMode.RawDepth);
		RenderTextureFormat format = RenderTextureFormat.RGHalf;
		this.method_4(ref this.renderTexture_0);
		this.renderTexture_0 = RenderTexture.GetTemporary(num2, num2, 0, RenderTextureFormat.RGHalf, RenderTextureReadWrite.Linear);
		this.renderTexture_0.filterMode = FilterMode.Bilinear;
		this.renderTexture_0.wrapMode = TextureWrapMode.Clamp;
		if (this.int_0 == null || this.int_0.Length != num3 - 1)
		{
			this.int_0 = new int[num3 - 1];
		}
		int i = 0;
		int num4 = num / 2;
		while (i < num3)
		{
			this.commandBuffer_0.SetGlobalVector("_TexelSize", new Vector4(0.5f / (float)num4, 0.5f / (float)num4, 0f, 0f));
			RenderTargetIdentifier dest;
			if (i < num3 - 1)
			{
				this.int_0[i] = Shader.PropertyToID("ShadowmapDownscaleTemp" + i.ToString());
				this.commandBuffer_0.GetTemporaryRT(this.int_0[i], num4, num4, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Linear);
				dest = new RenderTargetIdentifier(this.int_0[i]);
			}
			else
			{
				dest = new RenderTargetIdentifier(this.renderTexture_0);
			}
			if (i == 0)
			{
				this.commandBuffer_0.SetGlobalTexture("_DirShadowmap", renderTargetIdentifier);
				this.commandBuffer_0.Blit(null, dest, this.material_0, 4);
			}
			else
			{
				this.commandBuffer_0.Blit(this.int_0[i - 1], dest, this.material_0, 5);
			}
			num4 /= 2;
			i++;
		}
	}

	// Token: 0x06004549 RID: 17737 RVA: 0x00382330 File Offset: 0x00380530
	public void method_3()
	{
		if (this.commandBuffer_0 != null)
		{
			this.commandBuffer_0.Clear();
		}
		if (this.commandBuffer_1 != null)
		{
			this.commandBuffer_1.Clear();
		}
		if (this.computeBuffer_0 != null)
		{
			this.computeBuffer_0.Release();
		}
		this.computeBuffer_0 = null;
	}

	// Token: 0x0600454A RID: 17738 RVA: 0x00382380 File Offset: 0x00380580
	public bool SetUpDirectionalShadowmapForSampling(bool shadows, ComputeShader cs, int kernel)
	{
		if (shadows && this.computeBuffer_0 != null && !(this.renderTexture_0 == null))
		{
			cs.SetFloat("_DirLightShadows", 1f);
			cs.SetBuffer(kernel, "_ShadowParams", this.computeBuffer_0);
			cs.SetTexture(kernel, "_DirectionalShadowmap", this.renderTexture_0);
			return true;
		}
		cs.SetFloat("_DirLightShadows", 0f);
		return false;
	}

	// Token: 0x0600454B RID: 17739 RVA: 0x001A5B97 File Offset: 0x001A3D97
	public void method_4(ref RenderTexture rt)
	{
		if (rt == null)
		{
			return;
		}
		RenderTexture.ReleaseTemporary(rt);
		rt = null;
	}

	// Token: 0x0400392E RID: 14638
	public bool m_ForceOnForFog;

	// Token: 0x0400392F RID: 14639
	[Tooltip("Only one shadowed fog AreaLight at a time.")]
	[Header("Shadows")]
	public bool m_Shadows;

	// Token: 0x04003930 RID: 14640
	[Tooltip("Always at most half the res of the AreaLight's shadowmap.")]
	public FogLight.TextureSize m_ShadowmapRes = FogLight.TextureSize.x256;

	// Token: 0x04003931 RID: 14641
	[Range(0f, 3f)]
	public int m_BlurIterations;

	// Token: 0x04003932 RID: 14642
	[GAttribute13(0f)]
	public float m_BlurSize = 1f;

	// Token: 0x04003933 RID: 14643
	[GAttribute13(0f)]
	[Tooltip("Affects shadow softness.")]
	public float m_ESMExponent = 40f;

	// Token: 0x04003934 RID: 14644
	public bool m_Bounded = true;

	// Token: 0x04003935 RID: 14645
	private bool bool_1;

	// Token: 0x04003936 RID: 14646
	private AreaLight areaLight_1;

	// Token: 0x04003937 RID: 14647
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003938 RID: 14648
	private CommandBuffer commandBuffer_1;

	// Token: 0x04003939 RID: 14649
	private RenderTexture renderTexture_0;

	// Token: 0x0400393A RID: 14650
	private ComputeBuffer computeBuffer_0;

	// Token: 0x0400393B RID: 14651
	public Shader m_BlurShadowmapShader;

	// Token: 0x0400393C RID: 14652
	private Material material_0;

	// Token: 0x0400393D RID: 14653
	public Shader m_CopyShadowParamsShader;

	// Token: 0x0400393E RID: 14654
	private Material material_1;

	// Token: 0x0400393F RID: 14655
	private int[] int_0;

	// Token: 0x02002536 RID: 9526
	public enum TextureSize
	{
		// Token: 0x0400DB7C RID: 56188
		x256 = 256,
		// Token: 0x0400DB7D RID: 56189
		x512 = 512,
		// Token: 0x0400DB7E RID: 56190
		x1024 = 1024
	}
}
