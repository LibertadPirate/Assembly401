using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.Vehicle;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CF4 RID: 7412
	public class SniperFiringZone : BorderZone
	{
		// Token: 0x17002702 RID: 9986
		// (get) Token: 0x0600E2A2 RID: 58018 RVA: 0x0059EBFC File Offset: 0x0059CDFC
		public AmmoItemClass Ammo
		{
			get
			{
				AmmoItemClass result;
				if ((result = this.ammoItemClass) == null)
				{
					result = (this.ammoItemClass = (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this._ammoTemplate, null));
				}
				return result;
			}
		}

		// Token: 0x17002703 RID: 9987
		// (get) Token: 0x0600E2A3 RID: 58019 RVA: 0x0020EBE5 File Offset: 0x0020CDE5
		public float BulletSpeed
		{
			get
			{
				return this.Ammo.InitialSpeed;
			}
		}

		// Token: 0x17002704 RID: 9988
		// (get) Token: 0x0600E2A4 RID: 58020 RVA: 0x0020EBF2 File Offset: 0x0020CDF2
		public float Single_0
		{
			get
			{
				return (float)this.Ammo.Damage;
			}
		}

		// Token: 0x0600E2A5 RID: 58021 RVA: 0x0020EC00 File Offset: 0x0020CE00
		public bool method_2(IPlayer player)
		{
			return player.HealthController.IsAlive && (this._playersWithImmuneToFire == null || !this._playersWithImmuneToFire.IsPlayerImmuneForFire(player.ProfileId));
		}

		// Token: 0x0600E2A6 RID: 58022 RVA: 0x0020EC35 File Offset: 0x0020CE35
		public bool method_3(IPlayer player)
		{
			return player.AIData != null && player.AIData.IsAI && player.AIData.BotOwner.Settings.FileSettings.Mind.SNIPER_FIRE_IMMUNE;
		}

		// Token: 0x0600E2A7 RID: 58023 RVA: 0x0059EC40 File Offset: 0x0059CE40
		public bool method_4(IPlayer player)
		{
			BTRPassenger btrpassenger;
			return BTRControllerClass.Instance != null && !(BTRControllerClass.Instance.BtrVehicle == null) && BTRControllerClass.Instance.BtrVehicle.IsPassenger(player, out btrpassenger);
		}

		// Token: 0x0600E2A8 RID: 58024 RVA: 0x0020EC6D File Offset: 0x0020CE6D
		public override IEnumerator FireCoroutine(IPlayer player)
		{
			bool flag = true;
			int num = 0;
			while (this.TargetedPlayers.Contains(player) && this.method_2(player) && !this.method_3(player) && !this.method_4(player))
			{
				bool flag2 = this.IsInTriggerZone(player.Position);
				float num2 = flag ? this._firstShotHitProbability : (flag2 ? this._triggerZoneHitProbability : this._bufferZoneHitProbability);
				bool flag3 = UnityEngine.Random.Range(0f, 1f) <= num2;
				IPlayerOwner alivePlayerBridgeByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(player.ProfileId);
				base.InvokePlayerShotEvent(alivePlayerBridgeByProfileID, 2f, flag3);
				num = (flag2 ? (num + 1) : 0);
				yield return new WaitForSeconds(2f);
				if (flag3)
				{
					this.Shoot(player, flag2, flag, num > this._becomeLethalIfShotsCountExceed);
				}
				flag = false;
				yield return new WaitForSeconds(this._shotFrequency - 2f);
			}
			yield break;
		}

		// Token: 0x0600E2A9 RID: 58025 RVA: 0x0059EC7C File Offset: 0x0059CE7C
		public virtual void Shoot(IPlayer player, bool isInTriggerZone, bool first, bool lethal)
		{
			if (player == null || !this.TargetedPlayers.Contains(player))
			{
				return;
			}
			BodyPartCollider[] array;
			if (!lethal)
			{
				array = (isInTriggerZone ? player.PlayerBones.BodyPartColliders.Where(new Func<BodyPartCollider, bool>(this.method_5)).ToArray<BodyPartCollider>() : player.PlayerBones.BodyPartColliders.Where(new Func<BodyPartCollider, bool>(this.method_6)).ToArray<BodyPartCollider>());
			}
			else
			{
				array = player.PlayerBones.BodyPartColliders.Where(new Func<BodyPartCollider, bool>(SniperFiringZone.Class2690.class2690_0.method_0)).ToArray<BodyPartCollider>();
			}
			BodyPartCollider[] array2 = array;
			if (array2.Length < 1)
			{
				return;
			}
			BodyPartCollider bodyPartCollider = array2[UnityEngine.Random.Range(0, array2.Length)];
			DamageInfoStruct damageInfo = new DamageInfoStruct
			{
				DamageType = EDamageType.Sniper,
				Damage = this.Single_0,
				ArmorDamage = (float)this.Ammo.ArmorDamage / 100f,
				StaminaBurnRate = this.Ammo.StaminaBurnRate,
				PenetrationPower = (float)(lethal ? 100 : this.ammoItemClass.PenetrationPower),
				Direction = UnityEngine.Random.onUnitSphere,
				HitCollider = bodyPartCollider.Collider,
				HitNormal = Vector3.zero,
				HitPoint = bodyPartCollider.Collider.transform.position,
				HittedBallisticCollider = bodyPartCollider,
				Player = null,
				IsForwardHit = true
			};
			bodyPartCollider.ApplyHit(damageInfo, ShotIdStruct.EMPTY_SHOT_ID);
		}

		// Token: 0x17002705 RID: 9989
		// (get) Token: 0x0600E2AA RID: 58026 RVA: 0x0020EC83 File Offset: 0x0020CE83
		public override float Delay
		{
			get
			{
				return 2f;
			}
		}

		// Token: 0x0600E2AC RID: 58028 RVA: 0x0020EC8A File Offset: 0x0020CE8A
		[CompilerGenerated]
		public bool method_5(BodyPartCollider x)
		{
			return this._triggerZoneTarget.Contains(x.BodyPartType);
		}

		// Token: 0x0600E2AD RID: 58029 RVA: 0x0020EC9D File Offset: 0x0020CE9D
		[CompilerGenerated]
		public bool method_6(BodyPartCollider x)
		{
			return this._bufferZoneTarget.Contains(x.BodyPartType);
		}

		// Token: 0x0400AB38 RID: 43832
		protected const float IMITATOR_NOTIFICATION_DELAY = 2f;

		// Token: 0x0400AB39 RID: 43833
		[SerializeField]
		private float _shotFrequency = 3f;

		// Token: 0x0400AB3A RID: 43834
		[SerializeField]
		private float _triggerZoneHitProbability = 1f;

		// Token: 0x0400AB3B RID: 43835
		[SerializeField]
		private float _bufferZoneHitProbability = 0.66f;

		// Token: 0x0400AB3C RID: 43836
		[SerializeField]
		private float _firstShotHitProbability = 0.5f;

		// Token: 0x0400AB3D RID: 43837
		[SerializeField]
		private int _becomeLethalIfShotsCountExceed = 3;

		// Token: 0x0400AB3E RID: 43838
		[SerializeField]
		private string _ammoTemplate = "560d61e84bdc2da74d8b4571";

		// Token: 0x0400AB3F RID: 43839
		[SerializeField]
		private List<EBodyPart> _triggerZoneTarget = new List<EBodyPart>();

		// Token: 0x0400AB40 RID: 43840
		[SerializeField]
		private List<EBodyPart> _bufferZoneTarget = new List<EBodyPart>();

		// Token: 0x0400AB41 RID: 43841
		[SerializeField]
		private PlayersWithImmuneToSniperFireCollector _playersWithImmuneToFire;

		// Token: 0x0400AB42 RID: 43842
		private AmmoItemClass ammoItemClass;

		// Token: 0x0200335E RID: 13150
		[CompilerGenerated]
		[Serializable]
		public class Class2690
		{
			// Token: 0x06014800 RID: 83968 RVA: 0x0025698D File Offset: 0x00254B8D
			public bool method_0(BodyPartCollider x)
			{
				return x.BodyPartType == EBodyPart.Head;
			}

			// Token: 0x04011280 RID: 70272
			public static readonly SniperFiringZone.Class2690 class2690_0 = new SniperFiringZone.Class2690();

			// Token: 0x04011281 RID: 70273
			public static Func<BodyPartCollider, bool> func_0;
		}
	}
}
