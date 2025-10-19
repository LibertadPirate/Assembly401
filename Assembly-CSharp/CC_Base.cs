using System;
using UnityEngine;

// Token: 0x02000067 RID: 103
[RequireComponent(typeof(Camera))]
[AddComponentMenu("")]
public class CC_Base : MonoBehaviour
{
	// Token: 0x1700011A RID: 282
	// (get) Token: 0x060002F1 RID: 753 RVA: 0x00177247 File Offset: 0x00175447
	public Material material
	{
		get
		{
			if (this._material == null)
			{
				this._material = new Material(this.shader);
				this._material.hideFlags = HideFlags.HideAndDontSave;
			}
			return this._material;
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0017727B File Offset: 0x0017547B
	public static bool IsLinear()
	{
		return QualitySettings.activeColorSpace == ColorSpace.Linear;
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x00177285 File Offset: 0x00175485
	public virtual void Awake()
	{
		this._ssaaPropagator = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x00177293 File Offset: 0x00175493
	public virtual void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (!this.shader || !this.shader.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x001772C5 File Offset: 0x001754C5
	public virtual void OnDisable()
	{
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (this._material)
		{
			UnityEngine.Object.DestroyImmediate(this._material);
		}
	}

	// Token: 0x04000171 RID: 369
	public Shader shader;

	// Token: 0x04000172 RID: 370
	protected Material _material;

	// Token: 0x04000173 RID: 371
	protected SSAAPropagator _ssaaPropagator;
}
