using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000930 RID: 2352
[ExecuteInEditMode]
public class WetRenderer : OnRenderObjectConnector
{
	// Token: 0x17000B2E RID: 2862
	// (get) Token: 0x06004C36 RID: 19510 RVA: 0x001AA9D3 File Offset: 0x001A8BD3
	// (set) Token: 0x06004C37 RID: 19511 RVA: 0x001AA9DA File Offset: 0x001A8BDA
	public static bool WetOffMaskUsed { get; set; }

	// Token: 0x06004C38 RID: 19512 RVA: 0x001AA9E2 File Offset: 0x001A8BE2
	public void OnValidate()
	{
		this.method_1();
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x001AA9EA File Offset: 0x001A8BEA
	public override void Start()
	{
		this.method_0();
		this.method_1();
		base.Start();
	}

	// Token: 0x06004C3A RID: 19514 RVA: 0x001AA9FE File Offset: 0x001A8BFE
	public void method_0()
	{
		this.mesh_0 = WetRenderer.smethod_0();
		this.gclass1001_0.DestroyBuffers();
	}

	// Token: 0x06004C3B RID: 19515 RVA: 0x003B1090 File Offset: 0x003AF290
	public void method_1()
	{
		Shader.SetGlobalFloat(WetRenderer.int_1, this.Intensity);
		Shader.SetGlobalColor(WetRenderer.int_2, this.DiffuseColor);
		Shader.SetGlobalColor(WetRenderer.int_3, this.SpecColor);
		Shader.SetGlobalFloat(WetRenderer.int_4, this.WetBias);
	}

	// Token: 0x06004C3C RID: 19516 RVA: 0x001AAA16 File Offset: 0x001A8C16
	public void Update()
	{
		Shader.SetGlobalFloat(WetRenderer.int_1, this.Intensity);
	}

	// Token: 0x06004C3D RID: 19517 RVA: 0x003B10E0 File Offset: 0x003AF2E0
	public override void ManualOnRenderObject(Camera currentCamera)
	{
		base.ManualOnRenderObject(currentCamera);
		if (currentCamera != CameraClass.Instance.Camera && currentCamera != CameraClass.Instance.OpticCameraManager.Camera)
		{
			return;
		}
		CommandBuffer commandBuffer;
		if (!this.gclass1001_0.OnRenderObject(out commandBuffer))
		{
			return;
		}
		commandBuffer.SetRenderTarget(this.renderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
		if (WetRenderer.WetOffMaskUsed)
		{
			commandBuffer.EnableShaderKeyword("WET_OFF_MASK");
			commandBuffer.SetGlobalTexture(WetRenderer.int_0, WetRenderer.int_0);
		}
		if (this.mesh_0 == null)
		{
			this.mesh_0 = WetRenderer.smethod_0();
		}
		commandBuffer.DrawMesh(this.mesh_0, Matrix4x4.identity, this.method_2());
		if (WetRenderer.WetOffMaskUsed)
		{
			commandBuffer.ReleaseTemporaryRT(WetRenderer.int_0);
		}
	}

	// Token: 0x06004C3E RID: 19518 RVA: 0x003B11AC File Offset: 0x003AF3AC
	public void SetDebugRain(bool debug)
	{
		Color blue = Color.blue;
		Shader.SetGlobalColor(WetRenderer.int_2, blue);
		if (!debug)
		{
			this.method_1();
		}
	}

	// Token: 0x06004C3F RID: 19519 RVA: 0x001AAA28 File Offset: 0x001A8C28
	public Material method_2()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		this.material_0 = new Material(this.WetShader);
		return this.material_0;
	}

	// Token: 0x06004C40 RID: 19520 RVA: 0x003B11D4 File Offset: 0x003AF3D4
	public static Mesh smethod_0()
	{
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-1f, -1f, -0.1f),
			new Vector3(-1f, 1f, -0.1f),
			new Vector3(1f, 1f, -0.1f),
			new Vector3(1f, -1f, -0.1f)
		};
		int[] triangles = new int[]
		{
			0,
			2,
			1,
			0,
			3,
			2
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(3f, 0f),
			new Vector2(2f, 0f),
			new Vector2(1f, 0f)
		};
		Mesh mesh = new Mesh();
		mesh.name = "WetRenderer CreateQuad";
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 2.1474836E+09f);
		mesh.bounds = bounds;
		return mesh;
	}

	// Token: 0x06004C41 RID: 19521 RVA: 0x001AAA56 File Offset: 0x001A8C56
	public override void OnDestroy()
	{
		base.OnDestroy();
		UnityEngine.Object.DestroyImmediate(this.mesh_0);
	}

	// Token: 0x04004390 RID: 17296
	public Shader WetShader;

	// Token: 0x04004391 RID: 17297
	[Range(0f, 1f)]
	public float Intensity;

	// Token: 0x04004392 RID: 17298
	public Color DiffuseColor;

	// Token: 0x04004393 RID: 17299
	public Color SpecColor;

	// Token: 0x04004394 RID: 17300
	public float WetBias = 0.0016f;

	// Token: 0x04004395 RID: 17301
	[CompilerGenerated]
	private static bool bool_0;

	// Token: 0x04004396 RID: 17302
	private static readonly int int_0 = SnowWetRenderer._wetOffMask;

	// Token: 0x04004397 RID: 17303
	private static readonly int int_1 = Shader.PropertyToID("_SurfaceWetIntensity");

	// Token: 0x04004398 RID: 17304
	private static readonly int int_2 = Shader.PropertyToID("_SurfaceWetDiffuseColor");

	// Token: 0x04004399 RID: 17305
	private static readonly int int_3 = Shader.PropertyToID("_SurfaceWetSpecColor");

	// Token: 0x0400439A RID: 17306
	private static readonly int int_4 = Shader.PropertyToID("_SurfaceWetBias");

	// Token: 0x0400439B RID: 17307
	private Material material_0;

	// Token: 0x0400439C RID: 17308
	private Mesh mesh_0;

	// Token: 0x0400439D RID: 17309
	private readonly RenderTargetIdentifier[] renderTargetIdentifier_0 = new RenderTargetIdentifier[]
	{
		BuiltinRenderTextureType.GBuffer0,
		BuiltinRenderTextureType.GBuffer1
	};

	// Token: 0x0400439E RID: 17310
	private readonly GClass1001 gclass1001_0 = new GClass1001("Wetting", CameraEvent.BeforeReflections);
}
