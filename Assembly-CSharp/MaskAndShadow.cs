using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008B5 RID: 2229
public class MaskAndShadow : MonoBehaviour
{
	// Token: 0x06004894 RID: 18580 RVA: 0x0039A760 File Offset: 0x00398960
	public Material method_0()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this.Shader);
	}

	// Token: 0x06004895 RID: 18581 RVA: 0x0039A798 File Offset: 0x00398998
	public void OnValidate()
	{
		if (this.camera_0 == null)
		{
			this.camera_0 = base.GetComponent<Camera>();
		}
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "grab alpha and blur"
			};
		}
		this.method_1();
		this.method_0().SetTexture(MaskAndShadow.int_0, this.Mask);
	}

	// Token: 0x06004896 RID: 18582 RVA: 0x0039A7FC File Offset: 0x003989FC
	public void Awake()
	{
		this.OnValidate();
		this.camera_0 = base.GetComponent<Camera>();
		CommandBuffer commandBuffer = new CommandBuffer
		{
			name = "grab background"
		};
		CameraEvent evt = (this.camera_0.actualRenderingPath == RenderingPath.DeferredShading) ? CameraEvent.BeforeGBuffer : CameraEvent.BeforeForwardOpaque;
		int nameID = Shader.PropertyToID("_MnS_Background");
		commandBuffer.GetTemporaryRT(nameID, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		commandBuffer.Blit(BuiltinRenderTextureType.CurrentActive, nameID);
		commandBuffer.ClearRenderTarget(false, true, Color.clear);
		commandBuffer.SetGlobalTexture("_MnS_Background", nameID);
		this.camera_0.AddCommandBuffer(evt, commandBuffer);
		this.method_1();
	}

	// Token: 0x06004897 RID: 18583 RVA: 0x0039A89C File Offset: 0x00398A9C
	public void method_1()
	{
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "grab alpha and blur"
			};
		}
		this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
		this.commandBuffer_0.Clear();
		Material mat = this.method_0();
		int num = Shader.PropertyToID("_MnS_Alpha");
		this.commandBuffer_0.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.ARGB32);
		this.commandBuffer_0.Blit(BuiltinRenderTextureType.CurrentActive, num);
		int nameID = this.method_2(this.commandBuffer_0, mat, num);
		this.commandBuffer_0.SetGlobalTexture("_MnS_BluredAlpha", nameID);
		this.commandBuffer_0.SetGlobalVector("_MnS_ShadowShift", this.ShadowShift);
		this.commandBuffer_0.SetGlobalFloat("_MnS_ShadowStrength", this.ShadowStrength);
		this.commandBuffer_0.Blit(num, BuiltinRenderTextureType.CameraTarget, mat, 2);
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
	}

	// Token: 0x06004898 RID: 18584 RVA: 0x0039A9A4 File Offset: 0x00398BA4
	public int method_2(CommandBuffer buffer, Material mat, int blurTex)
	{
		int pixelWidth = this.camera_0.pixelWidth;
		int pixelHeight = this.camera_0.pixelHeight;
		int num = Shader.PropertyToID("tempTex7bc8_0");
		int nameID = Shader.PropertyToID("tempTex7bc8_1");
		buffer.GetTemporaryRT(num, -2, -2, 0, FilterMode.Bilinear, RenderTextureFormat.R8);
		buffer.GetTemporaryRT(nameID, -2, -2, 0, FilterMode.Bilinear, RenderTextureFormat.R8);
		buffer.Blit(blurTex, num, mat, 1);
		for (int i = 0; i < this.ShadowBlurIterations; i++)
		{
			float num2 = (float)(1 << i) * this.ShadowBlurStrength;
			buffer.SetGlobalVector("_MnSBlurOffsets", new Vector4(num2 / (float)pixelWidth, 0f, 0f, 0f));
			buffer.Blit(num, nameID, mat, 0);
			buffer.SetGlobalVector("_MnSBlurOffsets", new Vector4(0f, num2 / (float)pixelHeight, 0f, 0f));
			buffer.Blit(nameID, num, mat, 0);
		}
		buffer.ReleaseTemporaryRT(nameID);
		return num;
	}

	// Token: 0x04003E0E RID: 15886
	public Shader Shader;

	// Token: 0x04003E0F RID: 15887
	public Texture2D Mask;

	// Token: 0x04003E10 RID: 15888
	[Header("Shadow")]
	public Vector2 ShadowShift;

	// Token: 0x04003E11 RID: 15889
	public int ShadowBlurIterations = 1;

	// Token: 0x04003E12 RID: 15890
	public float ShadowBlurStrength = 1f;

	// Token: 0x04003E13 RID: 15891
	[Range(0f, 1f)]
	public float ShadowStrength = 1f;

	// Token: 0x04003E14 RID: 15892
	private Camera camera_0;

	// Token: 0x04003E15 RID: 15893
	private Material material_0;

	// Token: 0x04003E16 RID: 15894
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003E17 RID: 15895
	private static readonly int int_0 = Shader.PropertyToID("_MnS_MaskTexture");
}
