using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using MultiFlare;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020009AD RID: 2477
public class GClass1027 : GInterface58
{
	// Token: 0x17000BD4 RID: 3028
	// (get) Token: 0x0600511C RID: 20764 RVA: 0x001AE15D File Offset: 0x001AC35D
	public virtual bool IsInstant
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000BD5 RID: 3029
	// (get) Token: 0x0600511D RID: 20765 RVA: 0x001AE160 File Offset: 0x001AC360
	public Material Material { get; }

	// Token: 0x17000BD6 RID: 3030
	// (get) Token: 0x0600511E RID: 20766 RVA: 0x001AE168 File Offset: 0x001AC368
	public int Length
	{
		get
		{
			return this.NativeList_0.Length;
		}
	}

	// Token: 0x17000BD7 RID: 3031
	// (get) Token: 0x0600511F RID: 20767 RVA: 0x001AE175 File Offset: 0x001AC375
	public int Capacity
	{
		get
		{
			return this.NativeList_0.Capacity;
		}
	}

	// Token: 0x06005120 RID: 20768 RVA: 0x003CAB0C File Offset: 0x003C8D0C
	public GClass1027(ProFlareAtlas atlas, BatchSettings settings, GClass1030 lightStorage)
	{
		this.ProFlareAtlas_0 = atlas;
		this.BatchSettings_0 = settings;
		this.Gclass1030_0 = lightStorage;
		this.Material = UnityEngine.Object.Instantiate<Material>(settings.Material);
		this.NativeList_0 = new NativeList<GStruct74>(settings.Capacity, Allocator.Persistent);
		this.NativeList_1 = new NativeList<GStruct75>(this.NativeList_0.Capacity, Allocator.Persistent);
		this.GraphicsBuffer_0 = new GraphicsBuffer(GraphicsBuffer.Target.Structured, this.NativeList_0.Capacity, Marshal.SizeOf<GStruct75>());
		this.Material.SetBuffer(GClass1027.Int_1, this.GraphicsBuffer_0);
	}

	// Token: 0x06005121 RID: 20769 RVA: 0x003CABAC File Offset: 0x003C8DAC
	public void Dispose()
	{
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(this.Material);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(this.Material);
		}
		this.NativeList_1.Dispose();
		this.GraphicsBuffer_0.Dispose();
		this.NativeList_0.Dispose();
	}

	// Token: 0x06005122 RID: 20770 RVA: 0x001AE182 File Offset: 0x001AC382
	public void Schedule(JobHandle dependsOn)
	{
		this.NativeList_1.Clear();
		this.JobHandle_0 = this.ScheduleInternal(dependsOn, this.NativeList_0, this.NativeList_1);
	}

	// Token: 0x06005123 RID: 20771 RVA: 0x001AE1A8 File Offset: 0x001AC3A8
	public void Complete()
	{
		this.JobHandle_0.Complete();
		this.GraphicsBuffer_0.SetData<GStruct75>(this.NativeList_1.AsArray(), 0, 0, this.NativeList_1.Length);
	}

	// Token: 0x06005124 RID: 20772 RVA: 0x001AE1D8 File Offset: 0x001AC3D8
	public void ApplyRenderCommands(CommandBuffer commandBuffer)
	{
		commandBuffer.DrawProcedural(Matrix4x4.identity, this.Material, 0, MeshTopology.Points, this.NativeList_1.Length);
	}

	// Token: 0x06005125 RID: 20773 RVA: 0x003CABFC File Offset: 0x003C8DFC
	public void Add(int lightIndex, MultiFlare.Flare flare)
	{
		if (this.NativeList_0.Length >= this.NativeList_0.Capacity)
		{
			this.method_1();
			this.method_0();
		}
		Rect uvRectByIndex = this.ProFlareAtlas_0.GetUvRectByIndex(flare.TexId);
		GStruct74 gstruct = new GStruct74(flare, lightIndex, uvRectByIndex);
		this.NativeList_0.Add(gstruct);
	}

	// Token: 0x06005126 RID: 20774 RVA: 0x003CAC58 File Offset: 0x003C8E58
	public void Remove(int removedLightIndex, int replacedLightIndex)
	{
		for (int i = this.NativeList_0.Length - 1; i >= 0; i--)
		{
			if (this.NativeList_0[i].LightIndex == removedLightIndex)
			{
				this.NativeList_0.RemoveAt(i);
			}
			else
			{
				ref GStruct74 ptr = ref this.NativeList_0.ElementAt(i);
				if (ptr.LightIndex == replacedLightIndex)
				{
					ptr.LightIndex = removedLightIndex;
				}
			}
		}
	}

	// Token: 0x06005127 RID: 20775 RVA: 0x001AE1F8 File Offset: 0x001AC3F8
	public virtual JobHandle ScheduleInternal(JobHandle dependsOn, NativeList<GStruct74> flares, NativeList<GStruct75> gpuData)
	{
		return new GStruct79(this.Gclass1030_0, flares, this.BatchSettings_0, gpuData).Schedule(flares.Length, 100, dependsOn);
	}

	// Token: 0x06005128 RID: 20776 RVA: 0x003CACBC File Offset: 0x003C8EBC
	public void method_0()
	{
		int num = this.NativeList_0.Capacity * 2;
		this.GraphicsBuffer_0.Dispose();
		this.GraphicsBuffer_0 = new GraphicsBuffer(GraphicsBuffer.Target.Structured, num, Marshal.SizeOf<GStruct75>());
		this.NativeList_1.Dispose();
		this.NativeList_1 = new NativeList<GStruct75>(num, Allocator.Persistent);
		this.Material.SetBuffer(GClass1027.Int_1, this.GraphicsBuffer_0);
	}

	// Token: 0x06005129 RID: 20777 RVA: 0x001AE21C File Offset: 0x001AC41C
	public void method_1()
	{
		Debug.LogWarning(string.Format("Flare capacity dynamically increased. NewValue: {0}. Fix settings. Material: {1}", this.NativeList_0.Capacity * 2, this.Material.name));
	}

	// Token: 0x040047CA RID: 18378
	[NonSerialized]
	public const int Int_0 = 100;

	// Token: 0x040047CB RID: 18379
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_FlareBuffer");

	// Token: 0x040047CC RID: 18380
	[NonSerialized]
	public ProFlareAtlas ProFlareAtlas_0;

	// Token: 0x040047CD RID: 18381
	[NonSerialized]
	public BatchSettings BatchSettings_0;

	// Token: 0x040047CE RID: 18382
	[NonSerialized]
	public GClass1030 Gclass1030_0;

	// Token: 0x040047CF RID: 18383
	[NonSerialized]
	public GraphicsBuffer GraphicsBuffer_0;

	// Token: 0x040047D0 RID: 18384
	[NonSerialized]
	public NativeList<GStruct74> NativeList_0;

	// Token: 0x040047D1 RID: 18385
	[NonSerialized]
	public NativeList<GStruct75> NativeList_1;

	// Token: 0x040047D2 RID: 18386
	[NonSerialized]
	public JobHandle JobHandle_0;

	// Token: 0x040047D3 RID: 18387
	[CompilerGenerated]
	[NonSerialized]
	public Material Material_0;
}
