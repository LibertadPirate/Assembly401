using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JsonType;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D04 RID: 7428
	[DisallowMultipleComponent]
	[RequireComponent(typeof(LootPointViewer))]
	public class LootPoint : MonoBehaviour
	{
		// Token: 0x0600E39C RID: 58268 RVA: 0x0020F527 File Offset: 0x0020D727
		public void OnValidate()
		{
			if (string.IsNullOrEmpty(this.Id))
			{
				this.GenerateGUID();
			}
		}

		// Token: 0x0600E39D RID: 58269 RVA: 0x005A1918 File Offset: 0x0059FB18
		public void GenerateGUID()
		{
			this.Id = Guid.NewGuid().ToString();
		}

		// Token: 0x0600E39E RID: 58270 RVA: 0x0020F53C File Offset: 0x0020D73C
		public string method_0()
		{
			return base.gameObject.name + " [" + this.Id + "]";
		}

		// Token: 0x1700274D RID: 10061
		// (get) Token: 0x0600E39F RID: 58271 RVA: 0x0020F55E File Offset: 0x0020D75E
		public string[] SelectedFilters
		{
			get
			{
				if (this.Mode != LootPointMode.LootSets)
				{
					return this._filterInclusive;
				}
				return this.String_0;
			}
		}

		// Token: 0x1700274E RID: 10062
		// (get) Token: 0x0600E3A0 RID: 58272 RVA: 0x0020F575 File Offset: 0x0020D775
		public List<GroupLootPoint> GroupPositions
		{
			get
			{
				return this._groupPositions;
			}
		}

		// Token: 0x1700274F RID: 10063
		// (get) Token: 0x0600E3A1 RID: 58273 RVA: 0x0020F57D File Offset: 0x0020D77D
		public bool IsGroupPosition
		{
			get
			{
				return this._groupPositions.Count > 0;
			}
		}

		// Token: 0x17002750 RID: 10064
		// (get) Token: 0x0600E3A2 RID: 58274 RVA: 0x0020F58D File Offset: 0x0020D78D
		public string[] String_0
		{
			get
			{
				return this._lootSets.SelectMany(new Func<string, IEnumerable<string>>(LootPoint.Class2705.class2705_0.method_0)).ToArray<string>();
			}
		}

		// Token: 0x0600E3A3 RID: 58275 RVA: 0x005A1940 File Offset: 0x0059FB40
		public LootPointParameters AsLootPointParameters()
		{
			LootPointParameters lootPointParameters = new LootPointParameters();
			lootPointParameters.Id = this.method_0();
			lootPointParameters.Enabled = this.Enabled;
			lootPointParameters.useGravity = this.UseGravity;
			lootPointParameters.randomRotation = this.RandomRotation;
			lootPointParameters.ChanceModifier = this.ChanceModifier;
			lootPointParameters.IsAlwaysSpawn = this.IsAlwaysSpawn;
			lootPointParameters.Rarity = this.Rarity;
			lootPointParameters.LootSets = ((this.Mode == LootPointMode.LootSets) ? this._lootSets.ToArray() : null);
			lootPointParameters.FilterInclusive = ((this.Mode == LootPointMode.Filters) ? this._filterInclusive : null);
			lootPointParameters.Position = ClassVector3.FromUnityVector3(base.transform.position);
			lootPointParameters.Rotation = ClassVector3.FromUnityVector3(base.transform.rotation.eulerAngles);
			WeightedLootPointSpawnPosition[] groupPositions;
			if (!this.IsGroupPosition)
			{
				groupPositions = null;
			}
			else
			{
				groupPositions = this._groupPositions.Select(new Func<GroupLootPoint, WeightedLootPointSpawnPosition>(LootPoint.Class2705.class2705_0.method_1)).ToArray<WeightedLootPointSpawnPosition>();
			}
			lootPointParameters.GroupPositions = groupPositions;
			lootPointParameters.IsStatic = false;
			lootPointParameters.IsContainer = false;
			LootPointParameters lootPointParameters2 = lootPointParameters;
			if (lootPointParameters2.FilterInclusive != null)
			{
				lootPointParameters2.FilterInclusive = lootPointParameters2.FilterInclusive.Except(new string[]
				{
					"57347cf924597744902c94a2",
					"55801d994bdc2dac148b458c"
				}).ToArray<string>();
			}
			return lootPointParameters2;
		}

		// Token: 0x0600E3A4 RID: 58276 RVA: 0x005A1A94 File Offset: 0x0059FC94
		public void ApplyLootPointParameters(LootPointParameters parameters)
		{
			this.Enabled = parameters.Enabled;
			this.UseGravity = parameters.useGravity;
			this.RandomRotation = parameters.randomRotation;
			this.ChanceModifier = parameters.ChanceModifier;
			this.Rarity = parameters.Rarity;
			string[] lootSets = parameters.LootSets;
			this._lootSets = ((lootSets != null) ? lootSets.ToList<string>() : null);
			string[] filterInclusive = parameters.FilterInclusive;
			this._filterInclusive = ((filterInclusive != null) ? filterInclusive.ToArray<string>() : null);
			this.Mode = ((parameters.LootSets == null || parameters.LootSets.Length == 0) ? LootPointMode.Filters : LootPointMode.LootSets);
			base.transform.position = parameters.Position.ToUnityVector3();
			base.transform.rotation = Quaternion.Euler(parameters.Rotation.ToUnityVector3());
			if (parameters.GroupPositions != null)
			{
				foreach (WeightedLootPointSpawnPosition parameters2 in parameters.GroupPositions)
				{
					this.method_1().ApplyParameters(parameters2);
				}
			}
			this.method_2();
		}

		// Token: 0x0600E3A5 RID: 58277 RVA: 0x0020F5BE File Offset: 0x0020D7BE
		public bool IsLootSetSelected(string id)
		{
			return this._lootSets.Contains(id);
		}

		// Token: 0x0600E3A6 RID: 58278 RVA: 0x0020F5CC File Offset: 0x0020D7CC
		public void AddLootSet(string id)
		{
			if (this._lootSets.Contains(id))
			{
				return;
			}
			this._lootSets.Add(id);
			this.method_2();
		}

		// Token: 0x0600E3A7 RID: 58279 RVA: 0x0020F5EF File Offset: 0x0020D7EF
		public void RemoveLootSet(string id)
		{
			this._lootSets.Remove(id);
			this.method_2();
		}

		// Token: 0x0600E3A8 RID: 58280 RVA: 0x0020F604 File Offset: 0x0020D804
		public void ClearLootSets()
		{
			this._lootSets.Clear();
			this.method_2();
		}

		// Token: 0x0600E3A9 RID: 58281 RVA: 0x0020F617 File Offset: 0x0020D817
		public void SetSelectedFilters(string[] selectedFilters)
		{
			this._filterInclusive = selectedFilters;
			this.method_2();
		}

		// Token: 0x0600E3AA RID: 58282 RVA: 0x005A1B8C File Offset: 0x0059FD8C
		public void AddGroupPoint()
		{
			GroupLootPoint groupLootPoint = this.method_1();
			groupLootPoint.Weight = 1f;
			this._groupPositions.Add(groupLootPoint);
		}

		// Token: 0x0600E3AB RID: 58283 RVA: 0x005A1BB8 File Offset: 0x0059FDB8
		public GroupLootPoint method_1()
		{
			return new GameObject(string.Format("groupPoint[{0}]", this._groupPositions.Count))
			{
				transform = 
				{
					parent = base.transform,
					localPosition = Vector3.zero
				}
			}.AddComponent<GroupLootPoint>();
		}

		// Token: 0x0600E3AC RID: 58284 RVA: 0x0020F626 File Offset: 0x0020D826
		public void RemoveGroupPoint(GroupLootPoint point)
		{
			this._groupPositions.Remove(point);
			UnityEngine.Object.DestroyImmediate(point.gameObject);
		}

		// Token: 0x0600E3AD RID: 58285 RVA: 0x005A1C0C File Offset: 0x0059FE0C
		public void RandomizeRotation()
		{
			int num = UnityEngine.Random.Range(0, 360);
			base.transform.rotation = Quaternion.Euler(new Vector3(0f, (float)num, 0f));
		}

		// Token: 0x0600E3AE RID: 58286 RVA: 0x0020F640 File Offset: 0x0020D840
		public void method_2()
		{
		}

		// Token: 0x0600E3AF RID: 58287 RVA: 0x005A1C48 File Offset: 0x0059FE48
		public void OnDrawGizmos()
		{
			foreach (Component component in this._groupPositions)
			{
				Color color = Gizmos.color;
				Gizmos.color = Color.magenta;
				Vector3 position = component.transform.position;
				Gizmos.DrawWireCube(position, Vector3.one / 3f);
				Gizmos.DrawLine(base.transform.position, position);
				Gizmos.color = color;
			}
		}

		// Token: 0x0400ABF6 RID: 44022
		public LootPointMode Mode;

		// Token: 0x0400ABF7 RID: 44023
		public string Id;

		// Token: 0x0400ABF8 RID: 44024
		public bool Enabled = true;

		// Token: 0x0400ABF9 RID: 44025
		public bool UseGravity = true;

		// Token: 0x0400ABFA RID: 44026
		public bool RandomRotation = true;

		// Token: 0x0400ABFB RID: 44027
		public float ChanceModifier;

		// Token: 0x0400ABFC RID: 44028
		public bool IsAlwaysSpawn;

		// Token: 0x0400ABFD RID: 44029
		public ELootRarity Rarity;

		// Token: 0x0400ABFE RID: 44030
		[SerializeField]
		private List<string> _lootSets = new List<string>();

		// Token: 0x0400ABFF RID: 44031
		[SerializeField]
		private string[] _filterInclusive = Array.Empty<string>();

		// Token: 0x0400AC00 RID: 44032
		[SerializeField]
		private List<GroupLootPoint> _groupPositions = new List<GroupLootPoint>();

		// Token: 0x02003379 RID: 13177
		[CompilerGenerated]
		[Serializable]
		public class Class2705
		{
			// Token: 0x0601486F RID: 84079 RVA: 0x00256DC3 File Offset: 0x00254FC3
			public IEnumerable<string> method_0(string lootSet)
			{
				return GClass662<GClass664>.Instance.LootSetsPerId[lootSet].FilterInclusive;
			}

			// Token: 0x06014870 RID: 84080 RVA: 0x00256DDA File Offset: 0x00254FDA
			public WeightedLootPointSpawnPosition method_1(GroupLootPoint position)
			{
				return position.AsWeightedLootPointSpawnPosition();
			}

			// Token: 0x040112F8 RID: 70392
			public static readonly LootPoint.Class2705 class2705_0 = new LootPoint.Class2705();

			// Token: 0x040112F9 RID: 70393
			public static Func<string, IEnumerable<string>> func_0;

			// Token: 0x040112FA RID: 70394
			public static Func<GroupLootPoint, WeightedLootPointSpawnPosition> func_1;
		}
	}
}
