using System;
using UnityEngine;

// Token: 0x02000954 RID: 2388
[ExecuteInEditMode]
public class DisablerTerrainCullingObject : DisablerCullingObjectBase
{
	// Token: 0x06004DAF RID: 19887 RVA: 0x003B6610 File Offset: 0x003B4810
	public override void Awake()
	{
		base.Awake();
		if (this.TerrainLod == null && this.Terrain != null)
		{
			this.TerrainLod = this.Terrain.GetComponent<TerrainLod>();
		}
		if (this.TerrainLod != null)
		{
			this.TerrainLod.SetSettings(this.IsDisableTerrainDraw, this.IsDisableTerrainTreesDraw);
		}
	}

	// Token: 0x06004DB0 RID: 19888 RVA: 0x003B6678 File Offset: 0x003B4878
	public override void SetComponentsEnabled(bool hasEntered)
	{
		if (this.TerrainLod != null)
		{
			this.TerrainLod.TerrainIsVisible = hasEntered;
			return;
		}
		if (this.Terrain == null)
		{
			return;
		}
		if (this.IsDisableTerrainDraw)
		{
			this.Terrain.drawHeightmap = hasEntered;
		}
		if (this.IsDisableTerrainTreesDraw)
		{
			this.Terrain.drawTreesAndFoliage = hasEntered;
		}
	}

	// Token: 0x040044D7 RID: 17623
	public Terrain Terrain;

	// Token: 0x040044D8 RID: 17624
	public TerrainLod TerrainLod;

	// Token: 0x040044D9 RID: 17625
	public bool IsDisableTerrainDraw = true;

	// Token: 0x040044DA RID: 17626
	public bool IsDisableTerrainTreesDraw = true;
}
