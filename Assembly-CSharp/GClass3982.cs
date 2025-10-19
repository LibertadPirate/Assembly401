using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02002104 RID: 8452
public class GClass3982
{
	// Token: 0x0601084F RID: 67663 RVA: 0x0022BF92 File Offset: 0x0022A192
	public GClass3982()
	{
		this.Int_5 = 10000;
		this.List_0 = new List<GClass3982.Struct1283>(this.Int_5);
	}

	// Token: 0x06010850 RID: 67664 RVA: 0x0062FDB4 File Offset: 0x0062DFB4
	public void Initialize(Material material, GInterface512 settings, Gradient gradient)
	{
		this.CommandBuffer_0 = new CommandBuffer();
		this.CommandBuffer_0.name = "Particle Renderer";
		this.ComputeBuffer_0 = new ComputeBuffer(this.Int_5, Marshal.SizeOf<GClass3982.Struct1283>(), ComputeBufferType.Structured);
		this.Ssaa_0 = CameraClass.Instance.SSAA;
		this.Gradient_0 = gradient;
		this.Material_0 = UnityEngine.Object.Instantiate<Material>(material);
		this.Material_0.SetBuffer(GClass3982.Int_0, this.ComputeBuffer_0);
		this.Float_4 = settings.ParticleSize;
		this.Float_5 = settings.Duration;
		this.Material_0.SetFloat(GClass3982.Int_1, 0f);
		this.Material_0.SetFloat(GClass3982.Int_2, 1f);
		this.method_3(true);
	}

	// Token: 0x06010851 RID: 67665 RVA: 0x0022BFB6 File Offset: 0x0022A1B6
	public void Dispose()
	{
		this.method_3(false);
		ComputeBuffer computeBuffer_ = this.ComputeBuffer_0;
		if (computeBuffer_ != null)
		{
			computeBuffer_.Release();
		}
		CommandBuffer commandBuffer_ = this.CommandBuffer_0;
		if (commandBuffer_ != null)
		{
			commandBuffer_.Release();
		}
		UnityEngine.Object.Destroy(this.Material_0);
	}

	// Token: 0x06010852 RID: 67666 RVA: 0x0062FE78 File Offset: 0x0062E078
	public void DrawEdge(IEnumerable<GStruct455> edge)
	{
		this.List_0.Clear();
		foreach (GStruct455 gstruct in edge)
		{
			if (this.List_0.Count >= this.Int_5)
			{
				break;
			}
			GClass3982.Struct1283 item = new GClass3982.Struct1283
			{
				WorldPos = gstruct.WorldPosition,
				Size = this.Float_4,
				LifeTime = 0.7f
			};
			this.List_0.Add(item);
		}
		this.method_2();
	}

	// Token: 0x06010853 RID: 67667 RVA: 0x0022BFEC File Offset: 0x0022A1EC
	public IEnumerator Execute(IEnumerable<GStruct455> edge, IEnumerable<GStruct455> randomGrid, Vector3 center)
	{
		GClass3982.Class3537 @class = new GClass3982.Class3537(0);
		@class.gclass3982_0 = this;
		@class.edge = edge;
		@class.randomGrid = randomGrid;
		@class.center = center;
		return @class;
	}

	// Token: 0x06010854 RID: 67668 RVA: 0x0022C010 File Offset: 0x0022A210
	public IEnumerator method_0()
	{
		GClass3982.Class3538 @class = new GClass3982.Class3538(0);
		@class.gclass3982_0 = this;
		return @class;
	}

	// Token: 0x06010855 RID: 67669 RVA: 0x0062FF24 File Offset: 0x0062E124
	public void method_1(IEnumerable<GStruct455> edge, IEnumerable<GStruct455> randomGrid)
	{
		this.List_0.Clear();
		int num = 0;
		foreach (GStruct455 gstruct in edge)
		{
			if (num >= this.Int_5)
			{
				break;
			}
			GClass3982.Struct1283 item = new GClass3982.Struct1283
			{
				WorldPos = gstruct.WorldPosition,
				Size = this.Float_4,
				LifeTime = 0.7f
			};
			this.List_0.Add(item);
		}
		num = 0;
		foreach (GStruct455 gstruct2 in randomGrid)
		{
			if ((float)num >= 100f && this.List_0.Count >= this.Int_5)
			{
				break;
			}
			GClass3982.Struct1283 item2 = new GClass3982.Struct1283
			{
				WorldPos = gstruct2.WorldPosition,
				Size = this.Float_4 * 3f,
				LifeTime = this.Float_5
			};
			this.List_0.Add(item2);
		}
	}

