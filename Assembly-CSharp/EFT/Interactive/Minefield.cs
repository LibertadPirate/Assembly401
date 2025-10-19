using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CE9 RID: 7401
	public class Minefield : BorderZone
	{
		// Token: 0x0600E267 RID: 57959 RVA: 0x0059E08C File Offset: 0x0059C28C
		public override bool IsInTriggerZone(Vector3 global)
		{
			Vector3 vector = base.transform.InverseTransformPoint(global);
			float num = Mathf.Cos((vector.x + vector.z) * this._zoneDistortionPeriod) * this._zoneDistortionPower;
			vector += new Vector3(num, 0f, num);
			Vector3 lossyScale = base.transform.lossyScale;
			return (this._extents.x + vector.x) * lossyScale.x >= this._triggerZoneSettings.x && (this._extents.x - vector.x) * lossyScale.x >= this._triggerZoneSettings.y && (vector.z + this._extents.z) * lossyScale.z >= this._triggerZoneSettings.z && (this._extents.z - vector.z) * lossyScale.z >= this._triggerZoneSettings.w;
		}

		// Token: 0x0600E268 RID: 57960 RVA: 0x0020E995 File Offset: 0x0020CB95
		public override IEnumerator FireCoroutine(IPlayer player)
		{
			IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(player.ProfileId);
			base.InvokePlayerShotEvent(alivePlayerBridgeByProfileID, 0f, true);
			this.method_2(player, true);
			Vector3 position = player.Position;
			float num = UnityEngine.Random.Range(this._minRangeToNextExplosion, this._maxRangeToNextExplosion);
			while (this.TargetedPlayers.Contains(player) && player.HealthController.IsAlive)
			{
				yield return new WaitForSeconds(1f);
				if (this.IsInTriggerZone(player.Position) && this.TargetedPlayers.Contains(player) && Vector3.Distance(position, player.Position) >= num)
				{
					base.InvokePlayerShotEvent(alivePlayerBridgeByProfileID, 0f, true);
					this.method_2(player, false);
					position = player.Position;
				}
			}
			yield break;
		}

		// Token: 0x0600E269 RID: 57961 RVA: 0x0059E188 File Offset: 0x0059C388
		public void method_2(IPlayer player, bool first)
		{
			Vector3 position = player.Position;
			foreach (IPlayer player2 in this.TargetedPlayers.Concat(this.NotTargetedPlayers).ToList<IPlayer>())
			{
				this.method_3(player2, Vector3.Distance(position, player2.Position), first, player != player2);
			}
		}

		// Token: 0x0600E26A RID: 57962 RVA: 0x0059E208 File Offset: 0x0059C408
		public void method_3(IPlayer player, float distance, bool first, bool isCollateral)
		{
			if (isCollateral && distance > this._collateralContusionRange)
			{
				return;
			}
			float num = isCollateral ? Mathf.Clamp(1f - distance / this._collateralContusionRange, 0.2f, 1f) : 1f;
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId);
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.ActiveHealthController.DoContusion(this._contusionDuration * num, this._contusionStrength * num);
			}
			if (isCollateral && distance > this._collateralDamageRange)
			{
				return;
			}
			float num2 = 1f - distance / this._collateralDamageRange;
			IEnumerable<BodyPartCollider> enumerable = isCollateral ? player.PlayerBones.BodyPartColliders.Where(new Func<BodyPartCollider, bool>(this.method_4)) : player.PlayerBones.BodyPartColliders.Where(new Func<BodyPartCollider, bool>(this.method_5));
			enumerable = enumerable.DistinctBy(new Func<BodyPartCollider, EBodyPart>(Minefield.Class2687.class2687_0.method_0)).ToArray<BodyPartCollider>();
			enumerable = enumerable.Randomize<BodyPartCollider>();
			int num3 = (isCollateral || first) ? UnityEngine.Random.Range(2, enumerable.Count<BodyPartCollider>()) : int.MaxValue;
			float num4 = (isCollateral || first) ? this._firstExplosionDamage : this._secondExplosionDamage;
			int num5 = 0;
			foreach (BodyPartCollider bodyPartCollider in enumerable)
			{
				DamageInfoStruct damageInfo = new DamageInfoStruct
				{
					DamageType = EDamageType.Landmine,
					Damage = num4 * num2,
					ArmorDamage = 0.5f,
					StaminaBurnRate = 5f,
					PenetrationPower = 30f,
					Direction = Vector3.zero,
					HitCollider = bodyPartCollider.Collider,
					HitNormal = Vector3.zero,
					HitPoint = Vector3.zero,
					HittedBallisticCollider = bodyPartCollider,
					Player = null,
					IsForwardHit = true
				};
				bodyPartCollider.ApplyHit(damageInfo, ShotIdStruct.EMPTY_SHOT_ID);
				if (++num5 >= num3)
				{
					break;
				}
			}
		}

		// Token: 0x0600E26C RID: 57964 RVA: 0x0020E9AB File Offset: 0x0020CBAB
		[CompilerGenerated]
		public bool method_4(BodyPartCollider x)
		{
			return this._collateralDamageTarget.Contains(x.BodyPartType);
		}

		// Token: 0x0600E26D RID: 57965 RVA: 0x0020E9BE File Offset: 0x0020CBBE
		[CompilerGenerated]
		public bool method_5(BodyPartCollider x)
		{
			return this._explosionTarget.Contains(x.BodyPartType);
		}

		// Token: 0x0400AB12 RID: 43794
		private const float float_1 = 1f;

		// Token: 0x0400AB13 RID: 43795
		[SerializeField]
		private float _zoneDistortionPeriod = 0.21f;

		// Token: 0x0400AB14 RID: 43796
		[SerializeField]
		private float _zoneDistortionPower = 2.5f;

		// Token: 0x0400AB15 RID: 43797
		[SerializeField]
		private float _contusionStrength = 1f;

		// Token: 0x0400AB16 RID: 43798
		[SerializeField]
		private float _contusionDuration = 20f;

		// Token: 0x0400AB17 RID: 43799
		[SerializeField]
		private float _collateralContusionRange = 20f;

		// Token: 0x0400AB18 RID: 43800
		[SerializeField]
		private float _collateralDamageRange = 10f;

		// Token: 0x0400AB19 RID: 43801
		[SerializeField]
		private List<EBodyPart> _explosionTarget = new List<EBodyPart>();

		// Token: 0x0400AB1A RID: 43802
		[SerializeField]
		private List<EBodyPart> _collateralDamageTarget = new List<EBodyPart>();

		// Token: 0x0400AB1B RID: 43803
		[SerializeField]
		private float _firstExplosionDamage = 50f;

		// Token: 0x0400AB1C RID: 43804
		[SerializeField]
		private float _minRangeToNextExplosion = 6f;

		// Token: 0x0400AB1D RID: 43805
		[SerializeField]
		private float _maxRangeToNextExplosion = 10f;

		// Token: 0x0400AB1E RID: 43806
		[SerializeField]
		private float _secondExplosionDamage = 200f;

		// Token: 0x0200335B RID: 13147
		[CompilerGenerated]
		[Serializable]
		public class Class2687
		{
			// Token: 0x060147F1 RID: 83953 RVA: 0x00256921 File Offset: 0x00254B21
			public EBodyPart method_0(BodyPartCollider x)
			{
				return x.BodyPartType;
			}

			// Token: 0x04011273 RID: 70259
			public static readonly Minefield.Class2687 class2687_0 = new Minefield.Class2687();

			// Token: 0x04011274 RID: 70260
			public static Func<BodyPartCollider, EBodyPart> func_0;
		}
	}
}
