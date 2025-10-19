using System;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// Token: 0x0200009A RID: 154
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Time of Day/Camera MBOIT Scattering")]
public class MBOIT_Scattering : TOD_ImageEffect
{
	// Token: 0x1700012D RID: 301
	// (get) Token: 0x060003B0 RID: 944 RVA: 0x00177FAD File Offset: 0x001761AD
	public float SlicesFarDistance
	{
		get
		{
			return this.float_0;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x00177FB5 File Offset: 0x001761B5
	// (set) Token: 0x060003B2 RID: 946 RVA: 0x00177FBD File Offset: 0x001761BD
	public float SlicesDistributionExponent
	{
		get
		{
			return this.float_1;
		}
		set
		{
			if (value != this.float_1)
			{
				this.float_1 = value;
				this.bool_3 = true;
			}
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x00177FD6 File Offset: 0x001761D6
	public bool IsDataUpdated
	{
		get
		{
			return this.bool_2;
		}
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00177FDE File Offset: 0x001761DE
	public void Start()
	{
		if (!this.bool_4)
		{
			this.method_0();
		}
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x00275C78 File Offset: 0x00273E78
	public void method_0()
	{
		this.mesh_0 = new Mesh();
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(1f, 1f, 0f),
			new Vector3(-1f, 1f, 0f)
		};
		this.mesh_0.vertices = vertices;
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		this.mesh_0.uv = uv;
		int[] triangles = new int[]
		{
			0,
			1,
			2,
			2,
			3,
			0
		};
		this.mesh_0.triangles = triangles;
		this.camera_0 = base.GetComponent<Camera>();
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "TOD_ScatteringCmd";
		this.camera_0.AddCommandBuffer(CameraEvent.AfterLighting, this.commandBuffer_0);
		this.ssaa_0 = base.GetComponent<SSAA>();
		this.bool_4 = true;
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x00275DF4 File Offset: 0x00273FF4
	public void OnDestroy()
	{
		this.bool_4 = false;
		if (this.computeBuffer_0 != null)
		{
			this.computeBuffer_0.Release();
			this.computeBuffer_0 = null;
		}
		if (this.renderTexture_0 != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(this.renderTexture_0);
				UnityEngine.Object.Destroy(this.renderTexture_1);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
				UnityEngine.Object.DestroyImmediate(this.renderTexture_1);
			}
			this.renderTexture_0 = null;
			this.renderTexture_1 = null;
		}
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x00275E74 File Offset: 0x00274074
	public void OnPreCull()
	{
		float num = this.ScatterColorMultiplier.r / this.ScatterColorMultiplier.a;
		float num2 = this.ScatterColorMultiplier.g / this.ScatterColorMultiplier.a;
		float num3 = this.ScatterColorMultiplier.b / this.ScatterColorMultiplier.a;
		Shader.SetGlobalColor("ScatterColorMultiplier", new Color(num, num2, num3, 1f));
		Shader.SetGlobalFloat("ScatterDensityMultiplier", this.ScatterDensityMultiplier);
		Shader.SetGlobalFloat("ScatterDensityPower", this.ScatterDensityPower);
		Shader.SetGlobalFloat("ScatterDensityBias", this.ScatterDensityBias);
		Shader.SetGlobalFloat("ScatterGreyscale", this.ScatterGreyscale);
		Shader.SetGlobalFloat("SOFT_SCALE", this.SOFT_SCALE);
		Shader.SetGlobalFloat("SOFT_CONTRAST_POWER", this.SOFT_CONTRAST_POWER);
		this.struct0_0[0].ColorMultiplierRed = num;
		this.struct0_0[0].ColorMultiplierGreen = num2;
		this.struct0_0[0].ColorMultiplierBlue = num3;
		this.struct0_0[0].ScatterDensityMultiplier = this.ScatterDensityMultiplier;
		this.struct0_0[0].ScatterDensityPower = this.ScatterDensityPower;
		this.struct0_0[0].ScatterDensityBias = this.ScatterDensityBias;
		this.struct0_0[0].ScatterGreyscale = this.ScatterGreyscale;
		this.struct0_0[0].HeightFalloffFactor = this.HeightFalloffFactor;
		if (this.computeBuffer_1 == null)
		{
			this.computeBuffer_1 = new ComputeBuffer(1, Marshal.SizeOf<MBOIT_Scattering.Struct0>());
		}
		this.computeBuffer_1.SetData(this.struct0_0, 0, 0, 1);
		if (this.bool_3)
		{
			this.method_2();
		}
		this.OnRenderImageMBOITMode(this.computeBuffer_1);
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00276030 File Offset: 0x00274230
	public void method_1()
	{
		if (this.renderTexture_0 != null)
		{
			this.renderTexture_0.Release();
			this.renderTexture_0 = null;
		}
		if (this.renderTexture_1 != null)
		{
			this.renderTexture_1.Release();
			this.renderTexture_1 = null;
		}
		this.bool_2 = true;
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00276084 File Offset: 0x00274284
	public void method_2()
	{
		if (this.computeBuffer_0 == null)
		{
			this.computeBuffer_0 = new ComputeBuffer(10, 4);
			this.bool_2 = true;
		}
		float[] array = new float[10];
		for (int i = 0; i < 10; i++)
		{
			float num = (float)i / 9f;
			num = Mathf.Pow(num, this.SlicesDistributionExponent) * this.float_0;
			array[i] = num;
		}
		this.computeBuffer_0.SetData(array);
		this.bool_3 = false;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x002760F8 File Offset: 0x002742F8
	public void method_3(int width, int height)
	{
		if (this.renderTexture_0 != null && (this.renderTexture_0.width != width || this.renderTexture_0.height != height))
		{
			this.method_1();
		}
		if (this.computeBuffer_0 == null)
		{
			this.method_2();
		}
		if (this.renderTexture_0 == null)
		{
			this.renderTexture_0 = new RenderTexture(width, height, 0, GraphicsFormat.B10G11R11_UFloatPack32);
			this.renderTexture_0.name = "ScatterSlicesColor";
			this.renderTexture_0.dimension = TextureDimension.Tex2DArray;
			this.renderTexture_0.volumeDepth = 10;
			this.renderTexture_0.enableRandomWrite = true;
			this.renderTexture_0.Create();
			this.renderTexture_1 = new RenderTexture(width, height, 0, GraphicsFormat.R8_UNorm);
			this.renderTexture_1.name = "ScatterSlicesAlpha";
			this.renderTexture_1.dimension = TextureDimension.Tex2DArray;
			this.renderTexture_1.volumeDepth = 10;
			this.renderTexture_1.enableRandomWrite = true;
			this.renderTexture_1.Create();
		}
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00276200 File Offset: 0x00274400
	public void OnRenderImageMBOITMode(ComputeBuffer scatteringParameters)
	{
		int num = (this.ssaa_0 != null) ? this.ssaa_0.GetInputWidth() : this.camera_0.pixelWidth;
		int num2 = (this.ssaa_0 != null) ? this.ssaa_0.GetInputHeight() : this.camera_0.pixelHeight;
		this.method_3(num, num2);
		base.Sky.Components.MBOITScattering = this;
		this.commandBuffer_0.Clear();
		if (this.Lighten)
		{
			this.commandBuffer_0.EnableShaderKeyword("LIGHTEN");
		}
		else
		{
			this.commandBuffer_0.DisableShaderKeyword("LIGHTEN");
		}
		float num3 = (this.cam.farClipPlane - this.cam.nearClipPlane) / 9f;
		Vector3 position = this.cam.transform.position;
		this.commandBuffer_0.SetGlobalVector(MBOIT_Scattering.int_3, new Vector4(this.HeightFalloff, position.y - this.ZeroLevel, this.GlobalDensity, 0f));
		this.commandBuffer_0.SetComputeTextureParam(this.ScatteringSlicesComputeShader, 0, "Result", this.renderTexture_0);
		this.commandBuffer_0.SetComputeTextureParam(this.ScatteringSlicesComputeShader, 0, "ResultAlpha", this.renderTexture_1);
		this.commandBuffer_0.SetComputeBufferParam(this.ScatteringSlicesComputeShader, 0, "_Slices", this.computeBuffer_0);
		this.commandBuffer_0.SetComputeBufferParam(this.ScatteringSlicesComputeShader, 0, "ScatteringParameters", scatteringParameters);
		float nearClipPlane = this.cam.nearClipPlane;
		float farClipPlane = this.cam.farClipPlane;
		float fieldOfView = this.cam.fieldOfView;
		float aspect = this.cam.aspect;
		Vector3 forward = this.cam.transform.forward;
		Vector3 right = this.cam.transform.right;
		Vector3 up = this.cam.transform.up;
		Matrix4x4 identity = Matrix4x4.identity;
		float num4 = fieldOfView * 0.5f;
		Vector3 b = right * nearClipPlane * Mathf.Tan(num4 * 0.017453292f) * aspect;
		Vector3 b2 = up * nearClipPlane * Mathf.Tan(num4 * 0.017453292f);
		Vector3 vector = forward * nearClipPlane - b + b2;
		float d = vector.magnitude * farClipPlane / nearClipPlane;
		vector.Normalize();
		vector *= d;
		Vector3 vector2 = forward * nearClipPlane + b + b2;
		vector2.Normalize();
		vector2 *= d;
		Vector3 vector3 = forward * nearClipPlane + b - b2;
		vector3.Normalize();
		vector3 *= d;
		Vector3 vector4 = forward * nearClipPlane - b - b2;
		vector4.Normalize();
		vector4 *= d;
		identity.SetRow(0, vector);
		identity.SetRow(1, vector2);
		identity.SetRow(2, vector3);
		identity.SetRow(3, vector4);
		this.commandBuffer_0.SetComputeMatrixParam(this.ScatteringSlicesComputeShader, MBOIT_Scattering.int_1, identity);
		WindowsManager instance = WindowsManager.Instance;
		ComputeBuffer buffer;
		if (instance != null && instance.IsActive && instance.TryGetCameraParameters(this.camera_0, out buffer))
		{
			this.commandBuffer_0.SetComputeBufferParam(this.ScatteringSlicesComputeShader, 0, MBOIT_Scattering.int_5, buffer);
		}
		this.commandBuffer_0.SetComputeFloatParam(this.ScatteringSlicesComputeShader, MBOIT_Scattering.int_4, this.SunrizeGlow);
		this.commandBuffer_0.SetComputeVectorParam(this.ScatteringSlicesComputeShader, "_ResolutionOut", new Vector4((float)this.renderTexture_0.width, (float)this.renderTexture_0.height, 1f / (float)this.renderTexture_0.width, 1f / (float)this.renderTexture_0.height));
		this.commandBuffer_0.SetComputeVectorParam(this.ScatteringSlicesComputeShader, "_ResolutionIn", new Vector4((float)num, (float)num2, 1f / (float)num, 1f / (float)num2));
		this.commandBuffer_0.SetComputeTextureParam(this.ScatteringSlicesComputeShader, 0, "_DepthTexture", this.renderTexture_2);
		this.commandBuffer_0.SetComputeFloatParam(this.ScatteringSlicesComputeShader, "_DitherScale", this.MBOITDitherScale);
		this.commandBuffer_0.SetComputeTextureParam(this.ScatteringSlicesComputeShader, 0, MBOIT_Scattering.int_2, this.DitheringTexture);
		this.commandBuffer_0.SetComputeIntParam(this.ScatteringSlicesComputeShader, "SlicesCount", 10);
		int threadGroupsX = this.renderTexture_0.width / 8 + (((this.renderTexture_0.width & 7) > 0) ? 1 : 0);
		int threadGroupsY = this.renderTexture_0.height / 8 + (((this.renderTexture_0.height & 7) > 0) ? 1 : 0);
		this.commandBuffer_0.DispatchCompute(this.ScatteringSlicesComputeShader, 0, threadGroupsX, threadGroupsY, 1);
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00276700 File Offset: 0x00274900
	public void RenderMoments(CommandBuffer cmd, RenderTexture depthBuffer, RenderTexture moments0UAV, RenderTexture moments1UAV, RenderTexture fogAlpha)
	{
		this.renderTexture_2 = depthBuffer;
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		this.method_3(moments0UAV.width, moments0UAV.height);
		if (this.computeBuffer_0 != null)
		{
			string name = "RenderFogMoments";
			cmd.BeginSample(name);
			int threadGroupsX = moments0UAV.width / 8 + (((moments0UAV.width & 7) > 0) ? 1 : 0);
			int threadGroupsY = moments0UAV.height / 8 + (((moments0UAV.height & 7) > 0) ? 1 : 0);
			cmd.SetComputeBufferParam(this.ScatteringMBOITComputeShader, 0, "_Slices", this.computeBuffer_0);
			cmd.SetComputeIntParam(this.ScatteringMBOITComputeShader, "SlicesCount", 10);
			cmd.SetComputeVectorParam(this.ScatteringMBOITComputeShader, "_ResolutionOut", new Vector4((float)this.renderTexture_0.width, (float)this.renderTexture_0.height, 1f / (float)this.renderTexture_0.width, 1f / (float)this.renderTexture_0.height));
			cmd.SetComputeTextureParam(this.ScatteringMBOITComputeShader, 0, "Moments0", moments0UAV);
			cmd.SetComputeTextureParam(this.ScatteringMBOITComputeShader, 0, "Moments1", moments1UAV);
			cmd.SetComputeTextureParam(this.ScatteringMBOITComputeShader, 0, "TotalAlpha", fogAlpha);
			cmd.SetComputeTextureParam(this.ScatteringMBOITComputeShader, 0, "_slices2DArray", this.renderTexture_0);
			cmd.SetComputeTextureParam(this.ScatteringMBOITComputeShader, 0, "_slicesAlpha2DArray", this.renderTexture_1);
			cmd.DispatchCompute(this.ScatteringMBOITComputeShader, 0, threadGroupsX, threadGroupsY, 1);
			cmd.EndSample(name);
		}
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00276894 File Offset: 0x00274A94
	public void RenderNormalizationFactor(CommandBuffer cmd, RenderTexture moments0UAV, RenderTexture moments1UAV, RenderTexture momentsRcp)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (this.computeBuffer_0 != null)
		{
			string name = "RenderFogNormalizationFactor";
			cmd.BeginSample(name);
			cmd.SetComputeBufferParam(this.ScatteringMBOITRCPComputeShader, 0, "_Slices", this.computeBuffer_0);
			cmd.SetComputeIntParam(this.ScatteringMBOITRCPComputeShader, "SlicesCount", 10);
			cmd.SetComputeVectorParam(this.ScatteringMBOITRCPComputeShader, "_ResolutionOut", new Vector4((float)this.renderTexture_0.width, (float)this.renderTexture_0.height, 1f / (float)this.renderTexture_0.width, 1f / (float)this.renderTexture_0.height));
			cmd.SetComputeTextureParam(this.ScatteringMBOITRCPComputeShader, 0, "Moments0", moments0UAV);
			cmd.SetComputeTextureParam(this.ScatteringMBOITRCPComputeShader, 0, "Moments1", moments1UAV);
			cmd.SetComputeTextureParam(this.ScatteringMBOITRCPComputeShader, 0, "MomentsRcp", momentsRcp);
			cmd.SetComputeTextureParam(this.ScatteringMBOITRCPComputeShader, 0, "_slices2DArray", this.renderTexture_0);
			cmd.SetComputeTextureParam(this.ScatteringMBOITRCPComputeShader, 0, "_slicesAlpha2DArray", this.renderTexture_1);
			int threadGroupsX = moments0UAV.width / 8 + (((moments0UAV.width & 7) > 0) ? 1 : 0);
			int threadGroupsY = moments0UAV.height / 8 + (((moments0UAV.height & 7) > 0) ? 1 : 0);
			cmd.DispatchCompute(this.ScatteringMBOITRCPComputeShader, 0, threadGroupsX, threadGroupsY, 1);
			cmd.EndSample(name);
		}
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00276A0C File Offset: 0x00274C0C
	public void RenderWithMBOIT(CommandBuffer cmd, RenderTexture moments0UAV, RenderTexture moments1UAV, RenderTexture momentsRcp, RenderTexture resultTexture)
	{
		if (!base.isActiveAndEnabled)
		{
			return;
		}
		if (this.computeBuffer_0 != null)
		{
			string name = "RenderFogMBOIT";
			cmd.BeginSample(name);
			cmd.SetComputeBufferParam(this.ScatteringMBOITFinalPassComputeShader, 0, "_Slices", this.computeBuffer_0);
			cmd.SetComputeIntParam(this.ScatteringMBOITFinalPassComputeShader, "SlicesCount", 10);
			cmd.SetComputeVectorParam(this.ScatteringMBOITFinalPassComputeShader, "_ResolutionOut", new Vector4((float)this.renderTexture_0.width, (float)this.renderTexture_0.height, 1f / (float)this.renderTexture_0.width, 1f / (float)this.renderTexture_0.height));
			cmd.SetComputeTextureParam(this.ScatteringMBOITFinalPassComputeShader, 0, "_slices2DArray", this.renderTexture_0);
			cmd.SetComputeTextureParam(this.ScatteringMBOITFinalPassComputeShader, 0, "_slicesAlpha2DArray", this.renderTexture_1);
			cmd.SetComputeTextureParam(this.ScatteringMBOITFinalPassComputeShader, 0, "Result", resultTexture);
			cmd.SetComputeTextureParam(this.ScatteringMBOITFinalPassComputeShader, 0, "transmittance_sum_rcp", momentsRcp);
			int threadGroupsX = moments0UAV.width / 8 + (((moments0UAV.width & 7) > 0) ? 1 : 0);
			int threadGroupsY = moments0UAV.height / 8 + (((moments0UAV.height & 7) > 0) ? 1 : 0);
			cmd.DispatchCompute(this.ScatteringMBOITFinalPassComputeShader, 0, threadGroupsX, threadGroupsY, 1);
			cmd.EndSample(name);
		}
		this.bool_2 = false;
	}

	// Token: 0x040002F5 RID: 757
	public const int SLICES_COUNT = 10;

	// Token: 0x040002F6 RID: 758
	public bool Lighten;

	// Token: 0x040002F7 RID: 759
	public bool FromLevelSettings = true;

	// Token: 0x040002F8 RID: 760
	public ComputeShader ScatteringSlicesComputeShader;

	// Token: 0x040002F9 RID: 761
	public ComputeShader ScatteringMBOITComputeShader;

	// Token: 0x040002FA RID: 762
	public ComputeShader ScatteringMBOITRCPComputeShader;

	// Token: 0x040002FB RID: 763
	public ComputeShader ScatteringMBOITFinalPassComputeShader;

	// Token: 0x040002FC RID: 764
	public Color ScatterColorMultiplier = new Color(1f, 1f, 1f, 0.4705f);

	// Token: 0x040002FD RID: 765
	public float ScatterGreyscale = 1f;

	// Token: 0x040002FE RID: 766
	public float ScatterDensityMultiplier = 3.49f;

	// Token: 0x040002FF RID: 767
	public float ScatterDensityPower = 2.37f;

	// Token: 0x04000300 RID: 768
	public float ScatterDensityBias = 0.59f;

	// Token: 0x04000301 RID: 769
	public float HeightFalloffFactor = 1f;

	// Token: 0x04000302 RID: 770
	public float SOFT_SCALE = 508.62f;

	// Token: 0x04000303 RID: 771
	public float SOFT_CONTRAST_POWER = 1f;

	// Token: 0x04000304 RID: 772
	public Texture2D DitheringTexture;

	// Token: 0x04000305 RID: 773
	[Range(0f, 0.2f)]
	public float GlobalDensity = 0.001f;

	// Token: 0x04000306 RID: 774
	[Range(0f, 1f)]
	public float HeightFalloff = 0.001f;

	// Token: 0x04000307 RID: 775
	[Range(0.95f, 1f)]
	public float SunrizeGlow = 0.95f;

	// Token: 0x04000308 RID: 776
	[NonSerialized]
	public bool ThermalVisionIsEnabled;

	// Token: 0x04000309 RID: 777
	public float MBOITDitherScale = 1f;

	// Token: 0x0400030A RID: 778
	private float float_0 = 0.02f;

	// Token: 0x0400030B RID: 779
	private float float_1 = 1.27f;

	// Token: 0x0400030C RID: 780
	private bool bool_2 = true;

	// Token: 0x0400030D RID: 781
	private bool bool_3 = true;

	// Token: 0x0400030E RID: 782
	public float ZeroLevel;

	// Token: 0x0400030F RID: 783
	private static readonly int int_1 = Shader.PropertyToID("_FrustumCornersWS");

	// Token: 0x04000310 RID: 784
	private static readonly int int_2 = Shader.PropertyToID("_DitheringTexture");

	// Token: 0x04000311 RID: 785
	private static readonly int int_3 = Shader.PropertyToID("_Density");

	// Token: 0x04000312 RID: 786
	private static readonly int int_4 = Shader.PropertyToID("_SunrizeGlow");

	// Token: 0x04000313 RID: 787
	private static int int_5 = Shader.PropertyToID("CameraParameters");

	// Token: 0x04000314 RID: 788
	private ComputeBuffer computeBuffer_0;

	// Token: 0x04000315 RID: 789
	private RenderTexture renderTexture_0;

	// Token: 0x04000316 RID: 790
	private RenderTexture renderTexture_1;

	// Token: 0x04000317 RID: 791
	private RenderTexture renderTexture_2;

	// Token: 0x04000318 RID: 792
	private Mesh mesh_0;

	// Token: 0x04000319 RID: 793
	private CommandBuffer commandBuffer_0;

	// Token: 0x0400031A RID: 794
	private SSAA ssaa_0;

	// Token: 0x0400031B RID: 795
	private Camera camera_0;

	// Token: 0x0400031C RID: 796
	private bool bool_4;

	// Token: 0x0400031D RID: 797
	private ComputeBuffer computeBuffer_1;

	// Token: 0x0400031E RID: 798
	private MBOIT_Scattering.Struct0[] struct0_0 = new MBOIT_Scattering.Struct0[1];

	// Token: 0x020021F1 RID: 8689
	public struct Struct0
	{
		// Token: 0x0400CF43 RID: 53059
		public float ColorMultiplierRed;

		// Token: 0x0400CF44 RID: 53060
		public float ColorMultiplierGreen;

		// Token: 0x0400CF45 RID: 53061
		public float ColorMultiplierBlue;

		// Token: 0x0400CF46 RID: 53062
		public float ScatterDensityMultiplier;

		// Token: 0x0400CF47 RID: 53063
		public float ScatterDensityPower;

		// Token: 0x0400CF48 RID: 53064
		public float ScatterDensityBias;

		// Token: 0x0400CF49 RID: 53065
		public float ScatterGreyscale;

		// Token: 0x0400CF4A RID: 53066
		public float HeightFalloffFactor;
	}
}
