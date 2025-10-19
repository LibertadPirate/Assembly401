using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001D45 RID: 7493
public class EftBulletClass
{
	// Token: 0x17002790 RID: 10128
	// (get) Token: 0x0600E53B RID: 58683 RVA: 0x00210772 File Offset: 0x0020E972
	// (set) Token: 0x0600E53C RID: 58684 RVA: 0x0021077A File Offset: 0x0020E97A
	public EftBulletClass.EBulletState BulletState { get; set; }

	// Token: 0x17002791 RID: 10129
	// (get) Token: 0x0600E53D RID: 58685 RVA: 0x00210783 File Offset: 0x0020E983
	public Vector3 CurrentPosition
	{
		get
		{
			return this.Vector3_0;
		}
	}

	// Token: 0x17002792 RID: 10130
	// (get) Token: 0x0600E53E RID: 58686 RVA: 0x0021078B File Offset: 0x0020E98B
	public Vector3 CurrentDirection
	{
		get
		{
			if (this.PositionHistory.Count > 1)
			{
				return this.CurrentPosition - this.PositionHistory[this.PositionHistory.Count - 2];
			}
			return this.Direction;
		}
	}

	// Token: 0x17002793 RID: 10131
	// (get) Token: 0x0600E53F RID: 58687 RVA: 0x002107C5 File Offset: 0x0020E9C5
	public Vector3 CurrentVelocity
	{
		get
		{
			return this.Vector3_1;
		}
	}

	// Token: 0x17002794 RID: 10132
	// (get) Token: 0x0600E540 RID: 58688 RVA: 0x002107CD File Offset: 0x0020E9CD
	public float VelocitySqrMagnitude
	{
		get
		{
			return this.Vector3_1.sqrMagnitude;
		}
	}

	// Token: 0x17002795 RID: 10133
	// (get) Token: 0x0600E541 RID: 58689 RVA: 0x002107DA File Offset: 0x0020E9DA
	// (set) Token: 0x0600E542 RID: 58690 RVA: 0x002107E2 File Offset: 0x0020E9E2
	public float BallisticCoefficient { get; set; }

	// Token: 0x17002796 RID: 10134
	// (get) Token: 0x0600E543 RID: 58691 RVA: 0x002107EB File Offset: 0x0020E9EB
	public float HitCosDirectionToNormal
	{
		get
		{
			return this.Float_3;
		}
	}

	// Token: 0x17002797 RID: 10135
	// (get) Token: 0x0600E544 RID: 58692 RVA: 0x002107F3 File Offset: 0x0020E9F3
	public bool IsFirstFragment
	{
		get
		{
			return this.Parent == null;
		}
	}

	// Token: 0x0600E545 RID: 58693 RVA: 0x005A79E0 File Offset: 0x005A5BE0
	static EftBulletClass()
	{
		EftBulletClass.FillPool();
	}

	// Token: 0x0600E546 RID: 58694 RVA: 0x002107FE File Offset: 0x0020E9FE
	public static void Warmup()
	{
		RuntimeHelpers.RunClassConstructor(typeof(EftBulletClass).TypeHandle);
	}

	// Token: 0x0600E547 RID: 58695 RVA: 0x005A8084 File Offset: 0x005A6284
	public static void FillPool()
	{
		if (EftBulletClass.Stack_0 != null)
		{
			return;
		}
		EftBulletClass.Stack_0 = new Stack<EftBulletClass>(200);
		for (int i = 0; i < 200; i++)
		{
			EftBulletClass.Stack_0.Push(new EftBulletClass());
		}
	}

	// Token: 0x0600E548 RID: 58696 RVA: 0x005A80C8 File Offset: 0x005A62C8
	public static EftBulletClass smethod_0()
	{
		if (EftBulletClass.Stack_0.Count > 0)
		{
			return EftBulletClass.Stack_0.Pop();
		}
		Debug.LogWarning("GetShotFromPool: shots pool is too small: " + 200.ToString());
		return new EftBulletClass();
	}

	// Token: 0x0600E549 RID: 58697 RVA: 0x005A8110 File Offset: 0x005A6310
	public static void smethod_1(EftBulletClass shot)
	{
		Singleton<GameWorld>.Instance.TrajectoryCalculatorPool.Return(shot.TrajectoryInfo);
		shot.TrajectoryInfo = null;
		if (EftBulletClass.Stack_0.Count < 200)
		{
			shot.method_0();
			EftBulletClass.Stack_0.Push(shot);
			return;
		}
		Debug.LogWarning("ReturnShotToPool: shots pool is full: " + 200.ToString());
	}

	// Token: 0x0600E54A RID: 58698 RVA: 0x005A8178 File Offset: 0x005A6378
	public void method_0()
	{
		this.Parent = null;
		this.Player = null;
		this.PlayerProfileID = "";
		this.Randoms = null;
		this.Weapon = null;
		this.RaycastHit_0 = default(RaycastHit);
		this.Ammo = null;
		this.BallisticCollider_0 = null;
		this.HittedBallisticCollider = null;
		this.Iplayer_0 = null;
		this.ShotProcessed = false;
		this.Fragments.Clear();
		this.PositionHistory.Clear();
		Array.Clear(this.Collider_0, 0, this.Collider_0.Length);
	}

	// Token: 0x0600E54B RID: 58699 RVA: 0x005A8208 File Offset: 0x005A6408
	public static EftBulletClass Create(Item ammo, int fragmentIndex, int seed, Vector3 origin, Vector3 direction, float initialSpeed, float speed, float bulletMassGram, float bulletDiameterMilimeters, float damage, float penetrationPower, float penetrationChance, float ricochetChance, float fragmentationChance, float deviationChance, int minFragmentsCount, int maxFragmentsCount, [CanBeNull] BallisticCollider defaultBallisticCollider, [CanBeNull] GInterface470 randoms, float ballisticCoefficient, [CanBeNull] string player, [CanBeNull] Item weapon, int fireIndex, [CanBeNull] EftBulletClass parent, bool delayedDamage = false)
	{
		EftBulletClass eftBulletClass = EftBulletClass.smethod_0();
		eftBulletClass.method_1(ammo, fragmentIndex, seed, origin, direction, initialSpeed, speed, bulletMassGram, bulletDiameterMilimeters, damage, penetrationPower, penetrationChance, ricochetChance, fragmentationChance, deviationChance, minFragmentsCount, maxFragmentsCount, defaultBallisticCollider, randoms, ballisticCoefficient, player, weapon, fireIndex, parent, delayedDamage);
		return eftBulletClass;
	}

	// Token: 0x0600E54C RID: 58700 RVA: 0x00210814 File Offset: 0x0020EA14
	public static void Release(EftBulletClass shot)
	{
		EftBulletClass.smethod_1(shot);
	}

