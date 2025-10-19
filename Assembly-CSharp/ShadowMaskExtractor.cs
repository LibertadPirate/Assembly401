using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200092C RID: 2348
[RequireComponent(typeof(Light))]
public class ShadowMaskExtractor : MonoBehaviour
{
	// Token: 0x06004C0C RID: 19468 RVA: 0x001AA744 File Offset: 0x001A8944
	public void Awake()
	{
		this.light_0 = base.GetComponent<Light>();
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "ShadowMaskExtractor"
		};
		this.light_0.AddCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_0);
	}

	// Token: 0x06004C0D RID: 19469 RVA: 0x001AA77A File Offset: 0x001A897A
	public void OnDestroy()
	{
		this.light_0.RemoveCommandBuffer(LightEvent.AfterScreenspaceMask, this.commandBuffer_0);
	}

	// Token: 0x06004C0E RID: 19470 RVA: 0x001AA78E File Offset: 0x001A898E
	public void OnEnable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
	}

	// Token: 0x06004C0F RID: 19471 RVA: 0x001AA7B0 File Offset: 0x001A89B0
	public void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_0));
	}

	// Token: 0x06004C10 RID: 19472 RVA: 0x001AA7D2 File Offset: 0x001A89D2
	public void Update()
	{
		Shader.SetGlobalVector(this.int_1, this.light_0.transform.forward);
		Shader.SetGlobalFloat(this.int_2, this.light_0.intensity);
	}

	// Token: 0x06004C11 RID: 19473 RVA: 0x001AA80A File Offset: 0x001A8A0A
	public void method_0(Camera currentCamera)
	{
		if (ShadowMaskExtractor.smethod_0(currentCamera))
		{
			this.method_1(currentCamera);
		}
	}

	// Token: 0x06004C12 RID: 19474 RVA: 0x003AFF70 File Offset: 0x003AE170
	public static bool smethod_0(Camera currentCamera)
	{
		CameraClass instance = CameraClass.Instance;
		return currentCamera == instance.Camera || currentCamera == instance.OpticCameraManager.Camera;
	}

	// Token: 0x06004C13 RID: 19475 RVA: 0x003AFFA4 File Offset: 0x003AE1A4
	public void method_1(Camera currentCamera)
	{
		Struct160 @struct = Class679.Class679_0.method_0(currentCamera, this);
		this.commandBuffer_0.Clear();
		this.commandBuffer_0.Blit(BuiltinRenderTextureType.CurrentActive, @struct.RenderTexture_0);
		this.commandBuffer_0.SetGlobalTexture(this.int_0, @struct.RenderTexture_0);
	}

	// Token: 0x0400433C RID: 17212
	private CommandBuffer commandBuffer_0;

	// Token: 0x0400433D RID: 17213
	private readonly int int_0 = Shader.PropertyToID("_SnowShadowMask");

	// Token: 0x0400433E RID: 17214
	private readonly int int_1 = Shader.PropertyToID("_GlobalLightDir");

	// Token: 0x0400433F RID: 17215
	private readonly int int_2 = Shader.PropertyToID("_GlobalLightIntensity");

	// Token: 0x04004340 RID: 17216
	private Light light_0;
}
