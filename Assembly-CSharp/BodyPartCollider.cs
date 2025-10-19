using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200054E RID: 1358
public class BodyPartCollider : BallisticCollider
{
	// Token: 0x06002C3A RID: 11322 RVA: 0x003263E8 File Offset: 0x003245E8
	public static Bounds smethod_0(Collider collider)
	{
		BoxCollider boxCollider = collider as BoxCollider;
		if (boxCollider != null)
		{
			return new Bounds(Vector3.zero, boxCollider.size);
		}
		SphereCollider sphereCollider = collider as SphereCollider;
		if (sphereCollider != null)
		{
			return new Bounds(Vector3.zero, Vector3.one * sphereCollider.radius * 2f);
		}
		CapsuleCollider capsuleCollider = collider as CapsuleCollider;
		if (capsuleCollider != null)
		{
			Vector3 size = Vector3.one * capsuleCollider.radius * 2f;
			size[capsuleCollider.direction] = capsuleCollider.height;
			return new Bounds(Vector3.zero, size);
		}
		Debug.LogError("Unknown collier " + ((collider != null) ? collider.ToString() : null), collider);
		return collider.bounds;
	}

	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x06002C3B RID: 11323 RVA: 0x0019403B File Offset: 0x0019223B
	public IPlayer Player
	{
		get
		{
			BodyPartCollider.IPlayerBridge playerBridge = this.playerBridge;
			if (playerBridge == null)
			{
				return null;
			}
			return playerBridge.iPlayer;
		}
	}

	// Token: 0x17000793 RID: 1939
	// (get) Token: 0x06002C3C RID: 11324 RVA: 0x003264B8 File Offset: 0x003246B8
	public Vector3 Center
	{
		get
		{
			return this.Collider.bounds.center;
		}
	}

	// Token: 0x17000794 RID: 1940
	// (get) Token: 0x06002C3D RID: 11325 RVA: 0x0019404E File Offset: 0x0019224E
	public Vector3 RealCenter
	{
		get
		{
			return this.Collider.transform.position + this.Collider.transform.rotation * this.func_0();
		}
	}

	// Token: 0x06002C3E RID: 11326 RVA: 0x00194085 File Offset: 0x00192285
	public override void Awake()
	{
		base.TypeOfMaterial = MaterialType.Body;
		this.TransformCached = base.transform;
		if (this.Collider != null)
		{
			this.ColliderTransformCached = this.Collider.transform;
		}
		base.Awake();
	}

	// Token: 0x06002C3F RID: 11327 RVA: 0x003264D8 File Offset: 0x003246D8
	public void SetUpPlayer(IPlayer iPlayer)
	{
		this.InitColliderSettings();
		Player player = iPlayer as Player;
		if (player != null)
		{
			this.playerBridge = new BodyPartCollider.PlayerBridge(player);
			return;
		}
		ObservedPlayerView observedPlayerView = iPlayer as ObservedPlayerView;
		if (observedPlayerView == null)
		{
			return;
		}
		this.playerBridge = new BodyPartCollider.ObserverBridge(observedPlayerView);
	}

	// Token: 0x06002C40 RID: 11328 RVA: 0x0032651C File Offset: 0x0032471C
	public virtual void InitColliderSettings()
	{
		BackendConfigSettingsClass.GClass1752 gclass;
		if (Singleton<BackendConfigSettingsClass>.Instance.BodyPartColliderSettings.TryGetValue(this.BodyPartColliderType, out gclass))
		{
			this.PenetrationLevel = gclass.PenetrationLevel;
			this.PenetrationChance = gclass.PenetrationChance;
			this.penetrationDamageMod = gclass.PenetrationDamageMod;
		}
	}

	// Token: 0x06002C41 RID: 11329 RVA: 0x001940BF File Offset: 0x001922BF
	public override ShotInfoClass ApplyHit(DamageInfoStruct damageInfo, ShotIdStruct shotID)
	{
		if (this.playerBridge != null && damageInfo.IsForwardHit)
		{
			return this.playerBridge.ApplyShot(damageInfo, this.BodyPartType, this.BodyPartColliderType, (EArmorPlateCollider)0, shotID);
		}
		return null;
	}

