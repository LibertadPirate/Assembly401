using System;
using EFT.BlitDebug;
using Prism.Utils;
using UnityEngine;

// Token: 0x020006FF RID: 1791
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PrismAmbientObscurance : MonoBehaviour
{
	// Token: 0x1700095A RID: 2394
	// (get) Token: 0x06003AF1 RID: 15089 RVA: 0x0019E8E1 File Offset: 0x0019CAE1
	public RenderTextureFormat RenderTextureFormat_0
	{
		get
		{
			if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8))
			{
				return RenderTextureFormat.R8;
			}
			return RenderTextureFormat.ARGB32;
		}
	}

	// Token: 0x1700095B RID: 2395
	// (get) Token: 0x06003AF2 RID: 15090 RVA: 0x00358400 File Offset: 0x00356600
	// (set) Token: 0x06003AF3 RID: 15091 RVA: 0x0019E8F0 File Offset: 0x0019CAF0
	public int aoSampleCountValue
	{
		get
		{
			SampleCount sampleCount = this.aoSampleCount;
			if (sampleCount == SampleCount.Low)
			{
				return 10;
			}
			if (sampleCount == SampleCount.Medium)
			{
				return 14;
			}
			if (sampleCount != SampleCount.High)
			{
				return Mathf.Clamp((int)this.aoSampleCount, 1, 256);
			}
			return 18;
		}
		set
		{
			this.aoSampleCount = (SampleCount)value;
		}
	}

	// Token: 0x1700095C RID: 2396
	// (get) Token: 0x06003AF4 RID: 15092 RVA: 0x0019E8F9 File Offset: 0x0019CAF9
	public bool UsingTerrain
	{
		get
		{
			return Terrain.activeTerrain;
		}
	}

	// Token: 0x1700095D RID: 2397
	// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x0019E905 File Offset: 0x0019CB05
	public bool IsGBufferAvailable
	{
		get
		{
			return this.camera_0.actualRenderingPath == RenderingPath.DeferredShading;
		}
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x0019E915 File Offset: 0x0019CB15
	public Camera GetPrismCamera()
	{
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
			this.ssaa_0 = base.GetComponent<SSAA>();
		}
		return this.camera_0;
	}

	// Token: 0x06003AF7 RID: 15095 RVA: 0x0035843C File Offset: 0x0035663C
	public void OnEnable()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.ssaa_0 = base.GetComponent<SSAA>();
		if (!this.m_Shader)
		{
			this.m_Shader = GClass872.Find("Hidden/PrismAmbientObscurance");
			if (!this.m_Shader)
			{
				Debug.LogError("Couldn't find shader for PRISM! You shouldn't see this error.");
			}
		}
		if (!this.m_AOShader)
		{
			this.m_AOShader = GClass872.Find("Hidden/PrismKinoObscurance");
			if (!this.m_AOShader)
			{
				Debug.LogError("Couldn't find ao shader for PRISM! You shouldn't see this error.");
			}
		}
		if (this.useAmbientObscurance && (!this.IsGBufferAvailable || this.UsingTerrain))
		{
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x00358508 File Offset: 0x00356708
	public void OnDisable()
	{
		if (this.m_Material)
		{
			UnityEngine.Object.DestroyImmediate(this.m_Material);
			this.m_Material = null;
		}
		if (this.m_AOMaterial)
		{
			UnityEngine.Object.DestroyImmediate(this.m_AOMaterial);
			this.m_AOMaterial = null;
		}
		if (this.m_AOShader == this.m_Shader)
		{
			this.m_AOShader = null;
		}
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x0019E943 File Offset: 0x0019CB43
	public Material method_0(Shader shader)
	{
		if (!shader)
		{
			return null;
		}
		return new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x06003AFA RID: 15098 RVA: 0x0019E95D File Offset: 0x0019CB5D
	public void Reset()
	{
		this.OnDisable();
		this.OnEnable();
	}

	// Token: 0x06003AFB RID: 15099 RVA: 0x00358570 File Offset: 0x00356770
	public bool method_1()
	{
		if (this.m_Material == null && this.m_Shader != null && this.m_Shader.isSupported)
		{
			this.m_Material = this.method_0(this.m_Shader);
		}
		if (this.m_AOMaterial == null && this.m_AOShader != null && this.m_AOShader.isSupported)
		{
			this.m_AOMaterial = this.method_0(this.m_AOShader);
		}
		if (!this.m_Shader.isSupported)
		{
			Debug.LogError("Prism is not supported on this platform, or you have a shader compilation error somewhere. Disabling.");
			base.enabled = false;
			return false;
		}
		if (!this.m_AOShader.isSupported)
		{
			Debug.LogError("Prism (AO) is not supported on this platform, or you have a shader compilation error somewhere. Disabling AO.");
			this.m_AOShader = this.m_Shader;
			this.useAmbientObscurance = false;
		}
		return true;
	}

	// Token: 0x06003AFC RID: 15100 RVA: 0x00358640 File Offset: 0x00356840
	public void UpdateShaderValues()
	{
		if (this.m_Material == null)
		{
			return;
		}
		this.m_Material.shaderKeywords = null;
		this.m_AOMaterial.shaderKeywords = null;
		if (this.camera_0.allowHDR)
		{
			this.m_Material.EnableKeyword("PRISM_LINEAR_LOOKUP");
			this.m_Material.DisableKeyword("PRISM_GAMMA_LOOKUP");
		}
		else
		{
			this.m_Material.EnableKeyword("PRISM_GAMMA_LOOKUP");
			this.m_Material.DisableKeyword("PRISM_LINEAR_LOOKUP");
		}
		if (this.useAmbientObscurance)
		{
			if (!this.IsGBufferAvailable || this.UsingTerrain)
			{
				this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
				this.camera_0.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			this.m_Material.SetFloat(PrismAmbientObscurance.int_0, this.aoIntensity);
			this.m_Material.SetFloat(PrismAmbientObscurance.int_1, this.aoLightingContribution);
			if (this.useAODistanceCutoff)
			{
				this.m_AOMaterial.EnableKeyword("_AOCUTOFF_ON");
			}
			else
			{
				this.m_AOMaterial.DisableKeyword("_AOCUTOFF_ON");
			}
			if (this.IsGBufferAvailable && !this.UsingTerrain)
			{
				this.m_AOMaterial.EnableKeyword("_SOURCE_GBUFFER");
			}
			else
			{
				this.m_AOMaterial.DisableKeyword("_SOURCE_GBUFFER");
			}
			if (this.aoSampleCount == SampleCount.Low)
			{
				this.m_AOMaterial.EnableKeyword("_AOSAMPLECOUNT_LOWEST");
				this.m_AOMaterial.DisableKeyword("_AOSAMPLECOUNT_CUSTOM");
				this.m_AOMaterial.SetInt(PrismAmbientObscurance.int_2, this.aoSampleCountValue);
			}
			else
			{
				this.m_AOMaterial.EnableKeyword("_AOSAMPLECOUNT_CUSTOM");
				this.m_AOMaterial.DisableKeyword("_AOSAMPLECOUNT_LOWEST");
				this.m_AOMaterial.SetInt(PrismAmbientObscurance.int_2, this.aoSampleCountValue);
			}
			this.m_AOMaterial.SetInt(PrismAmbientObscurance.int_3, this.aoSampleCountValue);
			return;
		}
		this.m_Material.SetFloat(PrismAmbientObscurance.int_0, this.aoMinIntensity);
	}

	// Token: 0x06003AFD RID: 15101 RVA: 0x00358830 File Offset: 0x00356A30
	public void method_2(Material aoMaterial)
	{
		this.m_Material.SetFloat(PrismAmbientObscurance.int_1, this.aoLightingContribution);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_0, this.aoIntensity);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_4, this.aoRadius);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_5, this.aoBias * 0.02f);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_6, this.aoDownsample ? 0.5f : 1f);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_7, this.aoDistanceCutoffStart);
		aoMaterial.SetFloat(PrismAmbientObscurance.int_8, this.aoDistanceCutoffLength);
		aoMaterial.SetMatrix(PrismAmbientObscurance.int_9, this.camera_0.cameraToWorldMatrix);
		int num = this.ssaa_0 ? this.ssaa_0.GetInputWidth() : Screen.width;
		int num2 = this.ssaa_0 ? this.ssaa_0.GetInputHeight() : Screen.height;
		Matrix4x4 projectionMatrix = this.camera_0.projectionMatrix;
		Vector4 value = new Vector4(-2f / ((float)num * projectionMatrix[0]), -2f / ((float)num2 * projectionMatrix[5]), (1f - projectionMatrix[2]) / projectionMatrix[0], (1f + projectionMatrix[6]) / projectionMatrix[5]);
		aoMaterial.SetVector(PrismAmbientObscurance.int_10, value);
	}

	// Token: 0x06003AFE RID: 15102 RVA: 0x00358994 File Offset: 0x00356B94
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.useAmbientObscurance)
		{
			GClass860.BlitOrCopy(source, destination);
			Shader.SetGlobalTexture(PrismAmbientObscurance.int_11, Texture2D.blackTexture);
			return;
		}
		if (!this.method_1())
		{
			Graphics.CopyTexture(source, destination);
			return;
		}
		this.UpdateShaderValues();
		int num = 1;
		if (this.aoDownsample)
		{
			num = 2;
		}
		int width = source.width / num;
		int height = source.height / num;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
		temporary.name = "PrismAO RT";
		this.method_2(this.m_AOMaterial);
		DebugGraphics.Blit(null, temporary, this.m_AOMaterial, 0);
		if (this.aoBlurType == AOBlurType.Fast)
		{
			for (int i = 0; i < this.aoBlurIterations; i++)
			{
				this.m_AOMaterial.SetVector(PrismAmbientObscurance.int_12, new Vector4(-1f, 0f, 0f, 0f));
				RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
				temporary2.name = "PrismAO TmpRT3";
				DebugGraphics.Blit(temporary, temporary2, this.m_AOMaterial, (int)this.aoBlurType);
				RenderTexture.ReleaseTemporary(temporary);
				this.m_AOMaterial.SetVector(PrismAmbientObscurance.int_12, new Vector4(0f, 1f, 0f, 0f));
				temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
				temporary.name = "PrismAO RT";
				DebugGraphics.Blit(temporary2, temporary, this.m_AOMaterial, (int)this.aoBlurType);
				RenderTexture.ReleaseTemporary(temporary2);
			}
		}
		else
		{
			for (int j = 0; j < this.aoBlurIterations; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					this.m_AOMaterial.SetVector(PrismAmbientObscurance.int_12, new Vector4(-1f, 0f, 0f, 0f));
					RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
					temporary2.name = "PrismAO TmpRT3";
					DebugGraphics.Blit(temporary, temporary2, this.m_AOMaterial, (int)(this.aoBlurType + k));
					RenderTexture.ReleaseTemporary(temporary);
					this.m_AOMaterial.SetVector(PrismAmbientObscurance.int_12, new Vector4(0f, 1f, 0f, 0f));
					temporary = RenderTexture.GetTemporary(width, height, 0, this.RenderTextureFormat_0, RenderTextureReadWrite.Linear);
					temporary.name = "PrismAO RT";
					DebugGraphics.Blit(temporary2, temporary, this.m_AOMaterial, (int)(this.aoBlurType + k));
					RenderTexture.ReleaseTemporary(temporary2);
				}
			}
		}
		if (this.aoShowDebug)
		{
			DebugGraphics.Blit(temporary, destination, this.m_AOMaterial, 2);
		}
		else
		{
			this.m_Material.SetTexture(PrismAmbientObscurance.int_13, temporary);
			Shader.SetGlobalTexture(PrismAmbientObscurance.int_11, temporary);
			DebugGraphics.Blit(source, destination, this.m_Material, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	// Token: 0x04002F92 RID: 12178
	public Material m_Material;

	// Token: 0x04002F93 RID: 12179
	public Shader m_Shader;

	// Token: 0x04002F94 RID: 12180
	public Material m_AOMaterial;

	// Token: 0x04002F95 RID: 12181
	public Shader m_AOShader;

	// Token: 0x04002F96 RID: 12182
	private Camera camera_0;

	// Token: 0x04002F97 RID: 12183
	private SSAA ssaa_0;

	// Token: 0x04002F98 RID: 12184
	public bool useAmbientObscurance;

	// Token: 0x04002F99 RID: 12185
	public SampleCount aoSampleCount = SampleCount.Low;

	// Token: 0x04002F9A RID: 12186
	public bool useAODistanceCutoff;

	// Token: 0x04002F9B RID: 12187
	public float aoDistanceCutoffLength = 50f;

	// Token: 0x04002F9C RID: 12188
	public float aoDistanceCutoffStart = 500f;

	// Token: 0x04002F9D RID: 12189
	public float aoIntensity = 0.7f;

	// Token: 0x04002F9E RID: 12190
	public float aoMinIntensity;

	// Token: 0x04002F9F RID: 12191
	public float aoRadius = 1f;

	// Token: 0x04002FA0 RID: 12192
	public bool aoDownsample;

	// Token: 0x04002FA1 RID: 12193
	public AOBlurType aoBlurType = AOBlurType.Fast;

	// Token: 0x04002FA2 RID: 12194
	[Range(0f, 3f)]
	public int aoBlurIterations = 1;

	// Token: 0x04002FA3 RID: 12195
	public float aoBias = 0.1f;

	// Token: 0x04002FA4 RID: 12196
	public float aoBlurFilterDistance = 1.25f;

	// Token: 0x04002FA5 RID: 12197
	public float aoLightingContribution = 1f;

	// Token: 0x04002FA6 RID: 12198
	public bool aoShowDebug;

	// Token: 0x04002FA7 RID: 12199
	public bool advancedAO;

	// Token: 0x04002FA8 RID: 12200
	private static readonly int int_0 = Shader.PropertyToID("_AOIntensity");

	// Token: 0x04002FA9 RID: 12201
	private static readonly int int_1 = Shader.PropertyToID("_AOLuminanceWeighting");

	// Token: 0x04002FAA RID: 12202
	private static readonly int int_2 = Shader.PropertyToID("_AOSampleCount");

	// Token: 0x04002FAB RID: 12203
	private static readonly int int_3 = Shader.PropertyToID("_AOSpiralTurns");

	// Token: 0x04002FAC RID: 12204
	private static readonly int int_4 = Shader.PropertyToID("_AORadius");

	// Token: 0x04002FAD RID: 12205
	private static readonly int int_5 = Shader.PropertyToID("_AOBias");

	// Token: 0x04002FAE RID: 12206
	private static readonly int int_6 = Shader.PropertyToID("_AOTargetScale");

	// Token: 0x04002FAF RID: 12207
	private static readonly int int_7 = Shader.PropertyToID("_AOCutoff");

	// Token: 0x04002FB0 RID: 12208
	private static readonly int int_8 = Shader.PropertyToID("_AOCutoffRange");

	// Token: 0x04002FB1 RID: 12209
	private static readonly int int_9 = Shader.PropertyToID("_AOCameraModelView");

	// Token: 0x04002FB2 RID: 12210
	private static readonly int int_10 = Shader.PropertyToID("_AOProjInfo");

	// Token: 0x04002FB3 RID: 12211
	private static readonly int int_11 = Shader.PropertyToID("_AOTex_PrismAO");

	// Token: 0x04002FB4 RID: 12212
	private static readonly int int_12 = Shader.PropertyToID("_AOBlurVector");

	// Token: 0x04002FB5 RID: 12213
	private static readonly int int_13 = Shader.PropertyToID("_AOTex");
}
