using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C45 RID: 3141
	public abstract class GPUInstancerTerrainManager : GPUInstancerManager
	{
		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06006164 RID: 24932 RVA: 0x001B8FFA File Offset: 0x001B71FA
		public Terrain terrain
		{
			get
			{
				return this._terrain;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06006165 RID: 24933 RVA: 0x001B9002 File Offset: 0x001B7202
		public override bool isCulled
		{
			get
			{
				return !this._terrain.drawHeightmap;
			}
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x001B9012 File Offset: 0x001B7212
		public override void Awake()
		{
			base.Awake();
			if (Application.isPlaying && this.useFloatingOriginHandler && this.terrain != null)
			{
				this.floatingOriginTransform = this.terrain.transform;
			}
		}

		// Token: 0x06006167 RID: 24935 RVA: 0x001B9048 File Offset: 0x001B7248
		public override void OnDestroy()
		{
			base.OnDestroy();
		}

		// Token: 0x06006168 RID: 24936 RVA: 0x001B9050 File Offset: 0x001B7250
		public override void Reset()
		{
			base.Reset();
			if (this.terrain == null && base.gameObject.GetComponent<Terrain>() != null)
			{
				this.SetupManagerWithTerrain(base.gameObject.GetComponent<Terrain>(), false);
			}
		}

		// Token: 0x06006169 RID: 24937 RVA: 0x001B908B File Offset: 0x001B728B
		public virtual void SetupManagerWithTerrain(Terrain terrain, bool isOptic = false)
		{
			if (!(terrain == null) && !Application.isPlaying)
			{
				this._terrain = terrain;
				this.IsOptic = isOptic;
				this.GeneratePrototypes(false);
				this.AddProxyToTerrain();
				return;
			}
		}

		// Token: 0x0600616A RID: 24938 RVA: 0x001B90BA File Offset: 0x001B72BA
		public GPUInstancerTerrainProxy AddProxyToTerrain()
		{
			return null;
		}

		// Token: 0x0600616B RID: 24939 RVA: 0x001B90BD File Offset: 0x001B72BD
		public static void smethod_2(GPUInstancerTerrainSettings terrainSettings)
		{
		}

		// Token: 0x0600616C RID: 24940 RVA: 0x001B90BF File Offset: 0x001B72BF
		public GPUInstancerTerrainManager()
		{
		}

		// Token: 0x0400561F RID: 22047
		[SerializeField]
		private Terrain _terrain;

		// Token: 0x04005620 RID: 22048
		protected bool replacingInstances;

		// Token: 0x04005621 RID: 22049
		protected bool initalizingInstances;
	}
}
