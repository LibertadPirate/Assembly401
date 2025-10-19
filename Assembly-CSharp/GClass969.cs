using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200087E RID: 2174
public class GClass969
{
	// Token: 0x17000AAC RID: 2732
	// (get) Token: 0x06004672 RID: 18034 RVA: 0x001A6866 File Offset: 0x001A4A66
	public ComputeBuffer ArgsBuffer
	{
		get
		{
			return this.ComputeBuffer_0;
		}
	}

	// Token: 0x17000AAD RID: 2733
	// (get) Token: 0x06004673 RID: 18035 RVA: 0x001A686E File Offset: 0x001A4A6E
	public Material Material
	{
		get
		{
			return this.Material_0;
		}
	}

	// Token: 0x17000AAE RID: 2734
	// (get) Token: 0x06004674 RID: 18036 RVA: 0x001A6876 File Offset: 0x001A4A76
	// (set) Token: 0x06004675 RID: 18037 RVA: 0x001A687E File Offset: 0x001A4A7E
	public CommandBuffer CommandBuffer { get; set; }

	// Token: 0x17000AAF RID: 2735
	// (get) Token: 0x06004676 RID: 18038 RVA: 0x001A6887 File Offset: 0x001A4A87
	// (set) Token: 0x06004677 RID: 18039 RVA: 0x001A688F File Offset: 0x001A4A8F
	public Bounds Bounds { get; set; }

	// Token: 0x06004678 RID: 18040 RVA: 0x00389AF8 File Offset: 0x00387CF8
	public void InitBuffers(Material material, int decalsCount, Mesh mesh)
	{
		this.Material_0 = material;
		if (decalsCount == 0)
		{
			return;
		}
		this.method_0(decalsCount, mesh);
		this.method_1(ref this.ComputeBuffer_1, 64, decalsCount);
		this.method_1(ref this.ComputeBuffer_2, 64, decalsCount);
		this.method_1(ref this.ComputeBuffer_3, 16, decalsCount);
		this.method_1(ref this.ComputeBuffer_4, 16, decalsCount);
	}

