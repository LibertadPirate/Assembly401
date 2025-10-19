using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F27 RID: 3879
	public class BotsSmokesVisionSystem
	{
		// Token: 0x060078C3 RID: 30915 RVA: 0x004626DC File Offset: 0x004608DC
		public BotsSmokesVisionSystem(BotsClass botsList, AICoversData coversData)
		{
			this.BotsList = botsList;
			this.CoversData = coversData;
		}

		// Token: 0x060078C4 RID: 30916 RVA: 0x00462738 File Offset: 0x00460938
		public void TryAddGrenade(int id, Vector3 position)
		{
			BotsSmokesVisionSystem.Class1094 @class = new BotsSmokesVisionSystem.Class1094();
			@class.id = id;
			if (this.ActiveSmokes.Exists(new Predicate<BotsSmokesVisionSystem.Class1093>(@class.method_0)))
			{
				return;
			}
			Throwable throwable;
			if (Singleton<GameWorld>.Instance.Grenades.TryGetByKey(@class.id, out throwable))
			{
				SmokeGrenade smokeGrenade = (SmokeGrenade)throwable;
				smokeGrenade.EmissionEnd = (Action<Grenade>)Delegate.Combine(smokeGrenade.EmissionEnd, new Action<Grenade>(this.method_0));
				this.ActiveSmokes.Add(new BotsSmokesVisionSystem.Class1093(@class.id, position));
			}
		}

		// Token: 0x060078C5 RID: 30917 RVA: 0x004627C4 File Offset: 0x004609C4
		public void method_0(Grenade obj)
		{
			SmokeGrenade smokeGrenade = (SmokeGrenade)obj;
			smokeGrenade.EmissionEnd = (Action<Grenade>)Delegate.Remove(smokeGrenade.EmissionEnd, new Action<Grenade>(this.method_0));
			for (int i = this.ActiveSmokes.Count - 1; i >= 0; i--)
			{
				if (this.ActiveSmokes[i].Id == obj.Id)
				{
					this.ActiveSmokes.RemoveAt(i);
				}
			}
		}

		// Token: 0x060078C6 RID: 30918 RVA: 0x00462838 File Offset: 0x00460A38
		public bool IsRayIntersectAnySmoke(Vector3 from, Vector3 to, [CanBeNull] out SphereCollider hitCollider, out Vector3 intersectionPoint, out int grenadesAlongWayCount)
		{
			hitCollider = null;
			List<BotsSmokesVisionSystem.Class1093> list = this.method_2(from, to);
			grenadesAlongWayCount = list.Count;
			if (list.Count == 0)
			{
				intersectionPoint = Vector3.zero;
				return false;
			}
			foreach (BotsSmokesVisionSystem.Class1093 @class in list)
			{
				if (BotsSmokesVisionSystem.smethod_0(from, to, @class.WorldPosition, @class.WorldRadiusSqr, out intersectionPoint))
				{
					Throwable throwable;
					if (Singleton<GameWorld>.Instance.Grenades.TryGetByKey(@class.Id, out throwable))
					{
						hitCollider = ((SmokeGrenade)throwable).Area;
						return true;
					}
					return false;
				}
			}
			intersectionPoint = Vector3.zero;
			return false;
		}

		// Token: 0x060078C7 RID: 30919 RVA: 0x00462904 File Offset: 0x00460B04
		public void Update()
		{
			if (Time.time < this.NextUpdateTime)
			{
				return;
			}
			this.NextUpdateTime = Time.time + 1f - UnityEngine.Random.Range(0f, 0.2f);
			if (this.ActiveSmokes.Count == 0)
			{
				this.AffectedVoxelsMap.Clear();
				foreach (BotOwner botOwner in this.BotsList.BotOwners)
				{
					int id = botOwner.Id;
					HashSet<int> hashSet;
					if (this.BotsInSmokes.TryGetValue(id, out hashSet))
					{
						foreach (int throwableId in hashSet)
						{
							botOwner.SmokeGrenade.SmokeExit(throwableId);
						}
						if (hashSet.Count == 0)
						{
							this.BotsInSmokes.Remove(id);
						}
					}
				}
			}
			this.AffectedVoxelsMap.Clear();
			int i = this.ActiveSmokes.Count - 1;
			while (i >= 0)
			{
				BotsSmokesVisionSystem.Class1093 @class = this.ActiveSmokes[i];
				Throwable throwable;
				if (!Singleton<GameWorld>.Instance.Grenades.TryGetByKey(@class.Id, out throwable))
				{
					this.ActiveSmokes.RemoveAt(i);
					using (Dictionary<Vector3Int, HashSet<BotsSmokesVisionSystem.Class1093>>.Enumerator enumerator3 = this.AffectedVoxelsMap.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<Vector3Int, HashSet<BotsSmokesVisionSystem.Class1093>> keyValuePair = enumerator3.Current;
							keyValuePair.Value.Remove(@class);
						}
						goto IL_215;
					}
					goto IL_178;
				}
				goto IL_178;
				IL_215:
				i--;
				continue;
				IL_178:
				SphereCollider area = ((SmokeGrenade)throwable).Area;
				Vector3 lossyScale = area.transform.lossyScale;
				@class.WorldPosition = area.bounds.center;
				@class.WorldRadius = area.radius * Mathf.Abs(Mathf.Max(new float[]
				{
					lossyScale.x,
					lossyScale.y,
					lossyScale.z
				}));
				@class.WorldRadiusSqr = @class.WorldRadius * @class.WorldRadius;
				this.method_3(@class, area.bounds);
				this.method_1(@class);
				goto IL_215;
			}
		}

		// Token: 0x060078C8 RID: 30920 RVA: 0x00462B5C File Offset: 0x00460D5C
		public void method_1(BotsSmokesVisionSystem.Class1093 grenadeData)
		{
			foreach (BotOwner botOwner in this.BotsList.BotOwners)
			{
				int id = botOwner.Id;
				HashSet<int> hashSet2;
				if (botOwner.Position.SqrDistance(grenadeData.WorldPosition) <= grenadeData.WorldRadiusSqr)
				{
					HashSet<int> hashSet;
					if (!this.BotsInSmokes.TryGetValue(id, out hashSet))
					{
						hashSet = new HashSet<int>();
						this.BotsInSmokes[id] = hashSet;
					}
					if (hashSet.Add(grenadeData.Id))
					{
						botOwner.SmokeGrenade.SmokeEnter(grenadeData.Id);
					}
				}
				else if (this.BotsInSmokes.TryGetValue(id, out hashSet2) && hashSet2.Remove(grenadeData.Id))
				{
					botOwner.SmokeGrenade.SmokeExit(grenadeData.Id);
					if (hashSet2.Count == 0)
					{
						this.BotsInSmokes.Remove(id);
					}
				}
			}
		}

		// Token: 0x060078C9 RID: 30921 RVA: 0x00462C60 File Offset: 0x00460E60
		public static bool smethod_0(Vector3 segmentStart, Vector3 segmentEnd, Vector3 sphereCenter, float sphereRadiusSqr, out Vector3 hitPoint)
		{
			Vector3 vector = segmentEnd - segmentStart;
			Vector3 lhs = sphereCenter - segmentStart;
			float sqrMagnitude = vector.sqrMagnitude;
			if (sqrMagnitude < Mathf.Epsilon)
			{
				hitPoint = segmentStart;
				return (segmentStart - sphereCenter).sqrMagnitude <= sphereRadiusSqr;
			}
			float num = Vector3.Dot(lhs, vector) / sqrMagnitude;
			num = Mathf.Clamp01(num);
			Vector3 vector2 = segmentStart + vector * num;
			hitPoint = vector2;
			return (vector2 - sphereCenter).sqrMagnitude <= sphereRadiusSqr;
		}

		// Token: 0x060078CA RID: 30922 RVA: 0x00462CEC File Offset: 0x00460EEC
		public List<BotsSmokesVisionSystem.Class1093> method_2(Vector3 from, Vector3 to)
		{
			this.SmokeGrenadesAlongRayBuffer.Clear();
			if (this.AffectedVoxelsMap.Count == 0)
			{
				return this.SmokeGrenadesAlongRayBuffer;
			}
			Vector3 a = to - from;
			float magnitude = a.magnitude;
			GClass855.NormalizeFastSelf(ref a);
			Vector3Int indexes = this.CoversData.GetIndexes(from);
			Vector3Int indexes2 = this.CoversData.GetIndexes(to);
			if (indexes == indexes2)
			{
				HashSet<BotsSmokesVisionSystem.Class1093> collection;
				if (this.AffectedVoxelsMap.TryGetValue(indexes, out collection))
				{
					this.SmokeGrenadesAlongRayBuffer.AddRange(collection);
				}
				return this.SmokeGrenadesAlongRayBuffer;
			}
			List<NavGraphVoxelSimple> voxelesExtended = this.CoversData.GetVoxelesExtended(indexes.x, indexes.y, indexes.z, 1, false);
			List<NavGraphVoxelSimple> voxelesExtended2 = this.CoversData.GetVoxelesExtended(indexes2.x, indexes2.y, indexes2.z, 1, false);
			Vector3Int key = default(Vector3Int);
			for (int i = 0; i < voxelesExtended.Count; i++)
			{
				NavGraphVoxelSimple navGraphVoxelSimple = voxelesExtended[i];
				indexes.Set((int)navGraphVoxelSimple.IndexX, (int)navGraphVoxelSimple.IndexY, (int)navGraphVoxelSimple.IndexZ);
				HashSet<BotsSmokesVisionSystem.Class1093> collection2;
				if (this.AffectedVoxelsMap.TryGetValue(key, out collection2))
				{
					this.SmokeGrenadesAlongRayBuffer.AddRange(collection2);
				}
			}
			for (int j = 0; j < voxelesExtended2.Count; j++)
			{
				NavGraphVoxelSimple navGraphVoxelSimple2 = voxelesExtended2[j];
				indexes.Set((int)navGraphVoxelSimple2.IndexX, (int)navGraphVoxelSimple2.IndexY, (int)navGraphVoxelSimple2.IndexZ);
				HashSet<BotsSmokesVisionSystem.Class1093> collection3;
				if (this.AffectedVoxelsMap.TryGetValue(indexes, out collection3))
				{
					this.SmokeGrenadesAlongRayBuffer.AddRange(collection3);
				}
			}
			for (float num = 0f; num <= magnitude + Mathf.Epsilon; num += 10f)
			{
				indexes = this.CoversData.GetIndexes(from + a * num);
				HashSet<BotsSmokesVisionSystem.Class1093> collection4;
				if (this.AffectedVoxelsMap.TryGetValue(indexes, out collection4))
				{
					this.SmokeGrenadesAlongRayBuffer.AddRange(collection4);
				}
			}
			return this.SmokeGrenadesAlongRayBuffer;
		}

		// Token: 0x060078CB RID: 30923 RVA: 0x00462ED8 File Offset: 0x004610D8
		public void method_3(BotsSmokesVisionSystem.Class1093 grenadeData, Bounds bounds)
		{
			if (bounds.extents == Vector3.zero)
			{
				bounds.size = Vector3.one * grenadeData.WorldRadius;
			}
			Vector3Int indexes = this.CoversData.GetIndexes(bounds.center);
			this.method_4(grenadeData, indexes);
			Vector3[] array = this.method_5(bounds);
			for (int i = 0; i < array.Length; i++)
			{
				this.method_4(grenadeData, this.CoversData.GetIndexes(array[i]));
			}
		}

		// Token: 0x060078CC RID: 30924 RVA: 0x00462F5C File Offset: 0x0046115C
		public void method_4(BotsSmokesVisionSystem.Class1093 grenadeData, Vector3Int affectedVoxelIdx)
		{
			HashSet<BotsSmokesVisionSystem.Class1093> hashSet;
			if (!this.AffectedVoxelsMap.TryGetValue(affectedVoxelIdx, out hashSet))
			{
				hashSet = new HashSet<BotsSmokesVisionSystem.Class1093>();
				this.AffectedVoxelsMap[affectedVoxelIdx] = hashSet;
			}
			hashSet.Add(grenadeData);
		}

		// Token: 0x060078CD RID: 30925 RVA: 0x00462F94 File Offset: 0x00461194
		public Vector3[] method_5(Bounds bounds)
		{
			Vector3 center = bounds.center;
			Vector3 extents = bounds.extents;
			this.BoundsExtendsBuffer[0] = center + new Vector3(0f, extents.y, 0f);
			this.BoundsExtendsBuffer[1] = center + new Vector3(0f, -extents.y, 0f);
			this.BoundsExtendsBuffer[2] = center + new Vector3(0f, 0f, extents.z);
			this.BoundsExtendsBuffer[3] = center + new Vector3(0f, 0f, -extents.z);
			this.BoundsExtendsBuffer[4] = center + new Vector3(-extents.x, 0f, 0f);
			this.BoundsExtendsBuffer[5] = center + new Vector3(extents.x, 0f, 0f);
			return this.BoundsExtendsBuffer;
		}

		// Token: 0x04006611 RID: 26129
		[NonSerialized]
		public const float UPDATE_INTERVAL = 1f;

		// Token: 0x04006612 RID: 26130
		[NonSerialized]
		public BotsClass BotsList;

		// Token: 0x04006613 RID: 26131
		[NonSerialized]
		public AICoversData CoversData;

		// Token: 0x04006614 RID: 26132
		[NonSerialized]
		public List<BotsSmokesVisionSystem.Class1093> ActiveSmokes = new List<BotsSmokesVisionSystem.Class1093>();

		// Token: 0x04006615 RID: 26133
		[NonSerialized]
		public Dictionary<Vector3Int, HashSet<BotsSmokesVisionSystem.Class1093>> AffectedVoxelsMap = new Dictionary<Vector3Int, HashSet<BotsSmokesVisionSystem.Class1093>>();

		// Token: 0x04006616 RID: 26134
		[NonSerialized]
		public Dictionary<int, HashSet<int>> BotsInSmokes = new Dictionary<int, HashSet<int>>();

		// Token: 0x04006617 RID: 26135
		[NonSerialized]
		public List<BotsSmokesVisionSystem.Class1093> SmokeGrenadesAlongRayBuffer = new List<BotsSmokesVisionSystem.Class1093>();

		// Token: 0x04006618 RID: 26136
		[NonSerialized]
		public Vector3[] BoundsExtendsBuffer = new Vector3[6];

		// Token: 0x04006619 RID: 26137
		[NonSerialized]
		public float NextUpdateTime;

		// Token: 0x0200288A RID: 10378
		public class Class1093 : IEquatable<BotsSmokesVisionSystem.Class1093>
		{
			// Token: 0x0601208C RID: 73868 RVA: 0x0067A7D8 File Offset: 0x006789D8
			public Class1093(int id, Vector3 worldPosition)
			{
				this.Id = id;
				float worldRadiusSqr = 0f;
				float worldRadius = 0f;
				this.WorldRadiusSqr = worldRadiusSqr;
				this.WorldRadius = worldRadius;
				this.WorldPosition = worldPosition;
			}

			// Token: 0x0601208D RID: 73869 RVA: 0x0023C02F File Offset: 0x0023A22F
			public bool Equals(BotsSmokesVisionSystem.Class1093 other)
			{
				return other != null && this.Id == other.Id;
			}

			// Token: 0x0601208E RID: 73870 RVA: 0x0067A814 File Offset: 0x00678A14
			public override bool Equals(object obj)
			{
				BotsSmokesVisionSystem.Class1093 @class = obj as BotsSmokesVisionSystem.Class1093;
				return @class != null && this.Equals(@class);
			}

			// Token: 0x0601208F RID: 73871 RVA: 0x0023C044 File Offset: 0x0023A244
			public override int GetHashCode()
			{
				return this.Id;
			}

			// Token: 0x0400E8EB RID: 59627
			public readonly int Id;

			// Token: 0x0400E8EC RID: 59628
			public float WorldRadius;

			// Token: 0x0400E8ED RID: 59629
			public float WorldRadiusSqr;

			// Token: 0x0400E8EE RID: 59630
			public Vector3 WorldPosition;
		}

		// Token: 0x0200288B RID: 10379
		[CompilerGenerated]
		public class Class1094
		{
			// Token: 0x06012091 RID: 73873 RVA: 0x0023C054 File Offset: 0x0023A254
			public bool method_0(BotsSmokesVisionSystem.Class1093 data)
			{
				return data.Id == this.id;
			}

			// Token: 0x0400E8EF RID: 59631
			public int id;
		}
	}
}
