using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008B4 RID: 2228
[ExecuteInEditMode]
public class LightManager : OnRenderObjectConnector
{
	// Token: 0x0600488F RID: 18575 RVA: 0x0039A6E8 File Offset: 0x003988E8
	public override void ManualOnRenderObject(Camera currentCamera)
	{
		base.ManualOnRenderObject(currentCamera);
		CommandBuffer commandBuffer = this.gclass1001_0.OnRenderObject();
		if (commandBuffer == null)
		{
			return;
		}
		commandBuffer.Clear();
		Plane[] frustrumPlanes = GClass823.CalculateFrustumPlanesNonAlloc(currentCamera);
		foreach (GInterface51 ginterface in LightManager.hashSet_0)
		{
			ginterface.Draw(commandBuffer, frustrumPlanes, currentCamera);
		}
	}

	// Token: 0x06004890 RID: 18576 RVA: 0x001A81AB File Offset: 0x001A63AB
	public static void Add(GInterface51 renderer)
	{
		LightManager.hashSet_0.Add(renderer);
	}

	// Token: 0x06004891 RID: 18577 RVA: 0x001A81B9 File Offset: 0x001A63B9
	public static void Remove(GInterface51 renderer)
	{
		LightManager.hashSet_0.Remove(renderer);
	}

	// Token: 0x04003E0C RID: 15884
	private static readonly HashSet<GInterface51> hashSet_0 = new HashSet<GInterface51>();

	// Token: 0x04003E0D RID: 15885
	private readonly GClass1001 gclass1001_0 = new GClass1001("Deferred custom lights", CameraEvent.AfterLighting);
}
