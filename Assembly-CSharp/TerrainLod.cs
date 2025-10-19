using System;
using UnityEngine;

// Token: 0x02000961 RID: 2401
[ExecuteInEditMode]
public class TerrainLod : MonoBehaviour
{
	// Token: 0x06004E1F RID: 19999 RVA: 0x001AC1AF File Offset: 0x001AA3AF
	public void SetSettings(bool disableTerrainDraw, bool disableTerrainTreesDraw)
	{
		this.bool_0 = disableTerrainDraw;
		this.bool_1 = disableTerrainTreesDraw;
	}

	// Token: 0x17000B83 RID: 2947
	// (get) Token: 0x06004E21 RID: 20001 RVA: 0x001AC1FF File Offset: 0x001AA3FF
	// (set) Token: 0x06004E20 RID: 20000 RVA: 0x001AC1BF File Offset: 0x001AA3BF
	public bool TerrainIsVisible
	{
		get
		{
			return this.bool_2;
		}
		set
		{
			if (this.bool_0)
			{
				this._terrain.drawHeightmap = value;
			}
			if (this.bool_1)
			{
				this._terrain.drawTreesAndFoliage = value;
			}
			this._terrainLod.SetActive(!value);
			this.bool_2 = value;
		}
	}

	// Token: 0x06004E22 RID: 20002 RVA: 0x001AC207 File Offset: 0x001AA407
	public void DestroyLod()
	{
		if (this._terrainLod != null)
		{
			UnityEngine.Object.DestroyImmediate(this._terrainLod);
			this._terrainLod = null;
		}
	}

	// Token: 0x04004515 RID: 17685
	[SerializeField]
	private Terrain _terrain;

	// Token: 0x04004516 RID: 17686
	[SerializeField]
	private GameObject _terrainLod;

	// Token: 0x04004517 RID: 17687
	private bool bool_0 = true;

	// Token: 0x04004518 RID: 17688
	private bool bool_1 = true;

	// Token: 0x04004519 RID: 17689
	private bool bool_2 = true;
}
