using System;
using System.Collections;
using System.Collections.Generic;
using Comfort.Common;
using EFT.EnvironmentEffect;
using Systems.Effects;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1F RID: 7455
	public class SniperImitator : MonoBehaviour
	{
		// Token: 0x17002773 RID: 10099
		// (get) Token: 0x0600E451 RID: 58449 RVA: 0x0020FCE6 File Offset: 0x0020DEE6
		public Transform GetRandomSniperPosition
		{
			get
			{
				return this.SniperPositions[UnityEngine.Random.Range(0, this.SniperPositions.Count)];
			}
		}

		// Token: 0x0600E452 RID: 58450 RVA: 0x0020FD04 File Offset: 0x0020DF04
		public SniperImitator(FirearmsEffects firearmsEffects, SniperFiringZone sniperFiringZone, SoundBank soundBank, List<Transform> sniperPositions)
		{
			this.FirearmsEffects = firearmsEffects;
			this.SniperFiringZone = sniperFiringZone;
			this.SoundBank = soundBank;
			this.SniperPositions = sniperPositions;
		}

		// Token: 0x0600E453 RID: 58451 RVA: 0x0020FD29 File Offset: 0x0020DF29
		public void Awake()
		{
			this.SniperFiringZone.PlayerShotEvent += this.method_0;
		}

		// Token: 0x0600E454 RID: 58452 RVA: 0x005A40F4 File Offset: 0x005A22F4
		public void method_0(IPlayerOwner player, BorderZone firingZone, float tMinus, bool willHit)
		{
			if (!this.bool_0)
			{
				this.bool_0 = true;
				this.FirearmsEffects.Init(base.transform);
			}
			Transform getRandomSniperPosition = this.GetRandomSniperPosition;
			Vector3 position = getRandomSniperPosition.position;
			float num = Vector3.Distance(position, player.iPlayer.Position) / this.SniperFiringZone.BulletSpeed;
			getRandomSniperPosition.rotation = Quaternion.LookRotation(player.iPlayer.Position + Vector3.up - position, Vector3.up) * SniperImitator.quaternion_0;
			base.StartCoroutine(this.method_1(tMinus - num, player, position, getRandomSniperPosition.rotation, willHit));
		}

		// Token: 0x0600E455 RID: 58453 RVA: 0x0020FD42 File Offset: 0x0020DF42
		public IEnumerator method_1(float tMinus, IPlayerOwner player, Vector3 sniperPosition, Quaternion sniperRotation, bool willHit)
		{
			float num = CameraClass.Instance.SqrDistance(sniperPosition);
			float num2 = Mathf.Sqrt(num);
			float num3 = num2 / this.SniperFiringZone.BulletSpeed;
			yield return new WaitForSeconds(tMinus - num3);
			this._effectsTransform.SetPositionAndRotation(sniperPosition, sniperRotation);
			if (Singleton<Effects>.Instantiated)
			{
				this.FirearmsEffects.StartFireEffects(true, num);
			}
			if (Singleton<BetterAudio>.Instantiated)
			{
				EOcclusionTest occlusionTest = EOcclusionTest.None;
				EnvironmentManager instance = EnvironmentManager.Instance;
				if (instance != null)
				{
					occlusionTest = ((instance.GetPlayerCurrentEnvironmentType(player.iPlayer.ProfileId) == EnvironmentType.Indoor) ? EOcclusionTest.OneShotPropagation : EOcclusionTest.None);
				}
				MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPointDistant(sniperPosition, this.SoundBank, num2, 1f, 1f, EnvironmentType.Outdoor, occlusionTest, null, true);
			}
			yield return new WaitForSeconds(num3);
			if (willHit)
			{
				Collider collider = player.iPlayer.PlayerBones.BodyPartCollidersDictionary[EBodyPartColliderType.RibcageUp].Collider;
				Transform transform = collider.transform;
				Vector3 normalized = (sniperPosition - transform.position).normalized;
				Vector3 vector = collider.ClosestPoint(transform.position + normalized);
				player.ShotReactions(new DamageInfoStruct
				{
					DamageType = EDamageType.Sniper,
					HitCollider = collider,
					HitNormal = -normalized,
					HitPoint = vector
				}, EBodyPart.Chest);
				Singleton<Effects>.Instance.Emit("Body", vector, normalized);
			}
			if (!player.iPlayer.IsYourPlayer)
			{
				yield break;
			}
			GClass897.SniperZoneShoot(null);
			GClass897.Shoot(new SonicBulletSoundPlayer.GClass898(this.SniperFiringZone.Ammo, sniperPosition, (player.iPlayer.Position - sniperPosition).normalized, CameraClass.Instance.Camera, this.SoundBank.Rolloff, 0f, false));
			yield break;
		}

		// Token: 0x0600E456 RID: 58454 RVA: 0x0020FD76 File Offset: 0x0020DF76
		public void OnDestroy()
		{
			this.SniperFiringZone.PlayerShotEvent -= this.method_0;
		}

		// Token: 0x0400AC6F RID: 44143
		private static readonly Quaternion quaternion_0 = Quaternion.Euler(-90f, 0f, 0f);

		// Token: 0x0400AC70 RID: 44144
		[SerializeField]
		private FirearmsEffects FirearmsEffects;

		// Token: 0x0400AC71 RID: 44145
		[SerializeField]
		private SniperFiringZone SniperFiringZone;

		// Token: 0x0400AC72 RID: 44146
		[SerializeField]
		private SoundBank SoundBank;

		// Token: 0x0400AC73 RID: 44147
		[SerializeField]
		private List<Transform> SniperPositions;

		// Token: 0x0400AC74 RID: 44148
		[SerializeField]
		private Transform _effectsTransform;

		// Token: 0x0400AC75 RID: 44149
		private bool bool_0;
	}
}