	// Token: 0x06002C42 RID: 11330 RVA: 0x001940ED File Offset: 0x001922ED
	public void ApplyEnvironmentalDamage(DamageInfoStruct damageInfo)
	{
		if (this.playerBridge != null)
		{
			this.playerBridge.ApplyDamageInfo(damageInfo, this.BodyPartType, this.BodyPartColliderType, 0f);
		}
	}

	// Token: 0x06002C43 RID: 11331 RVA: 0x00194114 File Offset: 0x00192314
	public void ApplyInstantKill(DamageInfoStruct damageInfo)
	{
		if (this.playerBridge != null)
		{
			this.playerBridge.ApplyDamageInfo(damageInfo, this.BodyPartType, this.BodyPartColliderType, 0f);
		}
	}

	// Token: 0x06002C44 RID: 11332 RVA: 0x00326568 File Offset: 0x00324768
	public bool ProceedBarb()
	{
		bool result = false;
		float num = Vector3.Distance(this.vector3_0, base.transform.position);
		if (num < 0.5f)
		{
			this.float_7 += num * 2f;
			if (this.float_7 >= 1f)
			{
				DamageInfoStruct damageInfo = new DamageInfoStruct
				{
					DamageType = EDamageType.Barbed,
					Damage = this.float_7,
					Direction = Vector3.zero,
					HitCollider = this.Collider,
					HitNormal = Vector3.zero,
					HitPoint = Vector3.zero,
					HittedBallisticCollider = this,
					Player = null
				};
				this.float_7 %= 1f;
				this.ApplyEnvironmentalDamage(damageInfo);
				result = true;
			}
		}
		else
		{
			this.float_7 = 0f;
		}
		this.vector3_0 = base.transform.position;
		return result;
	}

	// Token: 0x06002C45 RID: 11333 RVA: 0x00326658 File Offset: 0x00324858
	public void ProceedFlame()
	{
		this.float_8 -= Time.deltaTime;
		if (this.float_8 <= 0f)
		{
			DamageInfoStruct damageInfo = new DamageInfoStruct
			{
				DamageType = EDamageType.Flame,
				Damage = 7.5f,
				Direction = Vector3.zero,
				HitCollider = this.Collider,
				HitNormal = Vector3.zero,
				HitPoint = Vector3.zero,
				HittedBallisticCollider = this,
				Player = null
			};
			this.ApplyEnvironmentalDamage(damageInfo);
			this.float_8 = 0.5f;
		}
	}

	// Token: 0x06002C46 RID: 11334 RVA: 0x003266F8 File Offset: 0x003248F8
	public void ProceedPlatformImpact(float damage)
	{
		if (this.float_9 > Time.time)
		{
			return;
		}
		DamageInfoStruct damageInfo = new DamageInfoStruct
		{
			DamageType = EDamageType.Impact,
			Damage = damage,
			Direction = Vector3.zero,
			HitCollider = this.Collider,
			HitNormal = Vector3.zero,
			HitPoint = Vector3.zero,
			HittedBallisticCollider = this,
			Player = null
		};
		this.ApplyEnvironmentalDamage(damageInfo);
		this.float_9 = Time.time + 1f;
	}

	// Token: 0x06002C47 RID: 11335 RVA: 0x00326788 File Offset: 0x00324988
	public void ProceedInstantKill()
	{
		DamageInfoStruct damageInfo = new DamageInfoStruct
		{
			Damage = 9999f,
			Direction = Vector3.zero,
			HitCollider = this.Collider,
			HitNormal = Vector3.zero,
			HitPoint = Vector3.zero,
			DamageType = EDamageType.Undefined,
			HittedBallisticCollider = this,
			Player = null
		};
		this.ApplyInstantKill(damageInfo);
	}