	// Token: 0x06004679 RID: 18041 RVA: 0x001A6898 File Offset: 0x001A4A98
	public void AddCommandBufferToCamera(Camera camera)
	{
		camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.CommandBuffer);
		this.HashSet_0.Add(camera);
	}

	// Token: 0x0600467A RID: 18042 RVA: 0x00389B54 File Offset: 0x00387D54
	public void EnableCommandBuffer(bool enable)
	{
		if (enable == this.Bool_0)
		{
			return;
		}
		foreach (Camera camera in this.HashSet_0)
		{
			if (enable)
			{
				camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.CommandBuffer);
			}
			else
			{
				camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.CommandBuffer);
			}
		}
		this.Bool_0 = enable;
	}

	// Token: 0x0600467B RID: 18043 RVA: 0x001A68B5 File Offset: 0x001A4AB5
	public bool IsCommandBufferEnabled()
	{
		return this.Bool_0;
	}

	// Token: 0x0600467C RID: 18044 RVA: 0x00389BD4 File Offset: 0x00387DD4
	public void method_0(int decalsCount, Mesh mesh)
	{
		this.Uint_0[0] = mesh.GetIndexCount(0);
		this.Uint_0[1] = (uint)decalsCount;
		this.Uint_0[2] = mesh.GetIndexStart(0);
		this.Uint_0[3] = mesh.GetBaseVertex(0);
		if (this.ComputeBuffer_0 == null)
		{
			this.ComputeBuffer_0 = new ComputeBuffer(1, this.Uint_0.Length * 4, ComputeBufferType.DrawIndirect);
		}
		this.ComputeBuffer_0.SetData(this.Uint_0);
	}

	// Token: 0x0600467D RID: 18045 RVA: 0x001A68BD File Offset: 0x001A4ABD
	public void method_1(ref ComputeBuffer computeBuffer, int stride, int decalsCount)
	{
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		computeBuffer = new ComputeBuffer(decalsCount, stride);
	}

	// Token: 0x0600467E RID: 18046 RVA: 0x00389C4C File Offset: 0x00387E4C
	public void UpdateBuffers(List<StaticDeferredDecal> decals, Mesh mesh, Bounds bounds)
	{
		if (decals.Count == 0)
		{
			return;
		}
		this.method_2(decals.Count, mesh);
		this.method_8();
		this.method_3(decals);
		this.method_4(decals);
		this.method_5(decals);
		this.method_6(decals);
		this.method_7(decals);
		if (this.CommandBuffer != null)
		{
			this.CommandBuffer.Dispose();
		}
		this.CommandBuffer = new CommandBuffer();
		this.CommandBuffer.name = "StaticDeferredDecalInstanceCB";
		this.Bounds = bounds;
	}

	// Token: 0x0600467F RID: 18047 RVA: 0x001A68D3 File Offset: 0x001A4AD3
	public void method_2(int decalsCount, Mesh mesh)
	{
		if (this.ComputeBuffer_0 == null)
		{
			this.method_0(decalsCount, mesh);
			return;
		}
		this.Uint_0[1] = (uint)decalsCount;
		this.ComputeBuffer_0.SetData(this.Uint_0);
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x00389CD0 File Offset: 0x00387ED0
	public void method_3(List<StaticDeferredDecal> decals)
	{
		this.ComputeBuffer_1 = new ComputeBuffer(decals.Count, 64);
		Matrix4x4[] array = new Matrix4x4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].transform.localToWorldMatrix;
		}
		this.ComputeBuffer_1.SetData(array);
		this.Material_0.SetBuffer(GClass969.Int_0, this.ComputeBuffer_1);
	}

	// Token: 0x06004681 RID: 18049 RVA: 0x00389D48 File Offset: 0x00387F48
	public void method_4(List<StaticDeferredDecal> decals)
	{
		this.ComputeBuffer_2 = new ComputeBuffer(decals.Count, 64);
		Matrix4x4[] array = new Matrix4x4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].transform.worldToLocalMatrix;
		}
		this.ComputeBuffer_2.SetData(array);
		this.Material_0.SetBuffer(GClass969.Int_1, this.ComputeBuffer_2);
	}

	// Token: 0x06004682 RID: 18050 RVA: 0x00389DC0 File Offset: 0x00387FC0
	public void method_5(List<StaticDeferredDecal> decals)
	{
		this.ComputeBuffer_3 = new ComputeBuffer(decals.Count, 16);
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].GetUVStartEnd();
		}
		this.ComputeBuffer_3.SetData(array);
		this.Material_0.SetBuffer(GClass969.Int_2, this.ComputeBuffer_3);
	}

	// Token: 0x06004683 RID: 18051 RVA: 0x00389E34 File Offset: 0x00388034
	public void method_6(List<StaticDeferredDecal> decals)
	{
		this.ComputeBuffer_4 = new ComputeBuffer(decals.Count, 16);
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].GetNormalEdgeClipAndFadeoff();
		}
		this.ComputeBuffer_4.SetData(array);
		this.Material_0.SetBuffer(GClass969.Int_3, this.ComputeBuffer_4);
	}

	// Token: 0x06004684 RID: 18052 RVA: 0x00389EA8 File Offset: 0x003880A8
	public void method_7(List<StaticDeferredDecal> decals)
	{
		this.ComputeBuffer_5 = new ComputeBuffer(decals.Count, 16);
		Vector4[] array = new Vector4[decals.Count];
		for (int i = 0; i < decals.Count; i++)
		{
			array[i] = decals[i].Tint;
		}
		this.ComputeBuffer_5.SetData(array);
		this.Material_0.SetBuffer(GClass969.Int_4, this.ComputeBuffer_5);
	}

	// Token: 0x06004685 RID: 18053 RVA: 0x001A6900 File Offset: 0x001A4B00
	public void DestroyBuffers()
	{
		this.method_9(ref this.ComputeBuffer_0);
		this.method_8();
	}

	// Token: 0x06004686 RID: 18054 RVA: 0x001A6914 File Offset: 0x001A4B14
	public void method_8()
	{
		this.method_9(ref this.ComputeBuffer_1);
		this.method_9(ref this.ComputeBuffer_2);
		this.method_9(ref this.ComputeBuffer_3);
		this.method_9(ref this.ComputeBuffer_4);
		this.method_9(ref this.ComputeBuffer_5);
	}

	// Token: 0x06004687 RID: 18055 RVA: 0x001A6952 File Offset: 0x001A4B52
	public void method_9(ref ComputeBuffer computeBuffer)
	{
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		computeBuffer = null;
	}

	// Token: 0x04003AE1 RID: 15073
	[CompilerGenerated]
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x04003AE2 RID: 15074
	[CompilerGenerated]
	[NonSerialized]
	public Bounds Bounds_0;

	// Token: 0x04003AE3 RID: 15075
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04003AE4 RID: 15076
	[NonSerialized]
	public uint[] Uint_0 = new uint[5];

	// Token: 0x04003AE5 RID: 15077
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04003AE6 RID: 15078
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_1;

	// Token: 0x04003AE7 RID: 15079
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_2;

	// Token: 0x04003AE8 RID: 15080
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_3;

	// Token: 0x04003AE9 RID: 15081
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_4;

	// Token: 0x04003AEA RID: 15082
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_5;

	// Token: 0x04003AEB RID: 15083
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x04003AEC RID: 15084
	[NonSerialized]
	public HashSet<Camera> HashSet_0 = new HashSet<Camera>();

	// Token: 0x04003AED RID: 15085
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("localToWorldMatrixBuffer");

	// Token: 0x04003AEE RID: 15086
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("worldToLocalMatrixBuffer");

	// Token: 0x04003AEF RID: 15087
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("uvStartEndBuffer");

	// Token: 0x04003AF0 RID: 15088
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("normalEdgeClipAndFadeoffBuffer");

	// Token: 0x04003AF1 RID: 15089
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("tintBuffer");
}
