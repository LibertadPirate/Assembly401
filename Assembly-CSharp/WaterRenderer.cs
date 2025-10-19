using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000912 RID: 2322
[ExecuteAlways]
[GAttribute8(19000)]
public class WaterRenderer : MonoBehaviour
{
	// Token: 0x06004B24 RID: 19236 RVA: 0x003AD404 File Offset: 0x003AB604
	public void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		WaterForSSR.OnAdd += this.method_1;
		WaterForSSR.OnRemove += this.method_3;
		this.method_0();
	}

	// Token: 0x06004B25 RID: 19237 RVA: 0x003AD45C File Offset: 0x003AB65C
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_2));
		WaterForSSR.OnAdd -= this.method_1;
		WaterForSSR.OnRemove -= this.method_3;
	}

	// Token: 0x06004B26 RID: 19238 RVA: 0x003AD4AC File Offset: 0x003AB6AC
	public void method_0()
	{
		foreach (WaterForSSR waterForSSR in GClass870.FindUnityObjectsOfType<WaterForSSR>())
		{
			if (waterForSSR.enabled && waterForSSR.gameObject.activeSelf)
			{
				this.method_1(waterForSSR);
			}
		}
	}

	// Token: 0x06004B27 RID: 19239 RVA: 0x003AD4F0 File Offset: 0x003AB6F0
	public void method_1(WaterForSSR water)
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

	// Token: 0x06004B28 RID: 19240 RVA: 0x003AD594 File Offset: 0x003AB794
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

	// Token: 0x06004B29 RID: 19241 RVA: 0x001A9B85 File Offset: 0x001A7D85
	public void method_3(WaterForSSR water)
	{
		if (this.list_0.Contains(water))
		{
			this.list_0.Remove(water);
		}
	}

	// Token: 0x04004202 RID: 16898
	private readonly GClass1001 gclass1001_0 = new GClass1001("Draw Water", CameraEvent.BeforeReflections);

	// Token: 0x04004203 RID: 16899
	private List<WaterForSSR> list_0 = new List<WaterForSSR>();
}
