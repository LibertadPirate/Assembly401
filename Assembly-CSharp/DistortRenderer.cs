using System;
using UnityEngine;

// Token: 0x02000886 RID: 2182
public class DistortRenderer : MonoBehaviour
{
	// Token: 0x17000AB3 RID: 2739
	// (get) Token: 0x060046E9 RID: 18153 RVA: 0x001A6D23 File Offset: 0x001A4F23
	public Renderer Renderer
	{
		get
		{
			if (this.renderer_0 != null)
			{
				return this.renderer_0;
			}
			this.method_0();
			return this.renderer_0;
		}
	}

	// Token: 0x17000AB4 RID: 2740
	// (get) Token: 0x060046EA RID: 18154 RVA: 0x001A6D46 File Offset: 0x001A4F46
	public Material MeterialToRender
	{
		get
		{
			if (this.material_0 != null)
			{
				return this.material_0;
			}
			this.method_0();
			return this.material_0;
		}
	}

	// Token: 0x060046EB RID: 18155 RVA: 0x001A6D69 File Offset: 0x001A4F69
	public void Start()
	{
		if (this.renderer_0 == null || this.material_0 == null)
		{
			this.method_0();
		}
	}

	// Token: 0x060046EC RID: 18156 RVA: 0x0038D0C4 File Offset: 0x0038B2C4
	public void method_0()
	{
		this.renderer_0 = base.GetComponent<Renderer>();
		this.renderer_0.enabled = (base.GetComponent<ParticleSystem>() != null);
		Material material = new Material(GClass872.Find("Hidden/ClipAll"));
		material.hideFlags = HideFlags.HideAndDontSave;
		this.material_0 = new Material(this.renderer_0.sharedMaterial);
		this.renderer_0.sharedMaterial = material;
		DistortCameraFX.AddRenderer(this);
	}

	// Token: 0x060046ED RID: 18157 RVA: 0x001A6D8D File Offset: 0x001A4F8D
	public void OnDestroy()
	{
		DistortCameraFX.RemoveRenderer(this);
	}

	// Token: 0x060046EE RID: 18158 RVA: 0x001A6D95 File Offset: 0x001A4F95
	public void OnEnable()
	{
		DistortCameraFX.AddRenderer(this);
	}

	// Token: 0x060046EF RID: 18159 RVA: 0x001A6D9D File Offset: 0x001A4F9D
	public void OnDisable()
	{
		DistortCameraFX.RemoveRenderer(this);
	}

	// Token: 0x04003B5E RID: 15198
	private Renderer renderer_0;

	// Token: 0x04003B5F RID: 15199
	private Material material_0;
}
