using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200086C RID: 2156
[ExecuteInEditMode]
public class BlurTextureCommandBuffer : MonoBehaviour
{
	// Token: 0x060045BB RID: 17851 RVA: 0x001A60CB File Offset: 0x001A42CB
	public void method_0()
	{
		if (this.camera_0 != null && this.commandBuffer_0 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.AfterImageEffectsOpaque, this.commandBuffer_0);
		}
		UnityEngine.Object.DestroyImmediate(this.material_0);
	}

	// Token: 0x060045BC RID: 17852 RVA: 0x001A6101 File Offset: 0x001A4301
	public void OnEnable()
	{
		this.method_0();
	}

	// Token: 0x060045BD RID: 17853 RVA: 0x001A6109 File Offset: 0x001A4309
	public void OnDisable()
	{
		this.method_0();
	}

	// Token: 0x060045BE RID: 17854 RVA: 0x00385D58 File Offset: 0x00383F58
	public void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		this.camera_0 = Camera.current;
		if (!this.camera_0)
		{
			return;
		}
		this.method_0();
		if (!this.material_0)
		{
			this.material_0 = new Material(this.BlurShader);
			this.material_0.hideFlags = HideFlags.HideAndDontSave;
		}
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "Grab screen and blur";
		int nameID = Shader.PropertyToID("_ScreenCopyTexture");
		this.commandBuffer_0.GetTemporaryRT(nameID, -1, -1, 0, FilterMode.Bilinear);
		this.commandBuffer_0.Blit(BuiltinRenderTextureType.CurrentActive, nameID);
		int nameID2 = Shader.PropertyToID("_Temp1");
		int nameID3 = Shader.PropertyToID("_Temp2");
		this.commandBuffer_0.GetTemporaryRT(nameID2, -2, -2, 0, FilterMode.Bilinear);
		this.commandBuffer_0.GetTemporaryRT(nameID3, -2, -2, 0, FilterMode.Bilinear);
		this.commandBuffer_0.Blit(nameID, nameID2);
		this.commandBuffer_0.ReleaseTemporaryRT(nameID);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(2f / (float)Screen.width, 0f, 0f, 0f));
		this.commandBuffer_0.Blit(nameID2, nameID3, this.material_0);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(0f, 2f / (float)Screen.height, 0f, 0f));
		this.commandBuffer_0.Blit(nameID3, nameID2, this.material_0);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(4f / (float)Screen.width, 0f, 0f, 0f));
		this.commandBuffer_0.Blit(nameID2, nameID3, this.material_0);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(0f, 4f / (float)Screen.height, 0f, 0f));
		this.commandBuffer_0.Blit(nameID3, nameID2, this.material_0);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(8f / (float)Screen.width, 0f, 0f, 0f));
		this.commandBuffer_0.Blit(nameID2, nameID3, this.material_0);
		this.commandBuffer_0.SetGlobalVector("offsets", new Vector4(0f, 8f / (float)Screen.height, 0f, 0f));
		this.commandBuffer_0.Blit(nameID3, nameID2, this.material_0);
		this.commandBuffer_0.SetGlobalTexture("_GrabBlurTexture", nameID2);
		this.camera_0.AddCommandBuffer(CameraEvent.AfterImageEffectsOpaque, this.commandBuffer_0);
		Graphics.Blit(src, dest);
	}

	// Token: 0x04003A31 RID: 14897
	public Shader BlurShader;

	// Token: 0x04003A32 RID: 14898
	private Material material_0;

	// Token: 0x04003A33 RID: 14899
	private Camera camera_0;

	// Token: 0x04003A34 RID: 14900
	private CommandBuffer commandBuffer_0;
}
