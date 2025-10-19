using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000913 RID: 2323
[ExecuteAlways]
[GAttribute8(19000)]
public class WaterRendererv2 : MonoBehaviour
{
	// Token: 0x06004B2B RID: 19243 RVA: 0x003AD620 File Offset: 0x003AB820
	public void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		WaterForSSRv2.OnAdd += this.method_1;
		WaterForSSRv2.OnRemove += this.method_3;
		this.method_0();
	}

	// Token: 0x06004B2C RID: 19244 RVA: 0x003AD678 File Offset: 0x003AB878
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		WaterForSSRv2.OnAdd -= this.method_1;
		WaterForSSRv2.OnRemove -= this.method_3;
	}

	// Token: 0x06004B2D RID: 19245 RVA: 0x003AD6C8 File Offset: 0x003AB8C8
	public void method_0()
	{
		foreach (WaterForSSRv2 waterForSSRv in GClass870.FindUnityObjectsOfType<WaterForSSRv2>())
		{
			if (waterForSSRv.enabled && waterForSSRv.gameObject.activeSelf)
			{
				this.method_1(waterForSSRv);
			}
		}
	}

	// Token: 0x06004B2E RID: 19246 RVA: 0x003AD70C File Offset: 0x003AB90C
	public void method_1(WaterForSSRv2 water)
	{
		if (!this.list_0.Contains(water))
		{
			this.list_0.Add(water);
		}
		foreach (KeyValuePair<Camera, CommandBuffer> keyValuePair in this.gclass1001_0.Cameras)
		{
			if (keyValuePair.Key != null && water.IsCorrectLayer(keyValuePair.Key.cullingMask))
			{
				water.InitBuffer(keyValuePair.Value, keyValuePair.Key);
			}
		}
	}

	// Token: 0x06004B2F RID: 19247 RVA: 0x003AD7B0 File Offset: 0x003AB9B0
	public void method_2(Camera currentCamera)
	{
		if (!currentCamera.CompareTag("MainCamera") && !currentCamera.CompareTag("OpticCamera") && Application.isPlaying)
		{
			return;
		}
		CommandBuffer commandBuffer;
		if (this.gclass1001_0.UpdateOnPreCullRender(out commandBuffer))
		{
			commandBuffer.Clear();
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_0[i].IsCorrectLayer(currentCamera.cullingMask))
				{
					this.list_0[i].InitBuffer(commandBuffer, currentCamera);
				}
			}
		}
	}

	// Token: 0x06004B30 RID: 19248 RVA: 0x001A9BC7 File Offset: 0x001A7DC7
	public void method_3(WaterForSSRv2 water)
	{
		if (this.list_0.Contains(water))
		{
			this.list_0.Remove(water);
		}
	}

	// Token: 0x04004204 RID: 16900
	private readonly GClass1001 gclass1001_0 = new GClass1001("Draw Water v2", CameraEvent.BeforeReflections);

	// Token: 0x04004205 RID: 16901
	private List<WaterForSSRv2> list_0 = new List<WaterForSSRv2>();
}
