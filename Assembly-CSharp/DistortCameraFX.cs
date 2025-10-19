using System;
using System.Collections.Generic;
using EFT.BlitDebug;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000885 RID: 2181
public class DistortCameraFX : MonoBehaviour
{
	// Token: 0x17000AB2 RID: 2738
	// (get) Token: 0x060046D3 RID: 18131 RVA: 0x0038CB64 File Offset: 0x0038AD64
	public Material Material_0
	{
		get
		{
			if (this.material_0 != null)
			{
				return this.material_0;
			}
			return this.material_0 = new Material(this.Shader);
		}
	}

	// Token: 0x060046D4 RID: 18132 RVA: 0x001A6C01 File Offset: 0x001A4E01
	public void Awake()
	{
		this.method_2();
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x001A6C15 File Offset: 0x001A4E15
	public void OnValidate()
	{
		this.method_7();
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x0038CB9C File Offset: 0x0038AD9C
	public void OnEnable()
	{
		if (this.commandBuffer_0 == null)
		{
			this.commandBuffer_0 = new CommandBuffer
			{
				name = "Render Distort Values"
			};
		}
		this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
		this.camera_0.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
	}

	// Token: 0x060046D7 RID: 18135 RVA: 0x001A6C1D File Offset: 0x001A4E1D
	public void OnDisable()
	{
		if (this.commandBuffer_0 != null)
		{
			this.camera_0.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.commandBuffer_0);
		}
	}

	// Token: 0x060046D8 RID: 18136 RVA: 0x001A6C3A File Offset: 0x001A4E3A
	public void OnDestroy()
	{
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
		if (this.renderTexture_1 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_1);
		}
	}

	// Token: 0x060046D9 RID: 18137 RVA: 0x0038CBF0 File Offset: 0x0038ADF0
	public int method_0()
	{
		int num = this.camera_0 ? this.camera_0.pixelWidth : Screen.width;
		if (this.ssaa_0 != null)
		{
			num = ((this.ssaa_0.GetInputWidth() > 0) ? this.ssaa_0.GetInputWidth() : num);
		}
		return num;
	}

	// Token: 0x060046DA RID: 18138 RVA: 0x0038CC4C File Offset: 0x0038AE4C
	public int method_1()
	{
		int num = this.camera_0 ? this.camera_0.pixelHeight : Screen.height;
		if (this.ssaa_0 != null)
		{
			num = ((this.ssaa_0.GetInputHeight() > 0) ? this.ssaa_0.GetInputHeight() : num);
		}
		return num;
	}

	// Token: 0x060046DB RID: 18139 RVA: 0x0038CCA8 File Offset: 0x0038AEA8
	public void Update()
	{
		if (this.camera_0 == null)
		{
			return;
		}
		if (this.method_1() != this.int_0 || this.method_0() != this.int_1)
		{
			this.int_0 = this.method_1();
			this.int_1 = this.method_0();
			this.method_5();
		}
	}

