using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D0B RID: 7435
	public class LootPoint_LEGACY : MonoBehaviour
	{
		// Token: 0x17002759 RID: 10073
		// (get) Token: 0x0600E3CF RID: 58319 RVA: 0x0020F77B File Offset: 0x0020D97B
		public List<LootPoint_LEGACY.WeightedSpawnPosition> GroupPositions
		{
			get
			{
				return this._groupPositions;
			}
		}

		// Token: 0x0600E3D0 RID: 58320 RVA: 0x0020F783 File Offset: 0x0020D983
		public void OnValidate()
		{
			Debug.LogError("Legacy LootPoints must be converted!");
		}

		// Token: 0x0600E3D1 RID: 58321 RVA: 0x005A26D8 File Offset: 0x005A08D8
		public void Convert()
		{
			Debug.Log("Converting point " + base.gameObject.name + "...");
			LootPoint lootPoint = base.gameObject.AddComponent<LootPoint>();
			LootPointParameters parameters = this.AsLootPointParameters();
			lootPoint.ApplyLootPointParameters(parameters);
			foreach (LootPoint_LEGACY.WeightedSpawnPosition weightedSpawnPosition in this.GroupPositions)
			{
				UnityEngine.Object.DestroyImmediate(weightedSpawnPosition.Transform.gameObject);
			}
			UnityEngine.Object.DestroyImmediate(this);
			Debug.Log("Done");
		}

		// Token: 0x0600E3D2 RID: 58322 RVA: 0x005A277C File Offset: 0x005A097C
		public LootPointParameters AsLootPointParameters()
		{
			this.Settings.Position = ClassVector3.FromUnityVector3(base.transform.position);
			this.Settings.Rotation = ClassVector3.FromUnityVector3(base.transform.rotation.eulerAngles);
			this.Settings.FilterInclusive = this.Settings.FilterInclusive.Except(new string[]
			{
				"57347cf924597744902c94a2",
				"55801d994bdc2dac148b458c"
			}).ToArray<string>();
			this.Settings.GroupPositions = this._groupPositions.Select(new Func<LootPoint_LEGACY.WeightedSpawnPosition, WeightedLootPointSpawnPosition>(LootPoint_LEGACY.Class2710.class2710_0.method_0)).ToArray<WeightedLootPointSpawnPosition>();
			return this.Settings;
		}

		// Token: 0x0400AC17 RID: 44055
		[SerializeField]
		private List<LootPoint_LEGACY.WeightedSpawnPosition> _groupPositions = new List<LootPoint_LEGACY.WeightedSpawnPosition>();

		// Token: 0x0400AC18 RID: 44056
		public LootPointParameters Settings;

		// Token: 0x0200337E RID: 13182
		[Serializable]
		public class WeightedSpawnPosition
		{
			// Token: 0x04011307 RID: 70407
			public Transform Transform;

			// Token: 0x04011308 RID: 70408
			public float Weight;
		}

		// Token: 0x0200337F RID: 13183
		[CompilerGenerated]
		[Serializable]
		public class Class2710
		{
			// Token: 0x06014884 RID: 84100 RVA: 0x006F1178 File Offset: 0x006EF378
			public WeightedLootPointSpawnPosition method_0(LootPoint_LEGACY.WeightedSpawnPosition x)
			{
				return new WeightedLootPointSpawnPosition(x.Transform.position, x.Transform.rotation.eulerAngles, x.Weight, x.Transform.name);
			}

			// Token: 0x04011309 RID: 70409
			public static readonly LootPoint_LEGACY.Class2710 class2710_0 = new LootPoint_LEGACY.Class2710();

			// Token: 0x0401130A RID: 70410
			public static Func<LootPoint_LEGACY.WeightedSpawnPosition, WeightedLootPointSpawnPosition> func_0;
		}
	}
}
