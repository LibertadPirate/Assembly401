using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020009A9 RID: 2473
public class GClass1025
{
	// Token: 0x17000BD2 RID: 3026
	// (get) Token: 0x06005113 RID: 20755 RVA: 0x001AE0C1 File Offset: 0x001AC2C1
	public CommandBuffer CommandBuffer_0 { get; }

	// Token: 0x17000BD3 RID: 3027
	// (get) Token: 0x06005114 RID: 20756 RVA: 0x001AE0C9 File Offset: 0x001AC2C9
	public Camera Camera { get; }

	// Token: 0x06005115 RID: 20757 RVA: 0x003CAA2C File Offset: 0x003C8C2C
	public GClass1025(Camera camera)
	{
		this.Camera = camera;
		this.CommandBuffer_0 = new CommandBuffer();
		this.CommandBuffer_0.name = "FlareRenderer-" + this.Camera.name;
		this.Camera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.CommandBuffer_0);
	}

	// Token: 0x06005116 RID: 20758 RVA: 0x001AE0D1 File Offset: 0x001AC2D1
	public void ApplyRenderCommands(GClass1027 batch)
	{
		batch.ApplyRenderCommands(this.CommandBuffer_0);
	}

	// Token: 0x06005117 RID: 20759 RVA: 0x001AE0DF File Offset: 0x001AC2DF
	public void Dispose()
	{
		if (this.Camera)
		{
			this.Camera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.CommandBuffer_0);
		}
		this.CommandBuffer_0.Release();
	}

	// Token: 0x06005118 RID: 20760 RVA: 0x001AE10C File Offset: 0x001AC30C
	public override int GetHashCode()
	{
		return this.Camera.GetHashCode();
	}

	// Token: 0x06005119 RID: 20761 RVA: 0x001AE119 File Offset: 0x001AC319
	public virtual void StartRendering()
	{
		this.CommandBuffer_0.Clear();
	}

	// Token: 0x040047B0 RID: 18352
	[NonSerialized]
	public const CameraEvent CameraEvent_0 = CameraEvent.AfterForwardAlpha;

	// Token: 0x040047B1 RID: 18353
	[CompilerGenerated]
	[NonSerialized]
	public CommandBuffer CommandBuffer_0_1;

	// Token: 0x040047B2 RID: 18354
	[CompilerGenerated]
	[NonSerialized]
	public Camera Camera_0;
}