	// Token: 0x06010856 RID: 67670 RVA: 0x00630060 File Offset: 0x0062E260
	public void method_2()
	{
		this.CommandBuffer_0.Clear();
		this.CommandBuffer_0.SetRenderTarget(this.Ssaa_0.GetRTIdentifier());
		this.CommandBuffer_0.SetBufferData<GClass3982.Struct1283>(this.ComputeBuffer_0, this.List_0);
		this.CommandBuffer_0.DrawProcedural(Matrix4x4.identity, this.Material_0, 0, MeshTopology.Points, this.List_0.Count);
	}

	// Token: 0x06010857 RID: 67671 RVA: 0x006300C8 File Offset: 0x0062E2C8
	public void method_3(bool value)
	{
		this.method_6(CameraClass.Instance.Camera, value);
		Camera camera = CameraClass.Instance.OpticCameraManager.Camera;
		if (camera && camera.enabled)
		{
			this.method_6(camera, value);
		}
		if (value)
		{
			CameraClass.Instance.OpticCameraManager.OnOpticEnabled += this.method_4;
			CameraClass.Instance.OpticCameraManager.OnOpticDisabled += this.method_5;
			return;
		}
		CameraClass.Instance.OpticCameraManager.OnOpticEnabled -= this.method_4;
		CameraClass.Instance.OpticCameraManager.OnOpticDisabled -= this.method_5;
	}

	// Token: 0x06010858 RID: 67672 RVA: 0x0022C01F File Offset: 0x0022A21F
	public void method_4()
	{
		this.method_6(CameraClass.Instance.OpticCameraManager.Camera, true);
	}

	// Token: 0x06010859 RID: 67673 RVA: 0x0022C037 File Offset: 0x0022A237
	public void method_5()
	{
		this.method_6(CameraClass.Instance.OpticCameraManager.Camera, false);
	}

	// Token: 0x0601085A RID: 67674 RVA: 0x0022C04F File Offset: 0x0022A24F
	public void method_6(Camera camera, bool add)
	{
		if (!camera)
		{
			return;
		}
		if (add)
		{
			camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.CommandBuffer_0);
			return;
		}
		if (this.CommandBuffer_0 == null)
		{
			return;
		}
		camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.CommandBuffer_0);
	}

	// Token: 0x0400CB73 RID: 52083
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_ParticleBuffer");

	// Token: 0x0400CB74 RID: 52084
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_Blend");

	// Token: 0x0400CB75 RID: 52085
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_ColorIntensity");

	// Token: 0x0400CB76 RID: 52086
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_Indoor");

	// Token: 0x0400CB77 RID: 52087
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_ThermalVisionColor");

	// Token: 0x0400CB78 RID: 52088
	[NonSerialized]
	public const float Float_0 = 0.55f;

	// Token: 0x0400CB79 RID: 52089
	[NonSerialized]
	public const float Float_1 = 0.7f;

	// Token: 0x0400CB7A RID: 52090
	[NonSerialized]
	public const float Float_2 = 3f;

	// Token: 0x0400CB7B RID: 52091
	[NonSerialized]
	public const float Float_3 = 100f;

	// Token: 0x0400CB7C RID: 52092
	[NonSerialized]
	public const CameraEvent CameraEvent_0 = CameraEvent.AfterForwardAlpha;

	// Token: 0x0400CB7D RID: 52093
	[NonSerialized]
	public List<GClass3982.Struct1283> List_0;

	// Token: 0x0400CB7E RID: 52094
	[NonSerialized]
	public int Int_5;

	// Token: 0x0400CB7F RID: 52095
	[NonSerialized]
	public Gradient Gradient_0;

	// Token: 0x0400CB80 RID: 52096
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x0400CB81 RID: 52097
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x0400CB82 RID: 52098
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400CB83 RID: 52099
	[NonSerialized]
	public SSAA Ssaa_0;

	// Token: 0x0400CB84 RID: 52100
	[NonSerialized]
	public float Float_4;

	// Token: 0x0400CB85 RID: 52101
	[NonSerialized]
	public float Float_5;

	// Token: 0x0200387A RID: 14458
	public struct Struct1283
	{
		// Token: 0x0401244C RID: 74828
		[UsedImplicitly]
		public float3 WorldPos;

		// Token: 0x0401244D RID: 74829
		[UsedImplicitly]
		public float Size;

		// Token: 0x0401244E RID: 74830
		[UsedImplicitly]
		public float LifeTime;
	}
}
