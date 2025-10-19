using System;
using UnityEngine;

// Token: 0x020006D3 RID: 1747
[GAttribute29]
[Serializable]
public class WeightedLootPointSpawnPosition
{
	// Token: 0x060039F1 RID: 14833 RVA: 0x0019DBEC File Offset: 0x0019BDEC
	public WeightedLootPointSpawnPosition()
	{
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x0019DBF4 File Offset: 0x0019BDF4
	public WeightedLootPointSpawnPosition(Vector3 position, Vector3 rotationEuler, float weight, string name)
	{
		this.Position = position;
		this.Rotation = rotationEuler;
		this.Weight = weight;
		this.Name = name;
	}

	// Token: 0x04002E34 RID: 11828
	public string Name;

	// Token: 0x04002E35 RID: 11829
	public float Weight;

	// Token: 0x04002E36 RID: 11830
	public ClassVector3 Position;

	// Token: 0x04002E37 RID: 11831
	public ClassVector3 Rotation;
}