	// Token: 0x060046DC RID: 18140 RVA: 0x0038CD00 File Offset: 0x0038AF00
	public void method_2()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.ssaa_0 = base.GetComponent<SSAA>();
		this.material_0 = new Material(this.Shader);
		this.int_0 = this.method_1();
		this.int_1 = this.method_0();
		this.method_5();
		this.method_6();
		this.method_7();
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x0038CD60 File Offset: 0x0038AF60
	public void OnPreCull()
	{
		if (!base.gameObject.activeInHierarchy || !base.enabled)
		{
			this.bool_0 = false;
			return;
		}
		this.commandBuffer_0.Clear();
		this.bool_0 = (DistortCameraFX.list_0.Count == 0);
		if (this.bool_0)
		{
			return;
		}
		this.bool_0 = !this.method_4(this.commandBuffer_0, this.camera_0);
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x0038CDCC File Offset: 0x0038AFCC
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.method_3(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x001A6C6E File Offset: 0x001A4E6E
	public void method_3(RenderTexture src, RenderTexture dest)
	{
		if (this.bool_0)
		{
			GClass860.BlitOrCopy(src, dest);
			return;
		}
		this.method_8(src);
		DebugGraphics.Blit(src, dest, this.Material_0, 1);
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x0038CE24 File Offset: 0x0038B024
	public bool method_4(CommandBuffer buffer, Camera currentCamera)
	{
		buffer.SetRenderTarget(this.renderTexture_0, BuiltinRenderTextureType.CurrentActive);
		buffer.ClearRenderTarget(false, true, new Color(0.5f, 0.5f, 0f, 0f));
		Plane[] planes = GClass823.CalculateFrustumPlanesNonAlloc(currentCamera);
		bool result = false;
		for (int i = 0; i < DistortCameraFX.list_0.Count; i++)
		{
			if (GeometryUtility.TestPlanesAABB(planes, DistortCameraFX.list_0[i].Renderer.bounds))
			{
				buffer.DrawRenderer(DistortCameraFX.list_0[i].Renderer, DistortCameraFX.list_0[i].MeterialToRender);
				result = true;
			}
		}
		this.Material_0.SetTexture(DistortCameraFX.int_3, this.renderTexture_0);
		return result;
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x001A6C95 File Offset: 0x001A4E95
	public void method_5()
	{
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
		this.renderTexture_0 = new RenderTexture(this.method_0(), this.method_1(), 0, RenderTextureFormat.ARGB32)
		{
			name = "DistortCameraFX _distortTexture"
		};
	}

	// Token: 0x060046E2 RID: 18146 RVA: 0x0038CEE4 File Offset: 0x0038B0E4
	public void method_6()
	{
		if (this.renderTexture_1 != null)
		{
			return;
		}
		int width = this.method_0() >> 1;
		int height = this.method_1() >> 1;
		this.renderTexture_1 = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
		{
			name = "DistortCameraFX _blurTexture"
		};
	}

	// Token: 0x060046E3 RID: 18147 RVA: 0x0038CF2C File Offset: 0x0038B12C
	public void method_7()
	{
		this.vector2_0 = new Vector2(this.Distortion / (float)this.method_0(), this.Distortion / (float)this.method_1());
		this.Material_0.SetVector(DistortCameraFX.int_2, this.vector2_0);
	}

	// Token: 0x060046E4 RID: 18148 RVA: 0x0038CF7C File Offset: 0x0038B17C
	public void method_8(RenderTexture src)
	{
		int num = this.method_0() >> 1;
		int num2 = this.method_1() >> 1;
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.ARGB32);
		temporary.name = "DistortCameraFX TempRT";
		Graphics.Blit(src, this.renderTexture_1);
		for (int i = 0; i < this.BlurIterations; i++)
		{
			float num3 = (float)(1 << i);
			this.Material_0.SetVector(DistortCameraFX.int_5, new Vector4(num3 / (float)num, 0f, 0f, 0f));
			DebugGraphics.Blit(this.renderTexture_1, temporary, this.Material_0, 0);
			this.Material_0.SetVector(DistortCameraFX.int_5, new Vector4(0f, num3 / (float)num2, 0f, 0f));
			DebugGraphics.Blit(temporary, this.renderTexture_1, this.Material_0, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
		this.Material_0.SetTexture(DistortCameraFX.int_4, this.renderTexture_1);
	}

	// Token: 0x060046E5 RID: 18149 RVA: 0x001A6CD4 File Offset: 0x001A4ED4
	public static void AddRenderer(DistortRenderer renderer)
	{
		if (!DistortCameraFX.list_0.Contains(renderer))
		{
			DistortCameraFX.list_0.Add(renderer);
		}
	}

	// Token: 0x060046E6 RID: 18150 RVA: 0x001A6CEE File Offset: 0x001A4EEE
	public static void RemoveRenderer(DistortRenderer renderer)
	{
		if (DistortCameraFX.list_0.Contains(renderer))
		{
			DistortCameraFX.list_0.Remove(renderer);
		}
	}

	// Token: 0x04003B4B RID: 15179
	private static readonly List<DistortRenderer> list_0 = new List<DistortRenderer>();

	// Token: 0x04003B4C RID: 15180
	public Shader Shader;

	// Token: 0x04003B4D RID: 15181
	public float Distortion = 8f;

	// Token: 0x04003B4E RID: 15182
	[Range(1f, 4f)]
	public int BlurIterations = 1;

	// Token: 0x04003B4F RID: 15183
	private Material material_0;

	// Token: 0x04003B50 RID: 15184
	private Camera camera_0;

	// Token: 0x04003B51 RID: 15185
	private SSAA ssaa_0;

	// Token: 0x04003B52 RID: 15186
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04003B53 RID: 15187
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003B54 RID: 15188
	private RenderTexture renderTexture_0;

	// Token: 0x04003B55 RID: 15189
	private RenderTexture renderTexture_1;

	// Token: 0x04003B56 RID: 15190
	private bool bool_0;

	// Token: 0x04003B57 RID: 15191
	private Vector2 vector2_0;

	// Token: 0x04003B58 RID: 15192
	private int int_0;

	// Token: 0x04003B59 RID: 15193
	private int int_1;

	// Token: 0x04003B5A RID: 15194
	private static readonly int int_2 = Shader.PropertyToID("_Distortion");

	// Token: 0x04003B5B RID: 15195
	private static readonly int int_3 = Shader.PropertyToID("_DistortValuesTex");

	// Token: 0x04003B5C RID: 15196
	private static readonly int int_4 = Shader.PropertyToID("_BlurTexture");

	// Token: 0x04003B5D RID: 15197
	private static readonly int int_5 = Shader.PropertyToID("_BlurOffsets");
}