	// Token: 0x0600E54D RID: 58701 RVA: 0x005A8250 File Offset: 0x005A6450
	public EftBulletClass()
	{
		this.Func_0 = new Func<RaycastHit, bool>(this.method_17);
		this.TrajectoryInfo = null;
	}

	// Token: 0x0600E54E RID: 58702 RVA: 0x005A82B0 File Offset: 0x005A64B0
	public void method_1(Item ammo, int fragmentIndex, int seed, Vector3 origin, Vector3 direction, float initialSpeed, float speed, float bulletMassKg, float bulletDiameterM, float damage, float penetrationPower, float penetrationChance, float ricochetChance, float fragmentationChance, float deviationChance, int minFragmentsCount, int maxFragmentsCount, [CanBeNull] BallisticCollider defaultBallisticCollider, [CanBeNull] GInterface470 randoms, float ballisticCoefficient, [CanBeNull] string playerProfileID, [CanBeNull] Item weapon, int fireIndex, [CanBeNull] EftBulletClass parent, bool delayedDamage)
	{
		this.Ammo = ammo;
		this.FragmentIndex = fragmentIndex;
		this.RandomSeed = seed;
		this.PositionHistory.Clear();
		this.Direction = direction;
		this.InitialSpeed = initialSpeed;
		this.Speed = speed;
		this.DamageDegradationCoefficient = Singleton<BackendConfigSettingsClass>.Instance.Ballistic.GlobalDamageDegradationCoefficient;
		this.BulletMassGram = bulletMassKg;
		this.BulletDiameterMilimeters = bulletDiameterM;
		this.DelayedDamage = delayedDamage;
		this.Player = ((playerProfileID != null) ? Singleton<GameWorld>.Instance.GetEverExistedBridgeByProfileID(playerProfileID) : null);
		this.PlayerProfileID = playerProfileID;
		this.Weapon = weapon;
		this.FireIndex = fireIndex;
		this.Parent = parent;
		this.Damage = damage;
		this.PenetrationPower = penetrationPower;
		AmmoItemClass ammoItemClass = this.Ammo as AmmoItemClass;
		if (ammoItemClass != null)
		{
			this.ArmorDamage = ammoItemClass.ArmorDamagePortion;
			this.AmmoLifeTime = ammoItemClass.AmmoLifeTimeSec;
		}
		else
		{
			this.ArmorDamage = 0.5f;
			this.AmmoLifeTime = 13f;
		}
		this.PenetrationChance = penetrationChance;
		this.RicochetChance = ricochetChance;
		this.FragmentationChance = fragmentationChance;
		this.DeviationChance = deviationChance;
		this.MinFragmentsCount = minFragmentsCount;
		this.MaxFragmentsCount = maxFragmentsCount;
		this.TimeSinceShot = 0f;
		if (parent == null)
		{
			this.MasterOrigin = origin;
		}
		else
		{
			this.MasterOrigin = parent.MasterOrigin;
		}
		this.StartPosition = origin;
		this.Vector3_0 = this.StartPosition;
		this.PositionHistory.Add(this.Vector3_0);
		this.BallisticCollider_0 = defaultBallisticCollider;
		this.Randoms = randoms;
		this.BallisticCoefficient = ballisticCoefficient;
		this.StartVelocity = this.Direction * this.Speed;
		this.Vector3_1 = this.StartVelocity;
		this.BulletState = EftBulletClass.EBulletState.Flying;
		this.HittedBallisticCollider = null;
		this.RaycastHit_0 = default(RaycastHit);
		this.Float_3 = 0f;
		this.Fragments.Clear();
		this.BlockedBy = null;
		this.DeflectedBy = null;
		this.AvoidAdditionalDamage = false;
		this.Iplayer_0 = null;
		if (this.method_2(this.Player, this.Weapon))
		{
			this.TrajectoryInfo = Singleton<GameWorld>.Instance.TrajectoryCalculatorPool.Withdraw();
			this.TrajectoryInfo.Initialize(this.StartPosition, this.StartVelocity, this.BulletMassGram, this.BulletDiameterMilimeters, ballisticCoefficient, true);
			return;
		}
		EftBulletClass.FormTrajectory(this.StartPosition, this.StartVelocity, this.BulletMassGram, this.BulletDiameterMilimeters, this.BallisticCoefficient, out this.TrajectoryInfo);
	}

	// Token: 0x0600E54F RID: 58703 RVA: 0x005A8530 File Offset: 0x005A6730
	public bool method_2(IPlayerOwner player, Item item)
	{
		if (player == null || item == null)
		{
			return false;
		}
		if (!this.Player.IsAI)
		{
			return false;
		}
		Weapon weapon = item as Weapon;
		return weapon == null || !weapon.IsGrenadeLauncher;
	}

	// Token: 0x17002798 RID: 10136
	// (get) Token: 0x0600E550 RID: 58704 RVA: 0x0021081C File Offset: 0x0020EA1C
	public virtual Vector3 HitPoint
	{
		get
		{
			return this.RaycastHit_0.point;
		}
	}

	// Token: 0x17002799 RID: 10137
	// (get) Token: 0x0600E551 RID: 58705 RVA: 0x00210829 File Offset: 0x0020EA29
	public virtual Vector3 HitNormal
	{
		get
		{
			return this.RaycastHit_0.normal;
		}
	}

	// Token: 0x1700279A RID: 10138
	// (get) Token: 0x0600E552 RID: 58706 RVA: 0x00210836 File Offset: 0x0020EA36
	public virtual Collider HitCollider
	{
		get
		{
			return this.RaycastHit_0.collider;
		}
	}

	// Token: 0x1700279B RID: 10139
	// (get) Token: 0x0600E553 RID: 58707 RVA: 0x00210843 File Offset: 0x0020EA43
	public bool HasAchievedTarget
	{
		get
		{
			return this.HittedBallisticCollider != null;
		}
	}

	// Token: 0x1700279C RID: 10140
	// (get) Token: 0x0600E554 RID: 58708 RVA: 0x00210851 File Offset: 0x0020EA51
	public float GetTimeSinceShot
	{
		get
		{
			return this.TimeSinceShot;
		}
	}

	// Token: 0x1700279D RID: 10141
	// (get) Token: 0x0600E555 RID: 58709 RVA: 0x00210859 File Offset: 0x0020EA59
	public bool IsFlyingOutOfTime
	{
		get
		{
			return this.TimeSinceShot > this.AmmoLifeTime;
		}
	}

	// Token: 0x1700279E RID: 10142
	// (get) Token: 0x0600E556 RID: 58710 RVA: 0x00210869 File Offset: 0x0020EA69
	public bool IsShotFinished
	{
		get
		{
			return this.HasAchievedTarget || this.IsFlyingOutOfTime;
		}
	}

