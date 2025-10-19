using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D17 RID: 7447
	public class BetterPropagationVolume : MonoBehaviour, IPhysicsTrigger
	{
		// Token: 0x17002769 RID: 10089
		// (get) Token: 0x0600E406 RID: 58374 RVA: 0x0020F9B2 File Offset: 0x0020DBB2
		public string Description { get; } = "BetterPropagationVolume";

		// Token: 0x0600E407 RID: 58375 RVA: 0x0020F9BA File Offset: 0x0020DBBA
		public void Start()
		{
			this.method_1();
			Singleton<BetterAudio>.Instance.RegisterVolume(this);
			base.gameObject.layer = LayerMask.NameToLayer("Triggers");
		}

		// Token: 0x0600E408 RID: 58376 RVA: 0x005A2F74 File Offset: 0x005A1174
		public void OnTriggerEnter(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider)
			{
				playerByCollider.AddVolume(this);
			}
			if (Singleton<GClass1125>.Instantiated && playerByCollider is ClientPlayer)
			{
				Singleton<GClass1125>.Instance.AddPlayerCurrentPropagationVolume(this);
			}
		}

		// Token: 0x0600E409 RID: 58377 RVA: 0x005A2FB8 File Offset: 0x005A11B8
		public void OnTriggerExit(Collider col)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
			if (playerByCollider)
			{
				playerByCollider.RemoveVolume(this);
			}
			if (Singleton<GClass1125>.Instantiated && playerByCollider is ClientPlayer)
			{
				Singleton<GClass1125>.Instance.RemovePlayerCurrentVolume(this);
			}
		}

		// Token: 0x0600E40A RID: 58378 RVA: 0x005A2FFC File Offset: 0x005A11FC
		public EVolumeRelationsMask GetRelation(BetterPropagationVolume volume)
		{
			if (volume == this)
			{
				return this.SelfRelationMask;
			}
			foreach (VolumeConnection volumeConnection in this.Connections)
			{
				if (volumeConnection.Volume == volume)
				{
					return volumeConnection.RelationsMask;
				}
			}
			return EVolumeRelationsMask.NotRelative;
		}

		// Token: 0x0600E40B RID: 58379 RVA: 0x005A3074 File Offset: 0x005A1274
		public float Audibility(Vector3 globalPosition)
		{
			if (!this._decayEnabled)
			{
				return 1f;
			}
			Vector3 localPosition = base.transform.InverseTransformPoint(globalPosition);
			return this.method_0(localPosition);
		}

		// Token: 0x0600E40C RID: 58380 RVA: 0x005A30A4 File Offset: 0x005A12A4
		public float ConnectionAudibility(BetterPropagationVolume volume)
		{
			if (volume == this)
			{
				return 1f;
			}
			foreach (VolumeConnection volumeConnection in this.Connections)
			{
				if (volumeConnection.Volume == volume)
				{
					return volumeConnection.ConnectionAudibility;
				}
			}
			return 1f;
		}

		// Token: 0x0600E40D RID: 58381 RVA: 0x005A3120 File Offset: 0x005A1320
		public bool UseManualAudibilitySettings(BetterPropagationVolume volume)
		{
			foreach (VolumeConnection volumeConnection in this.Connections)
			{
				if (volumeConnection.Volume == volume)
				{
					return volumeConnection.UseManualAudibilitySettings;
				}
			}
			return false;
		}

		// Token: 0x0600E40E RID: 58382 RVA: 0x005A3188 File Offset: 0x005A1388
		public float method_0(Vector3 localPosition)
		{
			Vector3 vector = this.Collider.size / 2f;
			Vector3 lossyScale = base.transform.lossyScale;
			float num = (this.PropagationDistance.x > 0f) ? Mathf.InverseLerp(0f, this.PropagationDistance.x, (vector.x + localPosition.x) * lossyScale.x) : 1f;
			float num2 = (this.PropagationDistance.y > 0f) ? Mathf.InverseLerp(0f, this.PropagationDistance.y, (vector.x - localPosition.x) * lossyScale.x) : 1f;
			float num3 = (this.PropagationDistance.z > 0f) ? Mathf.InverseLerp(0f, this.PropagationDistance.z, (localPosition.z + vector.z) * lossyScale.z) : 1f;
			float num4 = (this.PropagationDistance.w > 0f) ? Mathf.InverseLerp(0f, this.PropagationDistance.w, (vector.z - localPosition.z) * lossyScale.z) : 1f;
			return Mathf.Min(new float[]
			{
				num,
				num2,
				num3,
				num4
			});
		}

		// Token: 0x0600E40F RID: 58383 RVA: 0x005A32E4 File Offset: 0x005A14E4
		public static GStruct437 GetRelationByPosition(Vector3 listenerPosition, Vector3 sourcePosition)
		{
			float audibility = 1f;
			EVolumeRelationsMask evolumeRelationsMask = EVolumeRelationsMask.NotRelative;
			bool flag = false;
			GStruct437 result = new GStruct437
			{
				UseManualAudibilitySettings = false,
				RelationType = EVolumeRelationsMask.NotRelative,
				Audibility = audibility
			};
			BetterPropagationVolume playerCurrentPropagationVolume = Singleton<GClass1125>.Instance.GetPlayerCurrentPropagationVolume();
			if (playerCurrentPropagationVolume == null)
			{
				return result;
			}
			BetterPropagationVolume volumeByPosition = Singleton<GClass1125>.Instance.GetVolumeByPosition(sourcePosition);
			if (volumeByPosition == null)
			{
				return result;
			}
			if (volumeByPosition.IsIsolated || playerCurrentPropagationVolume.IsIsolated)
			{
				evolumeRelationsMask |= EVolumeRelationsMask.Isolated;
			}
			EVolumeRelationsMask relation = playerCurrentPropagationVolume.GetRelation(volumeByPosition);
			audibility = playerCurrentPropagationVolume.ConnectionAudibility(volumeByPosition);
			if (volumeByPosition.SelfRelation == EVolumeRelations.Stairs && playerCurrentPropagationVolume.SelfRelation == EVolumeRelations.Stairs)
			{
				flag = true;
			}
			evolumeRelationsMask |= relation;
			if (flag)
			{
				evolumeRelationsMask = EVolumeRelationsMask.Stairs;
			}
			result.RelationType = evolumeRelationsMask;
			result.Audibility = audibility;
			result.UseManualAudibilitySettings = playerCurrentPropagationVolume.UseManualAudibilitySettings(volumeByPosition);
			return result;
		}

		// Token: 0x0600E410 RID: 58384 RVA: 0x005A33B4 File Offset: 0x005A15B4
		public static GStruct437 GetRelation([CanBeNull] Player player, [CanBeNull] IPlayer sourcePlayer, Vector3 lPosition, Vector3 sPosition)
		{
			List<BetterPropagationVolume> list = (!(player != null) || player.PointOfView != EPointOfView.FirstPerson) ? Singleton<GClass1125>.Instance.GetVolumesByPosition(lPosition) : player.GetPropagationVolume();
			List<BetterPropagationVolume> list2;
			if (list.Count > 0)
			{
				Player player2 = sourcePlayer as Player;
				if (player2 != null)
				{
					list2 = player2.GetPropagationVolume();
				}
				else
				{
					list2 = Singleton<GClass1125>.Instance.GetAdjustedAndIsolatedVolumes(sPosition, list);
				}
			}
			else
			{
				list2 = Singleton<GClass1125>.Instance.GetVolumesByPosition(sPosition);
			}
			float num = 1f;
			EVolumeRelationsMask evolumeRelationsMask = EVolumeRelationsMask.NotRelative;
			bool flag = false;
			for (int i = 0; i < list2.Count; i++)
			{
				BetterPropagationVolume betterPropagationVolume = list2[i];
				if (betterPropagationVolume.IsIsolated)
				{
					evolumeRelationsMask |= EVolumeRelationsMask.Isolated;
				}
				for (int j = 0; j < list.Count; j++)
				{
					BetterPropagationVolume betterPropagationVolume2 = list[j];
					EVolumeRelationsMask relation = betterPropagationVolume2.GetRelation(betterPropagationVolume);
					float num2 = betterPropagationVolume2.ConnectionAudibility(betterPropagationVolume);
					if (betterPropagationVolume.SelfRelation == EVolumeRelations.Stairs && betterPropagationVolume2.SelfRelation == EVolumeRelations.Stairs)
					{
						flag = true;
					}
					if (relation != EVolumeRelationsMask.NotRelative)
					{
						evolumeRelationsMask |= relation;
						float num3 = betterPropagationVolume2.Audibility(lPosition) * betterPropagationVolume.Audibility(sPosition);
						if (num3 >= num)
						{
							num = num3 * num2;
						}
					}
				}
			}
			if (list2.Count < 1)
			{
				for (int k = 0; k < list.Count; k++)
				{
					if (list[k].IsIsolated)
					{
						evolumeRelationsMask |= EVolumeRelationsMask.Isolated;
						break;
					}
				}
			}
			if (flag)
			{
				evolumeRelationsMask = EVolumeRelationsMask.Stairs;
			}
			return new GStruct437
			{
				RelationType = evolumeRelationsMask,
				Audibility = num
			};
		}

		// Token: 0x0600E411 RID: 58385 RVA: 0x0020F9E2 File Offset: 0x0020DBE2
		public void OnDestroy()
		{
			if (Singleton<BetterAudio>.Instance != null)
			{
				Singleton<BetterAudio>.Instance.RemoveVolume(this);
			}
		}

		// Token: 0x0600E412 RID: 58386 RVA: 0x005A3528 File Offset: 0x005A1728
		[ContextMenu("ConvertEnums")]
		public void method_1()
		{
			if (this.SelfRelation == EVolumeRelations.Isolated)
			{
				this.IsIsolated = true;
				this.SelfRelationMask = EVolumeRelationsMask.Self;
			}
			else
			{
				this.SelfRelationMask = (EVolumeRelationsMask)Enum.Parse(typeof(EVolumeRelationsMask), this.SelfRelation.ToString());
			}
			foreach (VolumeConnection volumeConnection in this.Connections)
			{
				volumeConnection.RelationsMask = (EVolumeRelationsMask)Enum.Parse(typeof(EVolumeRelationsMask), volumeConnection.Relations.ToString());
			}
		}

		// Token: 0x1700276A RID: 10090
		// (get) Token: 0x0600E414 RID: 58388 RVA: 0x0020F9FC File Offset: 0x0020DBFC
		// (set) Token: 0x0600E415 RID: 58389 RVA: 0x0020FA04 File Offset: 0x0020DC04
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400AC3D RID: 44093
		public BoxCollider Collider;

		// Token: 0x0400AC3E RID: 44094
		public bool MutuallyExclusive;

		// Token: 0x0400AC3F RID: 44095
		public EVolumeRelations SelfRelation = EVolumeRelations.Connected;

		// Token: 0x0400AC40 RID: 44096
		public bool IsIsolated;

		// Token: 0x0400AC41 RID: 44097
		[Range(0f, 1f)]
		public float SelfOcclusionIntensity = 1f;

		// Token: 0x0400AC42 RID: 44098
		[SerializeField]
		private bool _decayEnabled = true;

		// Token: 0x0400AC43 RID: 44099
		[CompilerGenerated]
		private readonly string string_0;

		// Token: 0x0400AC44 RID: 44100
		[HideInInspector]
		public EVolumeRelationsMask SelfRelationMask;

		// Token: 0x0400AC45 RID: 44101
		public List<VolumeConnection> Connections;

		// Token: 0x0400AC46 RID: 44102
		public Vector4 PropagationDistance = new Vector4(1f, 1f, 1f, 1f);
	}
}