	// Token: 0x06002C48 RID: 11336 RVA: 0x003267FC File Offset: 0x003249FC
	public override bool IsPenetrated(EftBulletClass shot, Vector3 hitPoint)
	{
		float num = shot.PenetrationPower;
		ArmorResistanceStruct armorResistanceStruct;
		if (this.playerBridge != null && this.playerBridge.TryGetArmorResistData(this, shot.PenetrationPower, out armorResistanceStruct))
		{
			num *= armorResistanceStruct.CF;
		}
		return shot.BlockedBy == null && num > this.PenetrationLevel;
	}

	// Token: 0x06002C49 RID: 11337 RVA: 0x00326850 File Offset: 0x00324A50
	public override void TakeSettingsFrom(BaseBallistic collider)
	{
		base.TakeSettingsFrom(collider);
		BodyPartCollider bodyPartCollider = collider as BodyPartCollider;
		if (bodyPartCollider != null)
		{
			this.penetrationDamageMod = bodyPartCollider.penetrationDamageMod;
		}
	}

	// Token: 0x06002C4A RID: 11338 RVA: 0x0019413B File Offset: 0x0019233B
	public override bool Deflects(float _hitCosDirectionToNormal, EftBulletClass shot, Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
	{
		if (this.playerBridge != null)
		{
			return this.playerBridge.SetShotStatus(this, shot, hitPoint, shotNormal, shotDirection);
		}
		return base.Deflects(_hitCosDirectionToNormal, shot, hitPoint, shotNormal, shotDirection);
	}

	// Token: 0x06002C4B RID: 11339 RVA: 0x00194165 File Offset: 0x00192365
	public bool IsHitToArmor(Vector3 hitPoint, Vector3 shotNormal, Vector3 shotDirection)
	{
		return this.playerBridge != null && this.playerBridge.CheckArmorHitByDirection(this, hitPoint, shotNormal, shotDirection);
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x0032687C File Offset: 0x00324A7C
	public Vector3 GetRandomPointToCastLocal(Vector3 lookFromPoint)
	{
		Vector3 a = Vector3.zero;
		SphereCollider sphereCollider = this.Collider as SphereCollider;
		if (sphereCollider == null)
		{
			throw new NotImplementedException();
		}
		a += sphereCollider.center;
		Vector3 direction = lookFromPoint - this.TransformCached.position;
		Vector3 forward = this.TransformCached.InverseTransformDirection(direction);
		Vector2 vector = UnityEngine.Random.insideUnitCircle * sphereCollider.radius;
		Vector3 b = Quaternion.LookRotation(forward) * new Vector3(vector.x, vector.y, 0f);
		return a + b;
	}

	// Token: 0x0400232B RID: 9003
	private const float float_0 = 0.5f;

	// Token: 0x0400232C RID: 9004
	private const float float_1 = 2f;

	// Token: 0x0400232D RID: 9005
	private const float float_2 = 1f;

	// Token: 0x0400232E RID: 9006
	private const float float_3 = 7.5f;

	// Token: 0x0400232F RID: 9007
	private const float float_4 = 0.5f;

	// Token: 0x04002330 RID: 9008
	private const float float_5 = 1f;

	// Token: 0x04002331 RID: 9009
	private const float float_6 = 9999f;

	// Token: 0x04002332 RID: 9010
	[Range(0f, 1f)]
	public float penetrationDamageMod;

	// Token: 0x04002333 RID: 9011
	private float float_7;

	// Token: 0x04002334 RID: 9012
	private float float_8;

	// Token: 0x04002335 RID: 9013
	private float float_9;

	// Token: 0x04002336 RID: 9014
	private Vector3 vector3_0;

	// Token: 0x04002337 RID: 9015
	public EBodyPart BodyPartType;

	// Token: 0x04002338 RID: 9016
	public EBodyPartColliderType BodyPartColliderType;

	// Token: 0x04002339 RID: 9017
	public Collider Collider;

	// Token: 0x0400233A RID: 9018
	public BodyPartCollider.IPlayerBridge playerBridge;

	// Token: 0x0400233B RID: 9019
	public string PlayerProfileID;

	// Token: 0x0400233C RID: 9020
	public Transform ColliderTransformCached;

	// Token: 0x0400233D RID: 9021
	public Transform TransformCached;

	// Token: 0x0400233E RID: 9022
	private Func<Vector3> func_0;

	// Token: 0x02002337 RID: 9015
	public interface IPlayerBridge
	{
		// Token: 0x17002CC6 RID: 11462
		// (get) Token: 0x06011023 RID: 69667
		IPlayer iPlayer { get; }

		// Token: 0x17002CC7 RID: 11463
		// (get) Token: 0x06011024 RID: 69668
		float WorldTime { get; }

		// Token: 0x17002CC8 RID: 11464
		// (get) Token: 0x06011025 RID: 69669
		bool UsingSimplifiedSkeleton { get; }

		// Token: 0x06011026 RID: 69670
		ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPart, EBodyPartColliderType bodyPartCollider, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId);

		// Token: 0x06011027 RID: 69671
		void ApplyDamageInfo(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType bodyPartCollider, float absorbed);

		// Token: 0x06011028 RID: 69672
		bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceStruct armorResistanceData);

		// Token: 0x06011029 RID: 69673
		bool SetShotStatus(BodyPartCollider bodypart, EftBulletClass shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection);

		// Token: 0x0601102A RID: 69674
		bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection);