	// Token: 0x1700279F RID: 10143
	// (get) Token: 0x0600E557 RID: 58711 RVA: 0x0021087B File Offset: 0x0020EA7B
	public bool IsShotAndParentFinished
	{
		get
		{
			return this.AreAllFragmentsFinished && (this.Parent == null || this.Parent.IsShotAndParentFinished);
		}
	}

	// Token: 0x170027A0 RID: 10144
	// (get) Token: 0x0600E558 RID: 58712 RVA: 0x005A856C File Offset: 0x005A676C
	public bool AreAllFragmentsFinished
	{
		get
		{
			if (!this.IsShotFinished)
			{
				return false;
			}
			if (this.Fragments.Count == 0)
			{
				return true;
			}
			for (int i = 0; i < this.Fragments.Count; i++)
			{
				if (!this.Fragments[i].AreAllFragmentsFinished)
				{
					return false;
				}
			}
			return true;
		}
	}

	// Token: 0x170027A1 RID: 10145
	// (get) Token: 0x0600E559 RID: 58713 RVA: 0x0021089C File Offset: 0x0020EA9C
	public float VelocityMagnitude
	{
		get
		{
			return this.Vector3_1.magnitude;
		}
	}

	// Token: 0x170027A2 RID: 10146
	// (get) Token: 0x0600E55A RID: 58714 RVA: 0x002108A9 File Offset: 0x0020EAA9
	public bool IsFirstHit
	{
		get
		{
			if (this.FragmentIndex == 0)
			{
				EftBulletClass parent = this.Parent;
				return ((parent != null) ? parent.Parent : null) == null;
			}
			return false;
		}
	}

	// Token: 0x0600E55B RID: 58715 RVA: 0x002108CA File Offset: 0x0020EACA
	public void Tick(float deltaTime)
	{
		if (!this.IsShotFinished)
		{
			this.Update(deltaTime);
		}
	}

	// Token: 0x0600E55C RID: 58716 RVA: 0x005A85C0 File Offset: 0x005A67C0
	public Vector3 method_3()
	{
		Vector3 vector = this.Vector3_1.normalized;
		if (this.method_9())
		{
			vector += this.Randoms.GetRandomDirection(this.RandomSeed) * this.HittedBallisticCollider.TrajectoryDeviation;
		}
		return vector;
	}

	// Token: 0x0600E55D RID: 58717 RVA: 0x005A860C File Offset: 0x005A680C
	public void Update(float deltaTime)
	{
		this.TimeLeftSinceFrameStart = 0f;
		Vector3 vector3_ = this.Vector3_0;
		Vector3 vector3_2 = this.Vector3_1;
		this.method_21(deltaTime);
		if (this.method_14(vector3_, this.Vector3_0))
		{
			this.method_4(deltaTime, vector3_, vector3_2);
		}
	}

	// Token: 0x0600E55E RID: 58718 RVA: 0x005A8654 File Offset: 0x005A6854
	public void method_4(float deltaTime, Vector3 prevVector3, Vector3 prevVelocity)
	{
		float magnitude = (this.Vector3_0 - this.RaycastHit_0.point).magnitude;
		this.Vector3_2 = this.Vector3_0 - prevVector3;
		float num = magnitude / this.Vector3_2.magnitude;
		this.TimeLeftSinceFrameStart = deltaTime * num;
		this.TimeSinceShot -= this.TimeLeftSinceFrameStart;
		float num2 = this.Vector3_1.magnitude;
		float magnitude2 = prevVelocity.magnitude;
		float num3 = (num2 - magnitude2) * num;
		num2 -= num3;
		this.Vector3_1 = this.Vector3_1.normalized * num2;
		BaseBallistic baseBallistic;
		this.method_19(this.RaycastHit_0, out baseBallistic);
		if (baseBallistic == null)
		{
			this.HittedBallisticCollider = this.BallisticCollider_0;
		}
		else
		{
			this.HittedBallisticCollider = baseBallistic.Get(this.RaycastHit_0.point);
			this.method_5();
		}
		this.Float_3 = Vector3.Dot(this.HitNormal, this.Vector3_2.normalized);
		this.PositionHistory[this.PositionHistory.Count - 1] = this.RaycastHit_0.point;
		if (this.IsForwardHit)
		{
			float num4 = Mathf.Clamp01(this.Vector3_1.magnitude / this.InitialSpeed);
			float num5 = num4 + (1f - num4) * Mathf.Clamp01(this.DamageDegradationCoefficient);
			this.Damage *= num5;
			this.PenetrationPower *= num5;
		}
		this.method_8();
	}

	// Token: 0x0600E55F RID: 58719 RVA: 0x005A87D4 File Offset: 0x005A69D4
	public void method_5()
	{
		BodyPartCollider bodyPartCollider = this.HittedBallisticCollider as BodyPartCollider;
		if (bodyPartCollider == null)
		{
			return;
		}
		this.Iplayer_0 = bodyPartCollider.Player;
		if (!EftBulletClass.smethod_2(this, this.Parent))
		{
			return;
		}
		if (!this.method_7(this.Iplayer_0))
		{
			return;
		}
		this.AvoidAdditionalDamage = true;
	}

	// Token: 0x0600E560 RID: 58720 RVA: 0x005A8824 File Offset: 0x005A6A24
	public static bool smethod_2(EftBulletClass shot, EftBulletClass parent)
	{
		if (shot == null)
		{
			return false;
		}
		if (parent == null)
		{
			return false;
		}
		if (EftBulletClass.smethod_2(shot, parent.Parent))
		{
			return true;
		}
		if (!parent.IsForwardHit)
		{
			return false;
		}
		BodyPartCollider bodyPartCollider = parent.HittedBallisticCollider as BodyPartCollider;
		if (bodyPartCollider == null)
		{
			return false;
		}
		BodyPartCollider bodyPartCollider2 = shot.HittedBallisticCollider as BodyPartCollider;
		if (bodyPartCollider2 == null)
		{
			return false;
		}
		ArmorPlateCollider armorPlateCollider = bodyPartCollider as ArmorPlateCollider;
		if (armorPlateCollider != null)
		{
			ArmorPlateCollider armorPlateCollider2 = bodyPartCollider2 as ArmorPlateCollider;
			if (armorPlateCollider2 != null)
			{
				return EftBulletClass.smethod_3(armorPlateCollider, armorPlateCollider2);
			}
		}
		return !(bodyPartCollider is ArmorPlateCollider) && !(bodyPartCollider2 is ArmorPlateCollider) && bodyPartCollider2.BodyPartType.Equals(bodyPartCollider.BodyPartType);
	}

	// Token: 0x0600E561 RID: 58721 RVA: 0x002108DB File Offset: 0x0020EADB
	public static bool smethod_3(ArmorPlateCollider one, ArmorPlateCollider other)
	{
		return one.BodyPartType == other.BodyPartType && one.ArmorPlateColliderType == other.ArmorPlateColliderType;
	}

