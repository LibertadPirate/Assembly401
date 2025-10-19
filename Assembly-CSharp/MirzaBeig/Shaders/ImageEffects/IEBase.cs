using System;
using UnityEngine;

namespace MirzaBeig.Shaders.ImageEffects
{
	// Token: 0x02000C7F RID: 3199
	[ExecuteInEditMode]
	[Serializable]
	public class IEBase : MonoBehaviour
	{
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06006313 RID: 25363 RVA: 0x001BA0AC File Offset: 0x001B82AC
		public Material material
		{
			get
			{
				if (!this._material)
				{
					this._material = new Material(this.shader);
					this._material.hideFlags = HideFlags.HideAndDontSave;
				}
				return this._material;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06006314 RID: 25364 RVA: 0x001BA0DF File Offset: 0x001B82DF
		// (set) Token: 0x06006315 RID: 25365 RVA: 0x001BA0E7 File Offset: 0x001B82E7
		public Shader shader { get; set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06006316 RID: 25366 RVA: 0x001BA0F0 File Offset: 0x001B82F0
		public Camera camera
		{
			get
			{
				if (!this._camera)
				{
					this._camera = base.GetComponent<Camera>();
				}
				return this._camera;
			}
		}

		// Token: 0x06006317 RID: 25367 RVA: 0x001BA111 File Offset: 0x001B8311
		public void Awake()
		{
		}

		// Token: 0x06006318 RID: 25368 RVA: 0x001BA113 File Offset: 0x001B8313
		public void Start()
		{
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x001BA115 File Offset: 0x001B8315
		public void Update()
		{
		}

		// Token: 0x0600631A RID: 25370 RVA: 0x001BA117 File Offset: 0x001B8317
		public void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
		}

		// Token: 0x0600631B RID: 25371 RVA: 0x001BA119 File Offset: 0x001B8319
		public void blit(RenderTexture source, RenderTexture destination)
		{
			Graphics.Blit(source, destination, this.material);
		}

		// Token: 0x0600631C RID: 25372 RVA: 0x001BA128 File Offset: 0x001B8328
		public void OnDisable()
		{
			if (this._material)
			{
				UnityEngine.Object.DestroyImmediate(this._material);
			}
		}

		// Token: 0x04005842 RID: 22594
		private Material _material;

		// Token: 0x04005844 RID: 22596
		private Camera _camera;
	}
}
