using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Game.Spawning;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CFF RID: 7423
	[ExecuteInEditMode]
	public class Location : MonoBehaviourSingleton<Location>
	{
		// Token: 0x1700273F RID: 10047
		// (get) Token: 0x0600E36E RID: 58222 RVA: 0x0020F345 File Offset: 0x0020D545
		// (set) Token: 0x0600E36F RID: 58223 RVA: 0x0020F34D File Offset: 0x0020D54D
		public LootPoint[] ValidLootPoints { get; set; }

		// Token: 0x17002740 RID: 10048
		// (get) Token: 0x0600E370 RID: 58224 RVA: 0x0020F356 File Offset: 0x0020D556
		// (set) Token: 0x0600E371 RID: 58225 RVA: 0x0020F35E File Offset: 0x0020D55E
		public LootPoint[] EmptyLootPoints { get; set; }

		// Token: 0x17002741 RID: 10049
		// (get) Token: 0x0600E372 RID: 58226 RVA: 0x0020F367 File Offset: 0x0020D567
		// (set) Token: 0x0600E373 RID: 58227 RVA: 0x0020F36F File Offset: 0x0020D56F
		public LootPoint[] DisabledLootPoints { get; set; }

		// Token: 0x17002742 RID: 10050
		// (get) Token: 0x0600E374 RID: 58228 RVA: 0x0020F378 File Offset: 0x0020D578
		// (set) Token: 0x0600E375 RID: 58229 RVA: 0x0020F380 File Offset: 0x0020D580
		public LootPoint[] LootPoints { get; set; }

		// Token: 0x17002743 RID: 10051
		// (get) Token: 0x0600E376 RID: 58230 RVA: 0x0020F389 File Offset: 0x0020D589
		// (set) Token: 0x0600E377 RID: 58231 RVA: 0x0020F391 File Offset: 0x0020D591
		public LootableContainer[] ValidLootableContainers { get; set; }

		// Token: 0x17002744 RID: 10052
		// (get) Token: 0x0600E378 RID: 58232 RVA: 0x0020F39A File Offset: 0x0020D59A
		// (set) Token: 0x0600E379 RID: 58233 RVA: 0x0020F3A2 File Offset: 0x0020D5A2
		public LootableContainer[] EmptyLootableContainers { get; set; }

		// Token: 0x17002745 RID: 10053
		// (get) Token: 0x0600E37A RID: 58234 RVA: 0x0020F3AB File Offset: 0x0020D5AB
		// (set) Token: 0x0600E37B RID: 58235 RVA: 0x0020F3B3 File Offset: 0x0020D5B3
		public LootableContainer[] DisabledLootableContainers { get; set; }

		// Token: 0x17002746 RID: 10054
		// (get) Token: 0x0600E37C RID: 58236 RVA: 0x0020F3BC File Offset: 0x0020D5BC
		// (set) Token: 0x0600E37D RID: 58237 RVA: 0x0020F3C4 File Offset: 0x0020D5C4
		public LootableContainer[] LootableContainers { get; set; }

		// Token: 0x17002747 RID: 10055
		// (get) Token: 0x0600E37E RID: 58238 RVA: 0x0020F3CD File Offset: 0x0020D5CD
		// (set) Token: 0x0600E37F RID: 58239 RVA: 0x0020F3D5 File Offset: 0x0020D5D5
		public SpawnPointMarker[] SpawnPointMarkers { get; set; }

		// Token: 0x17002748 RID: 10056
		// (get) Token: 0x0600E380 RID: 58240 RVA: 0x0020F3DE File Offset: 0x0020D5DE
		// (set) Token: 0x0600E381 RID: 58241 RVA: 0x0020F3E6 File Offset: 0x0020D5E6
		public StationaryWeapon[] Stationary { get; set; }

		// Token: 0x17002749 RID: 10057
		// (get) Token: 0x0600E382 RID: 58242 RVA: 0x0020F3EF File Offset: 0x0020D5EF
		// (set) Token: 0x0600E383 RID: 58243 RVA: 0x0020F3F7 File Offset: 0x0020D5F7
		public GClass1808[] DailyQuestZones { get; set; }

		// Token: 0x1700274A RID: 10058
		// (get) Token: 0x0600E384 RID: 58244 RVA: 0x0020F400 File Offset: 0x0020D600
		// (set) Token: 0x0600E385 RID: 58245 RVA: 0x0020F408 File Offset: 0x0020D608
		public LootableContainersGroup[] LootableContainersGroups { get; set; }

		// Token: 0x0600E386 RID: 58246 RVA: 0x005A14A0 File Offset: 0x0059F6A0
		public void CollectLootPointsData()
		{
			this.Stationary = UnityEngine.Object.FindObjectsOfType<StationaryWeapon>();
			this.SpawnPointMarkers = UnityEngine.Object.FindObjectsOfType<SpawnPointMarker>();
			this.LootPoints = UnityEngine.Object.FindObjectsOfType<LootPoint>();
			this.EmptyLootPoints = this.LootPoints.Where(new Func<LootPoint, bool>(Location.Class2703.class2703_0.method_0)).ToArray<LootPoint>();
			this.DisabledLootPoints = this.LootPoints.Where(new Func<LootPoint, bool>(Location.Class2703.class2703_0.method_1)).ToArray<LootPoint>();
			this.ValidLootPoints = this.LootPoints.Except(this.EmptyLootPoints).Except(this.DisabledLootPoints).ToArray<LootPoint>();
			this.LootableContainers = UnityEngine.Object.FindObjectsOfType<LootableContainer>();
			this.EmptyLootableContainers = this.LootableContainers.Where(new Func<LootableContainer, bool>(Location.Class2703.class2703_0.method_2)).ToArray<LootableContainer>();
			this.DisabledLootableContainers = this.LootableContainers.Where(new Func<LootableContainer, bool>(Location.Class2703.class2703_0.method_3)).ToArray<LootableContainer>();
			this.ValidLootableContainers = this.LootableContainers.Except(this.EmptyLootableContainers).Except(this.DisabledLootableContainers).ToArray<LootableContainer>();
			this.DailyQuestZones = UnityEngine.Object.FindObjectsOfType<TriggerWithId>().Where(new Func<TriggerWithId, bool>(Location.Class2703.class2703_0.method_4)).DistinctBy(new Func<TriggerWithId, int>(Location.Class2703.class2703_0.method_5)).Select(new Func<TriggerWithId, GClass1808>(this.method_0)).ToArray<GClass1808>();
			this.LootableContainersGroups = UnityEngine.Object.FindObjectsOfType<LootableContainersGroup>();
		}

		// Token: 0x0600E388 RID: 58248 RVA: 0x0020F419 File Offset: 0x0020D619
		[CompilerGenerated]
		public GClass1808 method_0(TriggerWithId x)
		{
			return new GClass1808(x.name, this.SceneId);
		}

		// Token: 0x0400ABCA RID: 43978
		public string SceneId;

		// Token: 0x0400ABCB RID: 43979
		[CompilerGenerated]
		private LootPoint[] lootPoint_0;

		// Token: 0x0400ABCC RID: 43980
		[CompilerGenerated]
		private LootPoint[] lootPoint_1;

		// Token: 0x0400ABCD RID: 43981
		[CompilerGenerated]
		private LootPoint[] lootPoint_2;

		// Token: 0x0400ABCE RID: 43982
		[CompilerGenerated]
		private LootPoint[] lootPoint_3;

		// Token: 0x0400ABCF RID: 43983
		[CompilerGenerated]
		private LootableContainer[] lootableContainer_0;

		// Token: 0x0400ABD0 RID: 43984
		[CompilerGenerated]
		private LootableContainer[] lootableContainer_1;

		// Token: 0x0400ABD1 RID: 43985
		[CompilerGenerated]
		private LootableContainer[] lootableContainer_2;

		// Token: 0x0400ABD2 RID: 43986
		[CompilerGenerated]
		private LootableContainer[] lootableContainer_3;

		// Token: 0x0400ABD3 RID: 43987
		[CompilerGenerated]
		private SpawnPointMarker[] spawnPointMarker_0;

		// Token: 0x0400ABD4 RID: 43988
		[CompilerGenerated]
		private StationaryWeapon[] stationaryWeapon_0;

		// Token: 0x0400ABD5 RID: 43989
		[CompilerGenerated]
		private GClass1808[] gclass1808_0;

		// Token: 0x0400ABD6 RID: 43990
		[CompilerGenerated]
		private LootableContainersGroup[] lootableContainersGroup_0;

		// Token: 0x02003377 RID: 13175
		[CompilerGenerated]
		[Serializable]
		public class Class2703
		{
			// Token: 0x06014865 RID: 84069 RVA: 0x00256D4B File Offset: 0x00254F4B
			public bool method_0(LootPoint point)
			{
				return point.SelectedFilters.Length == 0;
			}

			// Token: 0x06014866 RID: 84070 RVA: 0x00256D57 File Offset: 0x00254F57
			public bool method_1(LootPoint point)
			{
				return !point.Enabled;
			}

			// Token: 0x06014867 RID: 84071 RVA: 0x00256D62 File Offset: 0x00254F62
			public bool method_2(LootableContainer x)
			{
				return string.IsNullOrEmpty(x.Template);
			}

			// Token: 0x06014868 RID: 84072 RVA: 0x00256D6F File Offset: 0x00254F6F
			public bool method_3(LootableContainer x)
			{
				return !x.enabled;
			}

			// Token: 0x06014869 RID: 84073 RVA: 0x00256D7A File Offset: 0x00254F7A
			public bool method_4(TriggerWithId x)
			{
				return GClass1808.IsDailyQuestZone(x.name);
			}

			// Token: 0x0601486A RID: 84074 RVA: 0x00256D87 File Offset: 0x00254F87
			public int method_5(TriggerWithId x)
			{
				return x.gameObject.GetInstanceID();
			}

			// Token: 0x040112F0 RID: 70384
			public static readonly Location.Class2703 class2703_0 = new Location.Class2703();

			// Token: 0x040112F1 RID: 70385
			public static Func<LootPoint, bool> func_0;

			// Token: 0x040112F2 RID: 70386
			public static Func<LootPoint, bool> func_1;

			// Token: 0x040112F3 RID: 70387
			public static Func<LootableContainer, bool> func_2;

			// Token: 0x040112F4 RID: 70388
			public static Func<LootableContainer, bool> func_3;

			// Token: 0x040112F5 RID: 70389
			public static Func<TriggerWithId, bool> func_4;

			// Token: 0x040112F6 RID: 70390
			public static Func<TriggerWithId, int> func_5;
		}
	}
}