	// Token: 0x0600E562 RID: 58722 RVA: 0x005A88C4 File Offset: 0x005A6AC4
	public bool method_6()
	{
		float num = Vector3.Angle(-this.Vector3_2.normalized, this.HitNormal);
		if (EftBulletClass.smethod_5(this, 0) < 2 && num > 42.5f && num < 80f)
		{
			BodyPartCollider bodyPartCollider = this.HittedBallisticCollider as BodyPartCollider;
			if (bodyPartCollider != null && bodyPartCollider.playerBridge != null)
			{
				EArmorPlateCollider armorPlateCollider = (EArmorPlateCollider)0;
				ArmorPlateCollider armorPlateCollider2 = bodyPartCollider as ArmorPlateCollider;
				if (armorPlateCollider2 != null)
				{
					armorPlateCollider = armorPlateCollider2.ArmorPlateColliderType;
				}
				return bodyPartCollider.playerBridge.IsShotDeflectedByHeavyArmor(bodyPartCollider.BodyPartColliderType, armorPlateCollider, this.RandomSeed);
			}
		}
		return false;
	}

	// Token: 0x0600E563 RID: 58723 RVA: 0x002108FE File Offset: 0x0020EAFE
	public bool method_7(IPlayer player)
	{
		return this.Parent != null && (player == this.Parent.Iplayer_0 || this.Parent.method_7(player));
	}

	// Token: 0x0600E564 RID: 58724 RVA: 0x005A894C File Offset: 0x005A6B4C
	public void method_8()
	{
		if (this.method_6())
		{
			this.method_23(true);
			return;
		}
		if (this.method_13())
		{
			this.method_23(false);
			return;
		}
		if (this.method_12())
		{
			if (this.method_10())
			{
				this.method_22();
				return;
			}
			if (this.method_11())
			{
				this.method_24();
				return;
			}
		}
		else
		{
			this.BulletState = EftBulletClass.EBulletState.StopHit;
			this.Fragments.Clear();
		}
	}

	// Token: 0x0600E565 RID: 58725 RVA: 0x005A89B4 File Offset: 0x005A6BB4
	public static void smethod_4(BallisticCollider parentBallisticCollider, bool isForwardHit, EftBulletClass shot)
	{
		if (!isForwardHit)
		{
			return;
		}
		BodyPartCollider bodyPartCollider = parentBallisticCollider as BodyPartCollider;
		if (bodyPartCollider == null)
		{
			return;
		}
		if (bodyPartCollider.playerBridge == null)
		{
			return;
		}
		ArmorResistanceStruct armorResistanceStruct;
		if (!bodyPartCollider.playerBridge.TryGetArmorResistData(bodyPartCollider, shot.PenetrationPower, out armorResistanceStruct))
		{
			return;
		}
		float cf = armorResistanceStruct.CF;
		shot.Damage *= cf;
		shot.PenetrationPower *= cf;
	}

	// Token: 0x0600E566 RID: 58726 RVA: 0x00210926 File Offset: 0x0020EB26
	public bool method_9()
	{
		return this.IsForwardHit && this.HittedBallisticCollider.TrajectoryDeviationChance > this.Randoms.GetRandomFloat(this.RandomSeed);
	}

	// Token: 0x0600E567 RID: 58727 RVA: 0x005A8A14 File Offset: 0x005A6C14
	public bool method_10()
	{
		return this.IsForwardHit && this.FragmentationChance + this.HittedBallisticCollider.FragmentationChance > this.Randoms.GetRandomFloat(this.RandomSeed) && this.HittedBallisticCollider.FragmentationChance >= float.Epsilon && this.FragmentationChance >= float.Epsilon;
	}

	// Token: 0x0600E568 RID: 58728 RVA: 0x00210950 File Offset: 0x0020EB50
	public bool method_11()
	{
		return this.DeviationChance >= float.Epsilon;
	}

	// Token: 0x0600E569 RID: 58729 RVA: 0x00210962 File Offset: 0x0020EB62
	public bool method_12()
	{
		return (!this.IsForwardHit && this.HittedBallisticCollider is BodyPartCollider) || this.HittedBallisticCollider.IsPenetrated(this, this.RaycastHit_0.point);
	}

	// Token: 0x0600E56A RID: 58730 RVA: 0x005A8A74 File Offset: 0x005A6C74
	public bool method_13()
	{
		return this.IsForwardHit && this.HittedBallisticCollider.Deflects(this.Float_3, this, this.RaycastHit_0.point, this.HitNormal, this.Vector3_2.normalized) && EftBulletClass.smethod_5(this, 0) < 2;
	}

	// Token: 0x0600E56B RID: 58731 RVA: 0x00210992 File Offset: 0x0020EB92
	public static int smethod_5(EftBulletClass shot, int count = 0)
	{
		if (shot.BulletState == EftBulletClass.EBulletState.RicochetHit)
		{
			count++;
		}
		if (shot.Parent != null)
		{
			count = EftBulletClass.smethod_5(shot.Parent, count);
		}
		return count;
	}

	// Token: 0x0600E56C RID: 58732 RVA: 0x005A8AC8 File Offset: 0x005A6CC8
	public bool method_14(Vector3 prevPosition, Vector3 nextPosition)
	{
		bool result;
		if (!(result = this.method_16(prevPosition, nextPosition, LayerMasksDataAbstractClass.HitMask, LayerMasksDataAbstractClass.HitMask, this.Func_0)) && BackendConfigAbstractClass.Config.UseSpiritPlayer)
		{
			result = this.method_15(prevPosition, nextPosition);
		}
		return result;
	}

	// Token: 0x0600E56D RID: 58733 RVA: 0x005A8B08 File Offset: 0x005A6D08
	public bool method_15(Vector3 prevPosition, Vector3 nextPosition)
	{
		bool result = false;
		PlayerSpirit playerSpirit = this.method_20(prevPosition, nextPosition, LayerMasksDataAbstractClass.SpiritHitMask);
		if (playerSpirit != null)
		{
			playerSpirit.PlayerSync();
			result = this.method_16(prevPosition, nextPosition, LayerMasksDataAbstractClass.SpiritHitMaskSecondPass, 0, this.Func_0);
		}
		return result;
	}

	// Token: 0x0600E56E RID: 58734 RVA: 0x002109BD File Offset: 0x0020EBBD
	public static bool LinecastInBothSides(Vector3 start, Vector3 end, out RaycastHit bestHit, out bool isForwardHit, LayerMask forwardLayerMask, LayerMask backwardLayerMask, Func<RaycastHit, bool> isHitIgnoredTest)
	{
		return EFTPhysicsClass.LinecastInBothSides(start, end, out bestHit, out isForwardHit, forwardLayerMask, backwardLayerMask, EftBulletClass.RaycastHit_1, isHitIgnoredTest);
	}

