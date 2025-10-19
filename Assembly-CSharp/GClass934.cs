using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020007B1 RID: 1969
[ExecuteInEditMode]
public abstract class GClass934
{
	// Token: 0x060041C1 RID: 16833 RVA: 0x00373690 File Offset: 0x00371890
	public static Material Get(string materialName, Renderer renderer)
	{
		if (!GClass934.RoadsMaterials.ContainsKey(materialName))
		{
			Material value = new Material(renderer.sharedMaterial);
			GClass934.RoadsMaterials.Add(materialName, value);
		}
		return GClass934.RoadsMaterials[materialName];
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x001A3505 File Offset: 0x001A1705
	public static void Add(Renderer renderer)
	{
		GClass934.LodRoads.Add(renderer);
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x001A3512 File Offset: 0x001A1712
	public static void Remove(string materialName, Renderer renderer)
	{
		if (GClass934.RoadsMaterials.ContainsKey(materialName))
		{
			GClass934.RoadsMaterials.Remove(materialName);
		}
		if (GClass934.LodRoads.Contains(renderer))
		{
			GClass934.LodRoads.Remove(renderer);
		}
	}

	// Token: 0x04003543 RID: 13635
	public static Dictionary<string, Material> RoadsMaterials = new Dictionary<string, Material>();

	// Token: 0x04003544 RID: 13636
	public static List<Renderer> LodRoads = new List<Renderer>();
}
