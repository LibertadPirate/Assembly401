using System;
using UnityEngine;

// Token: 0x020008FB RID: 2299
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/TopLight")]
public class TopLight : MonoBehaviour
{
	// Token: 0x17000AE6 RID: 2790
	// (get) Token: 0x06004A33 RID: 18995 RVA: 0x003A4E48 File Offset: 0x003A3048
	public Material Material_0
	{
		get
		{
			if (this.material_0 == null)
			{
				this.material_0 = new Material(this.TheShader);
				this.material_0.hideFlags = HideFlags.HideAndDontSave;
				this.material_0.SetColor(TopLight.int_0, this.Color);
			}
			return this.material_0;
		}
	}

	// Token: 0x06004A34 RID: 18996 RVA: 0x003A4EA0 File Offset: 0x003A30A0
	public void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.TheShader == null)
		{
			string name = base.GetType().Name;
			Debug.Log(name + " shaders are not set up! Disabling " + name + " effect.");
			base.enabled = false;
			return;
		}
		if (!this.TheShader.isSupported)
		{
			string name2 = base.GetType().Name;
			Debug.Log(name2 + " shaders are not supported! Disabling " + name2 + " effect.");
			base.enabled = false;
		}
	}

	// Token: 0x06004A35 RID: 18997 RVA: 0x001A9395 File Offset: 0x001A7595
	public void OnDisable()
	{
		if (this.material_0)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
	}

	// Token: 0x06004A36 RID: 18998 RVA: 0x003A4F2C File Offset: 0x003A312C
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Material material = this.Material_0;
		if (this.color_0 != this.Color)
		{
			this.color_0 = this.Color;
			material.SetColor(TopLight.int_0, this.Color);
		}
		source.anisoLevel = 0;
		source.filterMode = FilterMode.Point;
		Graphics.Blit(source, destination, material);
	}

	// Token: 0x04004086 RID: 16518
	public Shader TheShader;

	// Token: 0x04004087 RID: 16519
	public Color Color;

	// Token: 0x04004088 RID: 16520
	private Material material_0;

	// Token: 0x04004089 RID: 16521
	private Color color_0;

	// Token: 0x0400408A RID: 16522
	private static readonly int int_0 = Shader.PropertyToID("_Color");
}
