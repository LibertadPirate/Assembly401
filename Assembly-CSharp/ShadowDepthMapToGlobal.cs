using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000935 RID: 2357
[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class ShadowDepthMapToGlobal : MonoBehaviour
{
	// Token: 0x06004C62 RID: 19554 RVA: 0x001AAC78 File Offset: 0x001A8E78
	public void OnEnable()
	{
		this.light_0 = base.GetComponent<Light>();
		this.method_0();
	}

	// Token: 0x06004C63 RID: 19555 RVA: 0x001AAC8C File Offset: 0x001A8E8C
	public void OnDisable()
	{
		this.light_0.RemoveCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
		this.method_1();
	}

	// Token: 0x06004C64 RID: 19556 RVA: 0x003B1A0C File Offset: 0x003AFC0C
	public void method_0()
	{
		this.commandBuffer_0 = new CommandBuffer();
		RenderTargetIdentifier value = BuiltinRenderTextureType.CurrentActive;
		this.commandBuffer_0.SetGlobalTexture(this.textureSemanticName, value);
		this.light_0.AddCommandBuffer(LightEvent.AfterShadowMap, this.commandBuffer_0);
	}

	// Token: 0x06004C65 RID: 19557 RVA: 0x001AACA6 File Offset: 0x001A8EA6
	public void method_1()
	{
		this.commandBuffer_0.Clear();
	}

	// Token: 0x040043B7 RID: 17335
	public string textureSemanticName = "_SunCascadedShadowMap";

	// Token: 0x040043B8 RID: 17336
	private RenderTexture renderTexture_0;

	// Token: 0x040043B9 RID: 17337
	private CommandBuffer commandBuffer_0;

	// Token: 0x040043BA RID: 17338
	private Light light_0;
}
