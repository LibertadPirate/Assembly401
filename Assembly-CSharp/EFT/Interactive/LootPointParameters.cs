using System;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Interactive
{
	// Token: 0x02001D01 RID: 7425
	[Serializable]
	public class LootPointParameters
	{
		// Token: 0x0400ABDC RID: 43996
		public string Id;

		// Token: 0x0400ABDD RID: 43997
		public bool Enabled;

		// Token: 0x0400ABDE RID: 43998
		public bool useGravity = true;

		// Token: 0x0400ABDF RID: 43999
		public bool randomRotation;

		// Token: 0x0400ABE0 RID: 44000
		public float ChanceModifier;

		// Token: 0x0400ABE1 RID: 44001
		public bool IsAlwaysSpawn;

		// Token: 0x0400ABE2 RID: 44002
		public bool isAlwaysTrySpawnLoot;

		// Token: 0x0400ABE3 RID: 44003
		public ELootRarity Rarity;

		// Token: 0x0400ABE4 RID: 44004
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string[] LootSets;

		// Token: 0x0400ABE5 RID: 44005
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string[] FilterInclusive;

		// Token: 0x0400ABE6 RID: 44006
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public string[] FilterExclusive;

		// Token: 0x0400ABE7 RID: 44007
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public LootableContainerParameters[] FilterExtended;

		// Token: 0x0400ABE8 RID: 44008
		public ClassVector3 Position;

		// Token: 0x0400ABE9 RID: 44009
		public ClassVector3 Rotation;

		// Token: 0x0400ABEA RID: 44010
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public WeightedLootPointSpawnPosition[] GroupPositions;

		// Token: 0x0400ABEB RID: 44011
		public bool IsStatic;

		// Token: 0x0400ABEC RID: 44012
		public bool IsContainer;

		// Token: 0x0400ABED RID: 44013
		public byte SpawnChance;

		// Token: 0x0400ABEE RID: 44014
		public string LootableContainersGroupId;
	}
}
