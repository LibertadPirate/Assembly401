using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020008FF RID: 2303
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Undithering")]
public class Undithering : MonoBehaviour
{
	// Token: 0x06004A54 RID: 19028 RVA: 0x001A948E File Offset: 0x001A768E
	public void Awake()
	{
		this.commandBuffer_0 = new CommandBuffer();
		this.commandBuffer_0.name = "Undithering";
	}

	// Token: 0x06004A55 RID: 19029 RVA: 0x003A5F14 File Offset: 0x003A4114
	public void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shader == null)
		{
			Debug.Log("Shaders are not set up! Disabling undither effect.");
			base.enabled = false;
		}
		else if (!this.shader.isSupported)
		{
			base.enabled = false;
		}
		TOD_Scattering component = base.gameObject.GetComponent<TOD_Scattering>();
		this.bool_0 = (component != null);
	}

	// Token: 0x06004A56 RID: 19030 RVA: 0x001A94AB File Offset: 0x001A76AB
	public void OnDestroy()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
		CommandBuffer commandBuffer = this.commandBuffer_0;
		if (commandBuffer != null)
		{
			commandBuffer.Dispose();
		}
		this.commandBuffer_0 = null;
	}

	// Token: 0x06004A57 RID: 19031 RVA: 0x003A5F80 File Offset: 0x003A4180
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		this.Material_0.SetFloat(Undithering.int_0, this._distortion ? 1f : 0f);
		this.Material_0.SetFloat(Undithering.int_1, this.bool_0 ? 1f : 0f);
		if (this.useTriangleBlit)
		{
			if (this.materialPropertyBlock_0 == null)
			{
				this.materialPropertyBlock_0 = new MaterialPropertyBlock();
			}
			this.commandBuffer_0.Clear();
			this.commandBuffer_0.BlitFullscreenTriangle(source, destination, this.Material_0, 0, this.materialPropertyBlock_0, false, null);
			Graphics.ExecuteCommandBuffer(this.commandBuffer_0);
			return;
		}
		Graphics.Blit(source, destination, this.Material_0);
	}

	// Token: 0x17000AE7 RID: 2791
	// (get) Token: 0x06004A58 RID: 19032 RVA: 0x001A94DD File Offset: 0x001A76DD
	public Material Material_0
	{
		get
		{
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			return this.material_0;
		}
	}

	// Token: 0x040040A7 RID: 16551
	public Shader shader;

	// Token: 0x040040A8 RID: 16552
	public bool useTriangleBlit = true;

	// Token: 0x040040A9 RID: 16553
	[SerializeField]
	private bool _distortion;

	// Token: 0x040040AA RID: 16554
	private bool bool_0;

	// Token: 0x040040AB RID: 16555
	private Material material_0;

	// Token: 0x040040AC RID: 16556
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x040040AD RID: 16557
	private static readonly int int_0 = Shader.PropertyToID("_Distortion");

	// Token: 0x040040AE RID: 16558
	private static readonly int int_1 = Shader.PropertyToID("_Scatter");

	// Token: 0x040040AF RID: 16559
	private CommandBuffer commandBuffer_0;
}
