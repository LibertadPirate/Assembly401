using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200154B RID: 5451
public abstract class Class2097
{
	// Token: 0x17001A46 RID: 6726
	// (get) Token: 0x0600AD00 RID: 44288 RVA: 0x001EAEB0 File Offset: 0x001E90B0
	public static CameraEvent CameraEvent_0
	{
		get
		{
			return CameraEvent.AfterGBuffer;
		}
	}

	// Token: 0x0600AD01 RID: 44289 RVA: 0x005059FC File Offset: 0x00503BFC
	public Class2097(Camera camera)
	{
		this.Camera = camera;
		this.CommandBuffer_0 = new CommandBuffer
		{
			name = "Impostors (" + camera.name + ")"
		};
		this.Camera.AddCommandBuffer(Class2097.CameraEvent_0, this.CommandBuffer_0);
	}

	// Token: 0x0600AD02 RID: 44290 RVA: 0x001EAEB3 File Offset: 0x001E90B3
	public virtual void Dispose()
	{
		if (this.Camera != null)
		{
			this.Camera.RemoveCommandBuffer(Class2097.CameraEvent_0, this.CommandBuffer_0);
			this.Camera = null;
		}
		Class494.smethod_2(ref this.CommandBuffer_0);
	}

	// Token: 0x17001A47 RID: 6727
	// (get) Token: 0x0600AD03 RID: 44291 RVA: 0x001EAEEB File Offset: 0x001E90EB
	// (set) Token: 0x0600AD04 RID: 44292 RVA: 0x001EAEF3 File Offset: 0x001E90F3
	public Camera Camera { get; set; }

	// Token: 0x17001A48 RID: 6728
	// (get) Token: 0x0600AD05 RID: 44293 RVA: 0x001EAEFC File Offset: 0x001E90FC
	public CommandBuffer CameraCommandBuffer
	{
		get
		{
			return this.CommandBuffer_0;
		}
	}

	// Token: 0x04008B66 RID: 35686
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x04008B67 RID: 35687
	[CompilerGenerated]
	[NonSerialized]
	public Camera Camera_0;
}