		// Token: 0x0601102B RID: 69675
		bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed);
	}

	// Token: 0x02002338 RID: 9016
	public class PlayerBridge : BodyPartCollider.IPlayerBridge
	{
		// Token: 0x17002CC9 RID: 11465
		// (get) Token: 0x0601102C RID: 69676 RVA: 0x00231054 File Offset: 0x0022F254
		public IPlayer iPlayer
		{
			get
			{
				return this.Player_0;
			}
		}

		// Token: 0x17002CCA RID: 11466
		// (get) Token: 0x0601102D RID: 69677 RVA: 0x0023105C File Offset: 0x0022F25C
		public float WorldTime
		{
			get
			{
				return Singleton<AbstractGame>.Instance.LastServerTimeStamp;
			}
		}

		// Token: 0x17002CCB RID: 11467
		// (get) Token: 0x0601102E RID: 69678 RVA: 0x00231068 File Offset: 0x0022F268
		public bool UsingSimplifiedSkeleton
		{
			get
			{
				return this.Player_0.UsedSimplifiedSkeleton;
			}
		}

		// Token: 0x0601102F RID: 69679 RVA: 0x00231075 File Offset: 0x0022F275
		public ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPart, EBodyPartColliderType bodyPartCollider, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId)
		{
			return this.Player_0.ApplyShot(damageInfo, bodyPart, bodyPartCollider, armorPlateCollider, shotId);
		}

		// Token: 0x06011030 RID: 69680 RVA: 0x00231089 File Offset: 0x0022F289
		public void ApplyDamageInfo(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType bodyPartCollider, float absorbed)
		{
			this.Player_0.ApplyDamageInfo(damageInfo, bodyPartType, bodyPartCollider, absorbed);
		}

		// Token: 0x06011031 RID: 69681 RVA: 0x0023109B File Offset: 0x0022F29B
		public bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceStruct armorResistanceData)
		{
			return this.Player_0.TryGetArmorResistData(bodyPart, penetrationPower, out armorResistanceData);
		}

		// Token: 0x06011032 RID: 69682 RVA: 0x002310AB File Offset: 0x0022F2AB
		public bool SetShotStatus(BodyPartCollider bodypart, EftBulletClass shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
		{
			return this.Player_0.SetShotStatus(bodypart, shot, hitpoint, shotNormal, shotDirection);
		}

		// Token: 0x06011033 RID: 69683 RVA: 0x002310BF File Offset: 0x0022F2BF
		public bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
		{
			return this.Player_0.CheckArmorHitByDirection(bodypart);
		}

		// Token: 0x06011034 RID: 69684 RVA: 0x002310CD File Offset: 0x0022F2CD
		public bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed)
		{
			return this.Player_0.IsShotDeflectedByHeavyArmor(colliderType, armorPlateCollider, shotSeed);
		}

		// Token: 0x06011035 RID: 69685 RVA: 0x002310DD File Offset: 0x0022F2DD
		public PlayerBridge(Player player)
		{
			this.Player_0 = player;
		}

		// Token: 0x0400D375 RID: 54133
		[NonSerialized]
		public Player Player_0;
	}

	// Token: 0x02002339 RID: 9017
	public class ObserverBridge : BodyPartCollider.IPlayerBridge
	{
		// Token: 0x17002CCC RID: 11468
		// (get) Token: 0x06011036 RID: 69686 RVA: 0x002310EC File Offset: 0x0022F2EC
		public IPlayer iPlayer
		{
			get
			{
				return this.ObservedPlayerView_0;
			}
		}

		// Token: 0x17002CCD RID: 11469
		// (get) Token: 0x06011037 RID: 69687 RVA: 0x002310F4 File Offset: 0x0022F2F4
		public float WorldTime
		{
			get
			{
				return this.ObservedPlayerView_0.WorldTime;
			}
		}

		// Token: 0x17002CCE RID: 11470
		// (get) Token: 0x06011038 RID: 69688 RVA: 0x00231101 File Offset: 0x0022F301
		public bool UsingSimplifiedSkeleton
		{
			get
			{
				return this.ObservedPlayerView_0.UsedSimplifiedSkeleton;
			}
		}

		// Token: 0x06011039 RID: 69689 RVA: 0x0023110E File Offset: 0x0022F30E
		public void ApplyDamageInfo(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType bodyPartColliderType, float absorbed)
		{
		}

		// Token: 0x0601103A RID: 69690 RVA: 0x0064C868 File Offset: 0x0064AA68
		public bool TryGetArmorResistData(BodyPartCollider bodyPart, float penetrationPower, out ArmorResistanceStruct armorResistanceData)
		{
			armorResistanceData = default(ArmorResistanceStruct);
			ArmorPlateCollider armorPlateCollider = bodyPart as ArmorPlateCollider;
			EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
			foreach (GClass2903 gclass in this.IEnumerable_0)
			{
				if (gclass.ShotMatches(bodyPart.BodyPartColliderType, armorPlateCollider2))
				{
					armorResistanceData = GClass659.RealResistance(gclass.durability, (float)gclass.templateDurability, gclass.armorClass, penetrationPower);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601103B RID: 69691 RVA: 0x00231110 File Offset: 0x0022F310
		public bool CheckArmorHitByDirection(BodyPartCollider bodypart, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
		{
			return false;
		}

		// Token: 0x0601103C RID: 69692 RVA: 0x0064C908 File Offset: 0x0064AB08
		public ShotInfoClass ApplyShot(DamageInfoStruct damageInfo, EBodyPart bodyPartType, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, ShotIdStruct shotId)
		{
			if (!this.ObservedPlayerView_0.HealthController.IsAlive)
			{
				return null;
			}
			bool flag = damageInfo.DeflectedBy != null;
			MaterialType material = MaterialType.Body;
			MongoID? hitArmorID = null;
			if (flag)
			{
				material = MaterialType.HelmetRicochet;
			}
			else
			{
				foreach (GClass2903 gclass in this.IEnumerable_0)
				{
					if (gclass.ShotMatches(colliderType, armorPlateCollider))
					{
						material = gclass.material;
						hitArmorID = new MongoID?(gclass.itemID);
						break;
					}
				}
			}
			ShotInfoClass shotInfoClass = new ShotInfoClass();
			shotInfoClass.PoV = EPointOfView.ThirdPerson;
			shotInfoClass.Penetrated = damageInfo.Penetrated;
			shotInfoClass.Material = material;
			shotInfoClass.HitArmorID = hitArmorID;
			this.ObservedPlayerView_0.ReactionOnShot(damageInfo, bodyPartType);
			return shotInfoClass;
		}

		// Token: 0x0601103D RID: 69693 RVA: 0x0064C9D4 File Offset: 0x0064ABD4
		public bool SetShotStatus(BodyPartCollider bodypart, EftBulletClass shot, Vector3 hitpoint, Vector3 shotNormal, Vector3 shotDirection)
		{
			ArmorPlateCollider armorPlateCollider = bodypart as ArmorPlateCollider;
			EArmorPlateCollider armorPlateCollider2 = (armorPlateCollider == null) ? ((EArmorPlateCollider)0) : armorPlateCollider.ArmorPlateColliderType;
			foreach (GClass2903 gclass in this.IEnumerable_0)
			{
				if (gclass.ShotMatches(bodypart.BodyPartColliderType, armorPlateCollider2))
				{
					if (gclass.ricochetValues.x > 0f)
					{
						float num = Vector3.Angle(-shotDirection, shotNormal);
						if (num > gclass.ricochetValues.z)
						{
							float t = Mathf.InverseLerp(90f, gclass.ricochetValues.z, num);
							float num2 = Mathf.Lerp(gclass.ricochetValues.x, gclass.ricochetValues.y, t);
							if (shot.Randoms.GetRandomFloat(shot.RandomSeed) < num2)
							{
								shot.DeflectedBy = new MongoID?(gclass.itemID);
								return true;
							}
						}
					}
					if (shot.BlockedBy == null && gclass.durability > 0f)
					{
						float penetrationPower = shot.PenetrationPower;
						float penetrationChance = GClass659.RealResistance(gclass.durability, (float)gclass.templateDurability, gclass.armorClass, penetrationPower).GetPenetrationChance(penetrationPower);
						if (shot.Randoms.GetRandomFloat(shot.RandomSeed) * 100f > penetrationChance)
						{
							shot.BlockedBy = new MongoID?(gclass.itemID);
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0601103E RID: 69694 RVA: 0x0064CB6C File Offset: 0x0064AD6C
		public bool IsShotDeflectedByHeavyArmor(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, int shotSeed)
		{
			if (!this.ObservedPlayerView_0.ObservedPlayerController.InfoContainer.HeavyVestNoBodyDamageDeflectChance)
			{
				return false;
			}
			BackendConfigSettingsClass.GClass1790 heavyVests = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.HeavyVests;
			foreach (GClass2903 gclass in this.IEnumerable_0)
			{
				if (gclass.armorType == EArmorType.Heavy && gclass.durability >= heavyVests.RicochetChanceHVestsCurrentDurabilityThreshold * gclass.maxDurability && gclass.durability >= heavyVests.RicochetChanceHVestsMaxDurabilityThreshold * (float)gclass.templateDurability && gclass.ShotMatches(colliderType, armorPlateCollider) && this.Gclass3727_0.GetRandom(shotSeed) < heavyVests.RicochetChanceHVestsEliteLevel)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17002CCF RID: 11471
		// (get) Token: 0x0601103F RID: 69695 RVA: 0x00231113 File Offset: 0x0022F313
		public IEnumerable<GClass2903> IEnumerable_0
		{
			get
			{
				return this.ObservedPlayerView_0.ObservedPlayerController.ArmorInfoController.ObservedPlayerArmors.Values;
			}
		}

		// Token: 0x06011040 RID: 69696 RVA: 0x0023112F File Offset: 0x0022F32F
		public ObserverBridge(ObservedPlayerView player)
		{
			this.ObservedPlayerView_0 = player;
		}

		// Token: 0x0400D376 RID: 54134
		[NonSerialized]
		public ObservedPlayerView ObservedPlayerView_0;

		// Token: 0x0400D377 RID: 54135
		[NonSerialized]
		public GClass3727 Gclass3727_0 = new GClass3727(512, 0, 0);
	}
}
