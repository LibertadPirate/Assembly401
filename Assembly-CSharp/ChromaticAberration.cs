using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000870 RID: 2160
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ChromaticAberration")]
public class ChromaticAberration : MonoBehaviour
{
	// Token: 0x060045D0 RID: 17872 RVA: 0x001A6201 File Offset: 0x001A4401
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060045D1 RID: 17873 RVA: 0x00386360 File Offset: 0x00384560
	public void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.shader == null)
		{
			Debug.Log("Noise shaders are not set up! Disabling noise effect.");
			base.enabled = false;
			return;
		}
		if (!this.shader.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000A8F RID: 2703
	// (get) Token: 0x060045D2 RID: 17874 RVA: 0x001A620F File Offset: 0x001A440F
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

	// Token: 0x060045D3 RID: 17875 RVA: 0x001A623E File Offset: 0x001A443E
	public void OnDestroy()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
	}

	// Token: 0x060045D4 RID: 17876 RVA: 0x003863B0 File Offset: 0x003845B0
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		Material material = this.Material_0;
		material.SetVector(ChromaticAberration.int_0, new Vector4(1f - this.Shift, 1f + this.Shift, 1f - this.Shift * 0.5f, 1f + this.Shift * 0.5f));
		source.anisoLevel = this.Aniso;
		source.filterMode = FilterMode.Bilinear;
		DebugGraphics.Blit(source, destination, material, this.Simple ? 0 : 1);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04003A46 RID: 14918
	public float Shift = 0.01f;

	// Token: 0x04003A47 RID: 14919
	public int Aniso = 3;

	// Token: 0x04003A48 RID: 14920
	public bool Simple;

	// Token: 0x04003A49 RID: 14921
	public Shader shader;

	// Token: 0x04003A4A RID: 14922
	private Material material_0;

	// Token: 0x04003A4B RID: 14923
	private static readonly int int_0 = Shader.PropertyToID("_Shift");

	// Token: 0x04003A4C RID: 14924
	private SSAAPropagator ssaapropagator_0;
}
