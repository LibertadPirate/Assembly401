using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Ballistics;
using UnityEngine;

// Token: 0x02000552 RID: 1362
public class TerrainBallistic : BaseBallistic
{
	// Token: 0x17000795 RID: 1941
	// (get) Token: 0x06002C53 RID: 11347 RVA: 0x001941B1 File Offset: 0x001923B1
	public static MaterialType[] MaterialType_0 { get; } = new MaterialType[]
	{
		MaterialType.Asphalt,
		MaterialType.Soil,
		MaterialType.GrassHigh,
		MaterialType.Concrete,
		MaterialType.Gravel,
		MaterialType.Water
	};

	// Token: 0x06002C54 RID: 11348 RVA: 0x00326AE4 File Offset: 0x00324CE4
	public void Awake()
	{
		this.int_0++;
		if (TerrainBallistic.gameObject_0 == null)
		{
			TerrainBallistic.gameObject_0 = new GameObject("Terrain Ballistic");
			TerrainBallistic.gameObject_0.isStatic = true;
			foreach (MaterialType typeOfMaterial in TerrainBallistic.MaterialType_0)
			{
				BallisticCollider ballisticCollider = TerrainBallistic.gameObject_0.AddComponent<BallisticCollider>();
				ballisticCollider.TypeOfMaterial = typeOfMaterial;
				ballisticCollider.Associate(ballisticCollider.TypeOfMaterial);
				TerrainBallistic.ApplyPresetValues(ballisticCollider);
			}
		}
		BallisticCollider[] components = TerrainBallistic.gameObject_0.GetComponents<BallisticCollider>();
		if (this.TerrainData == null)
		{
			Terrain component = base.GetComponent<Terrain>();
			if (component != null)
			{
				this.TerrainData = component.terrainData;
			}
			else
			{
				Debug.LogError("Can't find terrain data: " + ((this != null) ? this.ToString() : null), this);
			}
		}
		int alphamapLayers = this.TerrainData.alphamapLayers;
		int num = this.TerrainMaterials.Length;
		if (num < alphamapLayers)
		{
			num = alphamapLayers;
			this.ballisticCollider_0 = new BallisticCollider[num];
		}
		else
		{
			this.ballisticCollider_0 = new BallisticCollider[num];
		}
		for (int j = 0; j < num; j++)
		{
			TerrainBallistic.Class327 @class = new TerrainBallistic.Class327();
			@class.terrainMaterial = ((j < this.TerrainMaterials.Length) ? this.TerrainMaterials[j] : BaseBallistic.ESurfaceSound.Soil);
			this.ballisticCollider_0[j] = components.FirstOrDefault(new Func<BallisticCollider, bool>(@class.method_0));
			if (this.ballisticCollider_0[j] == null)
			{
				this.ballisticCollider_0[j] = components.First<BallisticCollider>();
			}
		}
		if (this.TextureMixDataAsset != null)
		{
			this.gclass795_0 = GClass795.LoadFromAsset(this.TextureMixDataAsset);
		}
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x06002C55 RID: 11349 RVA: 0x00326C98 File Offset: 0x00324E98
	public void OnValidate()
	{
		TerrainBallistic.Class328 @class = new TerrainBallistic.Class328();
		@class.terrainBallistic_0 = this;
		if (TerrainBallistic.gameObject_0 == null)
		{
			return;
		}
		BallisticCollider[] components = TerrainBallistic.gameObject_0.GetComponents<BallisticCollider>();
		this.ballisticCollider_0 = new BallisticCollider[this.TerrainMaterials.Length];
		@class.i = 0;
		while (@class.i < this.TerrainMaterials.Length)
		{
			BallisticCollider[] array = this.ballisticCollider_0;
			int i = @class.i;
			IEnumerable<BallisticCollider> source = components;
			Func<BallisticCollider, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<BallisticCollider, bool>(@class.method_0));
			}
			array[i] = source.FirstOrDefault(predicate);
			if (this.ballisticCollider_0[@class.i] == null)
			{
				this.ballisticCollider_0[@class.i] = components.First<BallisticCollider>();
			}
			int i2 = @class.i;
			@class.i = i2 + 1;
		}
	}

	// Token: 0x06002C56 RID: 11350 RVA: 0x001941B8 File Offset: 0x001923B8
	public void OnDestroy()
	{
		this.int_0--;
		if (this.int_0 < 1)
		{
			UnityEngine.Object.Destroy(TerrainBallistic.gameObject_0);
		}
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x001941DB File Offset: 0x001923DB
	public override BaseBallistic.ESurfaceSound GetSurfaceSound(Vector3 pos)
	{
		return this.Get(pos).SurfaceSound;
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x00326D64 File Offset: 0x00324F64
	public override BallisticCollider Get(Vector3 pos)
	{
		int num = this.method_0(pos);
		if (num > this.ballisticCollider_0.Length)
		{
			Debug.LogErrorFormat("{0} has unassigned collision texture #{1} ", new object[]
			{
				base.gameObject.name,
				num
			});
			return this.ballisticCollider_0.FirstOrDefault(new Func<BallisticCollider, bool>(this.method_1));
		}
		return this.ballisticCollider_0[num];
	}

	// Token: 0x06002C59 RID: 11353 RVA: 0x001941E9 File Offset: 0x001923E9
	public int method_0(Vector3 worldPos)
	{
		if (this.gclass795_0 != null)
		{
			return this.gclass795_0.GetTextureMix(worldPos, this.vector3_0);
		}
		return GClass795.GetMainTexture(worldPos, this.TerrainData, this.vector3_0);
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x00326DCC File Offset: 0x00324FCC
	public static void ApplyPresetValues(BallisticCollider bCollider)
	{
		BallisticPreset[] colliderPresets = EFTHardSettings.Instance.ColliderPresets;
		int typeOfMaterial = (int)bCollider.TypeOfMaterial;
		if (typeOfMaterial >= colliderPresets.Length)
		{
			Debug.LogError("Preset is missing");
			return;
		}
		BallisticPreset ballisticPreset = colliderPresets[typeOfMaterial];
		if (ballisticPreset == null)
		{
			return;
		}
		bCollider.TypeOfMaterial = ballisticPreset.MaterialType;
		bCollider.PenetrationLevel = ballisticPreset[0];
		bCollider.PenetrationChance = ballisticPreset[1];
		bCollider.RicochetChance = ballisticPreset[2];
		bCollider.FragmentationChance = ballisticPreset[3];
		bCollider.TrajectoryDeviationChance = ballisticPreset[4];
		bCollider.TrajectoryDeviation = ballisticPreset[5];
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x00326E60 File Offset: 0x00325060
	public static bool IsNoneDefault(BallisticCollider bCollider)
	{
		BallisticPreset[] colliderPresets = EFTHardSettings.Instance.ColliderPresets;
		int typeOfMaterial = (int)bCollider.TypeOfMaterial;
		if (typeOfMaterial >= colliderPresets.Length)
		{
			Debug.LogError("Preset is missing");
			return true;
		}
		BallisticPreset ballisticPreset = colliderPresets[typeOfMaterial];
		return ballisticPreset == null || !Mathf.Approximately(bCollider.PenetrationLevel, ballisticPreset[0]) || !Mathf.Approximately(bCollider.PenetrationChance, ballisticPreset[1]) || !Mathf.Approximately(bCollider.RicochetChance, ballisticPreset[2]) || !Mathf.Approximately(bCollider.FragmentationChance, ballisticPreset[3]) || !Mathf.Approximately(bCollider.TrajectoryDeviationChance, ballisticPreset[4]) || !Mathf.Approximately(bCollider.TrajectoryDeviation, ballisticPreset[5]);
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x00194238 File Offset: 0x00192438
	[CompilerGenerated]
	public bool method_1(BallisticCollider b)
	{
		return b.SurfaceSound == this.SurfaceSound;
	}

	// Token: 0x04002354 RID: 9044
	public TerrainData TerrainData;

	// Token: 0x04002355 RID: 9045
	public TextAsset TextureMixDataAsset;

	// Token: 0x04002356 RID: 9046
	private static GameObject gameObject_0;

	// Token: 0x04002357 RID: 9047
	private int int_0;

	// Token: 0x04002358 RID: 9048
	private Vector3 vector3_0;

	// Token: 0x04002359 RID: 9049
	private BallisticCollider[] ballisticCollider_0;

	// Token: 0x0400235A RID: 9050
	private GClass795 gclass795_0;

	// Token: 0x0400235B RID: 9051
	public BaseBallistic.ESurfaceSound[] TerrainMaterials;

	// Token: 0x0400235C RID: 9052
	[CompilerGenerated]
	private static readonly MaterialType[] materialType_0;

	// Token: 0x0200233A RID: 9018
	[CompilerGenerated]
	public class Class327
	{
		// Token: 0x06011042 RID: 69698 RVA: 0x00231158 File Offset: 0x0022F358
		public bool method_0(BallisticCollider c)
		{
			return c.SurfaceSound == this.terrainMaterial;
		}

		// Token: 0x0400D378 RID: 54136
		public BaseBallistic.ESurfaceSound terrainMaterial;
	}

	// Token: 0x0200233B RID: 9019
	[CompilerGenerated]
	public class Class328
	{
		// Token: 0x06011044 RID: 69700 RVA: 0x00231170 File Offset: 0x0022F370
		public bool method_0(BallisticCollider c)
		{
			return c.SurfaceSound == this.terrainBallistic_0.TerrainMaterials[this.i];
		}

		// Token: 0x0400D379 RID: 54137
		public TerrainBallistic terrainBallistic_0;

		// Token: 0x0400D37A RID: 54138
		public int i;

		// Token: 0x0400D37B RID: 54139
		public Func<BallisticCollider, bool> func_0;
	}
}