	// Token: 0x0600E56F RID: 58735 RVA: 0x002109D3 File Offset: 0x0020EBD3
	public static bool IsHitIgnored(IPlayerOwner player, RaycastHit hit, bool isFirstFragment)
	{
		return player != null && ((isFirstFragment && player.HasBodyPartCollider(hit.collider)) || (player.IsAI && hit.collider == player.CharacterController.GetCollider()));
	}

	// Token: 0x0600E570 RID: 58736 RVA: 0x00210A0F File Offset: 0x0020EC0F
	public bool method_16(Vector3 prevPosition, Vector3 nextPosition, LayerMask forwardLayerMask, LayerMask backwardLayerMask, Func<RaycastHit, bool> isHitIgnoredTest)
	{
		return EftBulletClass.LinecastInBothSides(prevPosition, nextPosition, out this.RaycastHit_0, out this.IsForwardHit, forwardLayerMask, backwardLayerMask, isHitIgnoredTest);
	}

	// Token: 0x0600E571 RID: 58737 RVA: 0x005A8B50 File Offset: 0x005A6D50
	public bool method_17(RaycastHit hit)
	{
		bool flag = EftBulletClass.IsHitIgnored(this.Player, hit, this.IsFirstFragment);
		return this.method_18(hit) || flag;
	}

	// Token: 0x0600E572 RID: 58738 RVA: 0x005A8B7C File Offset: 0x005A6D7C
	public bool method_18(RaycastHit hit)
	{
		BaseBallistic y;
		if (!this.method_19(hit, out y))
		{
			return false;
		}
		for (EftBulletClass eftBulletClass = this; eftBulletClass != null; eftBulletClass = eftBulletClass.Parent)
		{
			if (eftBulletClass.HittedBallisticCollider == y && hit.collider != eftBulletClass.HitCollider)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600E573 RID: 58739 RVA: 0x005A8BCC File Offset: 0x005A6DCC
	public bool method_19(RaycastHit hit, out BaseBallistic ballisticCollider)
	{
		ballisticCollider = null;
		return !(hit.collider == null) && (hit.collider.TryGetComponent<BaseBallistic>(out ballisticCollider) || (!(hit.collider.transform.parent == null) && hit.collider.transform.parent.TryGetComponent<BaseBallistic>(out ballisticCollider)));
	}

	// Token: 0x0600E574 RID: 58740 RVA: 0x005A8C38 File Offset: 0x005A6E38
	public PlayerSpirit method_20(Vector3 prevPosition, Vector3 nextPosition, LayerMask layerMask)
	{
		Vector3 direction = nextPosition - prevPosition;
		int num = Physics.RaycastNonAlloc(prevPosition, direction, EftBulletClass.RaycastHit_1, direction.magnitude, layerMask);
		for (int i = 0; i < num; i++)
		{
			RaycastHit raycastHit_ = EftBulletClass.RaycastHit_1[i];
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(raycastHit_.collider);
			if (!(playerByCollider == null) && !(playerByCollider.Spirit == null) && playerByCollider.Spirit.IsActive)
			{
				this.RaycastHit_0 = raycastHit_;
				return playerByCollider.Spirit;
			}
		}
		return null;
	}

	// Token: 0x0600E575 RID: 58741 RVA: 0x00210A29 File Offset: 0x0020EC29
	public void method_21(float deltaTime)
	{
		this.TimeSinceShot += deltaTime;
		EftBulletClass.PredictedTrajectoryCalculation(out this.Vector3_0, out this.Vector3_1, this.TrajectoryInfo, this.TimeSinceShot);
		this.PositionHistory.Add(this.Vector3_0);
	}

	// Token: 0x0600E576 RID: 58742 RVA: 0x005A8CCC File Offset: 0x005A6ECC
	public static float CalculateG1DragCoefficient(float velocity)
	{
		int num = (int)Mathf.Floor(velocity / 343f / 0.05f);
		if (num <= 0)
		{
			return 0f;
		}
		if (num > EftBulletClass.List_0.Count - 1)
		{
			return EftBulletClass.List_0.Last<GStruct443>().ballist;
		}
		float num2 = EftBulletClass.List_0[num - 1].mach * 343f;
		float num3 = EftBulletClass.List_0[num].mach * 343f;
		float ballist = EftBulletClass.List_0[num - 1].ballist;
		return (EftBulletClass.List_0[num].ballist - ballist) / (num3 - num2) * (velocity - num2) + ballist;
	}

	// Token: 0x0600E577 RID: 58743 RVA: 0x00210A67 File Offset: 0x0020EC67
	public static void FormTrajectory(Vector3 zeroPosition, Vector3 zeroVelocity, float bulletMassGram, float bulletDiameterMilimeters, float ballisticCoefficient, out GClass3735 trajectoryInfo)
	{
		trajectoryInfo = Singleton<GameWorld>.Instance.TrajectoryCalculatorPool.Withdraw();
		trajectoryInfo.Initialize(zeroPosition, zeroVelocity, bulletMassGram, bulletDiameterMilimeters, ballisticCoefficient, false);
	}

	// Token: 0x0600E578 RID: 58744 RVA: 0x005A8D78 File Offset: 0x005A6F78
	public static void PredictedTrajectoryCalculation(out Vector3 currentPosition, out Vector3 velocity, GClass3735 trajectoryInfo, float time)
	{
		int maxAllowedLength = trajectoryInfo.MaxAllowedLength;
		if (maxAllowedLength < 2)
		{
			Debug.LogError("Trajectory info is too short!");
		}
		int num = Mathf.Clamp((int)Math.Floor((double)(time / 0.01f)), 0, trajectoryInfo.MaxAllowedLength - 1);
		if (time <= 13f && num + 1 <= maxAllowedLength - 1)
		{
			GStruct442 gstruct = trajectoryInfo[num];
			GStruct442 gstruct2 = trajectoryInfo[num + 1];
			currentPosition = Vector3.Lerp(gstruct.position, gstruct2.position, (time - gstruct.time) / (gstruct2.time - gstruct.time));
			velocity = gstruct.velocity;
			return;
		}
		GStruct442 gstruct3 = trajectoryInfo.Current;
		Vector3 velocity2 = gstruct3.velocity;
		Vector3 position = gstruct3.position;
		float num2 = time - gstruct3.time;
		currentPosition = position + velocity2 * num2 + Physics.gravity * (0.5f * num2 * num2);
		velocity = velocity2 + Physics.gravity * num2;
	}

	// Token: 0x0600E579 RID: 58745 RVA: 0x005A8E84 File Offset: 0x005A7084
	public static void CalculateStartVelocity(float currentPosition, float startPosition, out float startVelocity, float time)
	{
		float y = Physics.gravity.y;
		float num = (currentPosition - startPosition) / time - 0.5f * y * time;
		startVelocity = num - y * time;
	}

	// Token: 0x0600E57A RID: 58746 RVA: 0x00210A8A File Offset: 0x0020EC8A
	public static float TimeToZeroLevel(float startVelocity, float speedRetardation)
	{
		return -2f * startVelocity / (3f * Physics.gravity.y * (1f + speedRetardation));
	}

	// Token: 0x0600E57B RID: 58747 RVA: 0x005A8EB4 File Offset: 0x005A70B4
	public static float TimeToLevel(float deltaHeight, float startVelocity)
	{
		float y = Physics.gravity.y;
		float num;
		float num2;
		EftBulletClass.SquareRoots(3f * y / 2f, startVelocity, deltaHeight).Deconstruct(out num, out num2);
		float num3 = num;
		float num4 = num2;
		if (num3 <= num4)
		{
			return num4;
		}
		return num3;
	}

	// Token: 0x0600E57C RID: 58748 RVA: 0x005A8EF8 File Offset: 0x005A70F8
	public static Tuple<float, float> SquareRoots(float a, float b, float c)
	{
		float num = b * b - 4f * a * c;
		if (num < 0f)
		{
			return new Tuple<float, float>(0f, 0f);
		}
		float num2 = Mathf.Sqrt(num);
		return new Tuple<float, float>((-b + num2) / 2f / a, (-b - num2) / 2f / a);
	}

	// Token: 0x0600E57D RID: 58749 RVA: 0x005A8F50 File Offset: 0x005A7150
	public void DrawGizmos()
	{
		foreach (Vector3 center in this.PositionHistory)
		{
			Gizmos.DrawWireSphere(center, 0.03f);
		}
	}

	// Token: 0x0600E57E RID: 58750 RVA: 0x005A8FA8 File Offset: 0x005A71A8
	public void method_22()
	{
		this.BulletState = EftBulletClass.EBulletState.FragmentationHit;
		int num = GClass2608.Int(this.RandomSeed, this.MinFragmentsCount, this.MaxFragmentsCount - this.MinFragmentsCount);
		if (num == 0)
		{
			this.Fragments.Clear();
			return;
		}
		this.Fragments.Clear();
		float num2 = 1f;
		BodyPartCollider bodyPartCollider = this.HittedBallisticCollider as BodyPartCollider;
		if (bodyPartCollider != null)
		{
			float penetrationDamageMod = bodyPartCollider.penetrationDamageMod;
			AmmoItemClass ammoItemClass = this.Ammo as AmmoItemClass;
			float num3 = (ammoItemClass != null) ? ammoItemClass.PenetrationDamageMod : 0f;
			num2 = (this.PenetrationPower - this.HittedBallisticCollider.PenetrationLevel) / 100f + penetrationDamageMod + num3;
			num2 = Mathf.Clamp(num2, 0f, 1f);
		}
		float damage = this.Damage * num2 * 0.5f / (float)this.MaxFragmentsCount;
		float penetrationPower = this.PenetrationPower * num2 * 0.5f / (float)this.MaxFragmentsCount;
		Vector3 origin = this.HitPoint + this.Direction * 0.002f;
		Vector3 normalized = this.Vector3_1.normalized;
		int num4 = GClass2608.RandomizeInt(this.RandomSeed);
		for (int i = 0; i < num; i++)
		{
			Vector3 normalized2 = (normalized + this.Randoms.GetRandomDirection(num4) * this.HittedBallisticCollider.TrajectoryDeviation).normalized;
			num4 = GClass2608.RandomizeInt(num4);
			EftBulletClass eftBulletClass = EftBulletClass.Create(this.Ammo, this.FragmentIndex + 1, num4, origin, normalized2, this.InitialSpeed, this.Vector3_1.magnitude * Mathf.Min(1f, 1f / (float)this.MaxFragmentsCount * 0.7f), this.BulletMassGram, this.BulletDiameterMilimeters, damage, penetrationPower, this.PenetrationChance * 0.2f, this.RicochetChance * 0.2f, 0f, 1f, 0, 0, this.BallisticCollider_0, this.Randoms, this.BallisticCoefficient, (this.Player != null) ? this.Player.iPlayer.ProfileId : this.PlayerProfileID, this.Weapon, this.FireIndex, this, false);
			EftBulletClass.smethod_4(this.HittedBallisticCollider, this.IsForwardHit, eftBulletClass);
			this.Fragments.Add(eftBulletClass);
		}
	}

	// Token: 0x0600E57F RID: 58751 RVA: 0x005A91F0 File Offset: 0x005A73F0
	public void method_23(bool isHeavyArmorRicochet = false)
	{
		this.BulletState = EftBulletClass.EBulletState.RicochetHit;
		float num = Mathf.Min(1f, this.RicochetChance + this.HittedBallisticCollider.RicochetChance);
		Vector3 vector = this.Vector3_1.normalized - 2f * this.Float_3 * this.HitNormal;
		Vector3 b = this.HittedBallisticCollider.TrajectoryDeviation * this.Randoms.GetRandomDirection(this.RandomSeed);
		EftBulletClass item = EftBulletClass.Create(this.Ammo, this.FragmentIndex + 1, GClass2608.RandomizeInt(this.RandomSeed), this.HitPoint, (isHeavyArmorRicochet ? vector : (vector + b)).normalized, this.InitialSpeed, this.Vector3_1.magnitude * 0.7f, this.BulletMassGram, this.BulletDiameterMilimeters, this.Damage * num * 0.5f, this.PenetrationPower * num * 0.5f, this.PenetrationChance * 0.2f, this.RicochetChance * 0.2f, this.FragmentationChance * 0.2f, 1f, this.MinFragmentsCount, this.MaxFragmentsCount, this.BallisticCollider_0, this.Randoms, this.BallisticCoefficient, (this.Player != null) ? this.Player.iPlayer.ProfileId : this.PlayerProfileID, this.Weapon, this.FireIndex, this, false);
		this.Fragments.Clear();
		this.Fragments.Add(item);
	}

	// Token: 0x0600E580 RID: 58752 RVA: 0x005A9374 File Offset: 0x005A7574
	public void method_24()
	{
		if (this.HittedBallisticCollider.TypeOfMaterial == MaterialType.Chainfence && this.Ammo.GetItemComponent<ExplosiveItemComponentClass>() != null)
		{
			return;
		}
		this.BulletState = EftBulletClass.EBulletState.DeviationHit;
		Vector3 vector = this.method_3();
		Vector3 origin = this.HitPoint + vector * 0.002f;
		float num = 1f;
		float num2 = 1f;
		float num3 = 1f;
		if (this.IsForwardHit)
		{
			BodyPartCollider bodyPartCollider = this.HittedBallisticCollider as BodyPartCollider;
			if (bodyPartCollider != null)
			{
				float penetrationDamageMod = bodyPartCollider.penetrationDamageMod;
				AmmoItemClass ammoItemClass = this.Ammo as AmmoItemClass;
				float num4 = (ammoItemClass != null) ? ammoItemClass.PenetrationDamageMod : 0f;
				num = (this.PenetrationPower - this.HittedBallisticCollider.PenetrationLevel) / 100f + penetrationDamageMod + num4;
				num = Mathf.Clamp(num, 0f, 1f);
				num2 = Mathf.Lerp(0.8f, 1f, this.HittedBallisticCollider.PenetrationChance);
				num3 = Mathf.Lerp(0.2f, 1f, this.HittedBallisticCollider.PenetrationChance);
			}
		}
		EftBulletClass eftBulletClass = EftBulletClass.Create(this.Ammo, this.FragmentIndex, GClass2608.RandomizeInt(this.RandomSeed), origin, vector, this.InitialSpeed, this.Vector3_1.magnitude * num2, this.BulletMassGram, this.BulletDiameterMilimeters, this.Damage * num, this.PenetrationPower * num, this.PenetrationChance * num3, this.RicochetChance * num3, this.FragmentationChance * num3, this.DeviationChance - 0.08f, this.MinFragmentsCount, this.MaxFragmentsCount, this.BallisticCollider_0, this.Randoms, this.BallisticCoefficient, (this.Player != null) ? this.Player.iPlayer.ProfileId : this.PlayerProfileID, this.Weapon, this.FireIndex, this, false);
		EftBulletClass.smethod_4(this.HittedBallisticCollider, this.IsForwardHit, eftBulletClass);
		this.Fragments.Clear();
		this.Fragments.Add(eftBulletClass);
	}

	// Token: 0x0600E581 RID: 58753 RVA: 0x005A9570 File Offset: 0x005A7770
	public int GetAllFragmentsRecursively(EftBulletClass[] shots)
	{
		int num = 0;
		int num2 = 1;
		shots[num] = this;
		for (int i = 0; i < num2; i++)
		{
			List<EftBulletClass> fragments = shots[i].Fragments;
			int count = fragments.Count;
			for (int j = 0; j < count; j++)
			{
				EftBulletClass eftBulletClass = fragments[j];
				shots[num2++] = eftBulletClass;
			}
		}
		return num2;
	}

	// Token: 0x0600E582 RID: 58754 RVA: 0x00210AAC File Offset: 0x0020ECAC
	public void AddClientHitPosition(ShotInfoClass playerHitInfo)
	{
		if (playerHitInfo == null)
		{
			return;
		}
		this.HitArmorItemID = playerHitInfo.HitArmorID;
	}

	// Token: 0x0400AD56 RID: 44374
	[CompilerGenerated]
	[NonSerialized]
	public EftBulletClass.EBulletState EbulletState_0;

	// Token: 0x0400AD57 RID: 44375
	public const float AIR_DENSITY = 1.2f;

	// Token: 0x0400AD58 RID: 44376
	public const float MIN_PENETRATION_POWER = 0f;

	// Token: 0x0400AD59 RID: 44377
	public const float MAX_PENETRATION_POWER = 100f;

	// Token: 0x0400AD5A RID: 44378
	[NonSerialized]
	public const float Float_0 = 0.00033f;

	// Token: 0x0400AD5B RID: 44379
	[NonSerialized]
	public const float Float_1 = 0.002f;

	// Token: 0x0400AD5C RID: 44380
	public const float AERODYNAMIC_COEFFICIENT = 0.0014223f;

	// Token: 0x0400AD5D RID: 44381
	public const float TRAJECTORY_STEP = 0.01f;

	// Token: 0x0400AD5E RID: 44382
	public const int MAX_RICOCHET_COUNT = 2;

	// Token: 0x0400AD5F RID: 44383
	public const float MIN_RICOCHET_ANGLE = 85f;

	// Token: 0x0400AD60 RID: 44384
	public const float MAX_RICOCHET_ANGLE = 160f;

	// Token: 0x0400AD61 RID: 44385
	public Item Ammo;

	// Token: 0x0400AD62 RID: 44386
	public float AmmoLifeTime;

	// Token: 0x0400AD63 RID: 44387
	public int FragmentIndex;

	// Token: 0x0400AD64 RID: 44388
	public int RandomSeed;

	// Token: 0x0400AD65 RID: 44389
	public float ArmorDamage;

	// Token: 0x0400AD66 RID: 44390
	public readonly List<Vector3> PositionHistory = new List<Vector3>(30);

	// Token: 0x0400AD67 RID: 44391
	public Vector3 MasterOrigin;

	// Token: 0x0400AD68 RID: 44392
	public Vector3 Direction;

	// Token: 0x0400AD69 RID: 44393
	public float InitialSpeed;

	// Token: 0x0400AD6A RID: 44394
	public float Speed;

	// Token: 0x0400AD6B RID: 44395
	public float DamageDegradationCoefficient;

	// Token: 0x0400AD6C RID: 44396
	public float Damage;

	// Token: 0x0400AD6D RID: 44397
	public float PenetrationPower;

	// Token: 0x0400AD6E RID: 44398
	public float BulletMassGram;

	// Token: 0x0400AD6F RID: 44399
	public float BulletDiameterMilimeters;

	// Token: 0x0400AD70 RID: 44400
	public float PenetrationChance;

	// Token: 0x0400AD71 RID: 44401
	public float RicochetChance;

	// Token: 0x0400AD72 RID: 44402
	public float FragmentationChance;

	// Token: 0x0400AD73 RID: 44403
	public float DeviationChance = 1f;

	// Token: 0x0400AD74 RID: 44404
	public MongoID? BlockedBy;

	// Token: 0x0400AD75 RID: 44405
	public bool DelayedDamage;

	// Token: 0x0400AD76 RID: 44406
	public MongoID? DeflectedBy;

	// Token: 0x0400AD77 RID: 44407
	public MongoID? HitArmorItemID;

	// Token: 0x0400AD78 RID: 44408
	public int MinFragmentsCount;

	// Token: 0x0400AD79 RID: 44409
	public int MaxFragmentsCount;

	// Token: 0x0400AD7A RID: 44410
	public float TimeSinceShot;

	// Token: 0x0400AD7B RID: 44411
	public Vector3 StartPosition;

	// Token: 0x0400AD7C RID: 44412
	public Vector3 StartVelocity;

	// Token: 0x0400AD7D RID: 44413
	public GClass3735 TrajectoryInfo;

	// Token: 0x0400AD7E RID: 44414
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400AD7F RID: 44415
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400AD80 RID: 44416
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400AD81 RID: 44417
	public BallisticCollider HittedBallisticCollider;

	// Token: 0x0400AD82 RID: 44418
	[CanBeNull]
	[NonSerialized]
	public BallisticCollider BallisticCollider_0;

	// Token: 0x0400AD83 RID: 44419
	public GInterface470 Randoms;

	// Token: 0x0400AD84 RID: 44420
	[NonSerialized]
	public RaycastHit RaycastHit_0;

	// Token: 0x0400AD85 RID: 44421
	public bool IsForwardHit;

	// Token: 0x0400AD86 RID: 44422
	public bool AvoidAdditionalDamage;

	// Token: 0x0400AD87 RID: 44423
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400AD88 RID: 44424
	public readonly List<EftBulletClass> Fragments = new List<EftBulletClass>(15);

	// Token: 0x0400AD89 RID: 44425
	public IPlayerOwner Player;

	// Token: 0x0400AD8A RID: 44426
	public string PlayerProfileID;

	// Token: 0x0400AD8B RID: 44427
	public Item Weapon;

	// Token: 0x0400AD8C RID: 44428
	public int FireIndex;

	// Token: 0x0400AD8D RID: 44429
	public EftBulletClass Parent;

	// Token: 0x0400AD8E RID: 44430
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400AD8F RID: 44431
	[NonSerialized]
	public Func<RaycastHit, bool> Func_0;

	// Token: 0x0400AD90 RID: 44432
	[NonSerialized]
	public Collider[] Collider_0 = new Collider[16];

	// Token: 0x0400AD91 RID: 44433
	public bool ShotProcessed;

	// Token: 0x0400AD92 RID: 44434
	[NonSerialized]
	public const int Int_0 = 200;

	// Token: 0x0400AD93 RID: 44435
	[NonSerialized]
	public static Stack<EftBulletClass> Stack_0;

	// Token: 0x0400AD94 RID: 44436
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x0400AD95 RID: 44437
	[NonSerialized]
	public static List<GStruct443> List_0 = new List<GStruct443>
	{
		new GStruct443(0f, 0.2629f),
		new GStruct443(0.05f, 0.2558f),
		new GStruct443(0.1f, 0.2487f),
		new GStruct443(0.15f, 0.2413f),
		new GStruct443(0.2f, 0.2344f),
		new GStruct443(0.25f, 0.2278f),
		new GStruct443(0.3f, 0.2214f),
		new GStruct443(0.35f, 0.2155f),
		new GStruct443(0.4f, 0.2104f),
		new GStruct443(0.45f, 0.2061f),
		new GStruct443(0.5f, 0.2032f),
		new GStruct443(0.55f, 0.202f),
		new GStruct443(0.6f, 0.2034f),
		new GStruct443(0.7f, 0.2165f),
		new GStruct443(0.725f, 0.223f),
		new GStruct443(0.75f, 0.2313f),
		new GStruct443(0.775f, 0.2417f),
		new GStruct443(0.8f, 0.2546f),
		new GStruct443(0.825f, 0.2706f),
		new GStruct443(0.85f, 0.2901f),
		new GStruct443(0.875f, 0.3136f),
		new GStruct443(0.9f, 0.3415f),
		new GStruct443(0.925f, 0.3734f),
		new GStruct443(0.95f, 0.4084f),
		new GStruct443(0.975f, 0.4448f),
		new GStruct443(1f, 0.4805f),
		new GStruct443(1.025f, 0.5136f),
		new GStruct443(1.05f, 0.5427f),
		new GStruct443(1.075f, 0.5677f),
		new GStruct443(1.1f, 0.5883f),
		new GStruct443(1.125f, 0.6053f),
		new GStruct443(1.15f, 0.6191f),
		new GStruct443(1.2f, 0.6393f),
		new GStruct443(1.25f, 0.6518f),
		new GStruct443(1.3f, 0.6589f),
		new GStruct443(1.35f, 0.6621f),
		new GStruct443(1.4f, 0.6625f),
		new GStruct443(1.45f, 0.6607f),
		new GStruct443(1.5f, 0.6573f),
		new GStruct443(1.55f, 0.6528f),
		new GStruct443(1.6f, 0.6474f),
		new GStruct443(1.65f, 0.6413f),
		new GStruct443(1.7f, 0.6347f),
		new GStruct443(1.75f, 0.628f),
		new GStruct443(1.8f, 0.621f),
		new GStruct443(1.85f, 0.6141f),
		new GStruct443(1.9f, 0.6072f),
		new GStruct443(1.95f, 0.6003f),
		new GStruct443(2f, 0.5934f),
		new GStruct443(2.05f, 0.5867f),
		new GStruct443(2.1f, 0.5804f),
		new GStruct443(2.15f, 0.5743f),
		new GStruct443(2.2f, 0.5685f),
		new GStruct443(2.25f, 0.563f),
		new GStruct443(2.3f, 0.5577f),
		new GStruct443(2.35f, 0.5527f),
		new GStruct443(2.4f, 0.5481f),
		new GStruct443(2.45f, 0.5438f),
		new GStruct443(2.5f, 0.5397f),
		new GStruct443(2.6f, 0.5325f),
		new GStruct443(2.7f, 0.5264f),
		new GStruct443(2.8f, 0.5211f),
		new GStruct443(2.9f, 0.5168f),
		new GStruct443(3f, 0.5133f),
		new GStruct443(3.1f, 0.5105f),
		new GStruct443(3.2f, 0.5084f),
		new GStruct443(3.3f, 0.5067f),
		new GStruct443(3.4f, 0.5054f),
		new GStruct443(3.5f, 0.504f),
		new GStruct443(3.6f, 0.503f),
		new GStruct443(3.7f, 0.5022f),
		new GStruct443(3.8f, 0.5016f),
		new GStruct443(3.9f, 0.501f),
		new GStruct443(4f, 0.5006f),
		new GStruct443(4.2f, 0.4998f),
		new GStruct443(4.4f, 0.4995f),
		new GStruct443(4.6f, 0.4992f),
		new GStruct443(4.8f, 0.499f),
		new GStruct443(5f, 0.4988f)
	};

	// Token: 0x0400AD96 RID: 44438
	public float TimeLeftSinceFrameStart;

	// Token: 0x0400AD97 RID: 44439
	[NonSerialized]
	public static RaycastHit[] RaycastHit_1 = new RaycastHit[32];

	// Token: 0x02003398 RID: 13208
	public enum EBulletState
	{
		// Token: 0x04011360 RID: 70496
		Flying,
		// Token: 0x04011361 RID: 70497
		DeviationHit,
		// Token: 0x04011362 RID: 70498
		RicochetHit,
		// Token: 0x04011363 RID: 70499
		FragmentationHit,
		// Token: 0x04011364 RID: 70500
		StopHit
	}
}
