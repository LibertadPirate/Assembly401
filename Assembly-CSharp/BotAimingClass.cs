using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02000495 RID: 1173
public class BotAimingClass : IBotAiming
{
	// Token: 0x14000062 RID: 98
	// (add) Token: 0x0600271A RID: 10010 RVA: 0x0030F6F0 File Offset: 0x0030D8F0
	// (remove) Token: 0x0600271B RID: 10011 RVA: 0x0030F728 File Offset: 0x0030D928
	public event Action<Vector3> OnSettingsTarget
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3> action = this.action_0;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				Action<Vector3> value2 = (Action<Vector3>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170006A7 RID: 1703
	// (get) Token: 0x0600271C RID: 10012 RVA: 0x00190D0B File Offset: 0x0018EF0B
	// (set) Token: 0x0600271D RID: 10013 RVA: 0x00190D13 File Offset: 0x0018EF13
	public float LastSpreadCount { get; set; }

	// Token: 0x170006A8 RID: 1704
	// (get) Token: 0x0600271E RID: 10014 RVA: 0x00190D1C File Offset: 0x0018EF1C
	// (set) Token: 0x0600271F RID: 10015 RVA: 0x00190D24 File Offset: 0x0018EF24
	public float LastAimTime { get; set; }

	// Token: 0x170006A9 RID: 1705
	// (get) Token: 0x06002720 RID: 10016 RVA: 0x00190D2D File Offset: 0x0018EF2D
	// (set) Token: 0x06002721 RID: 10017 RVA: 0x00190D35 File Offset: 0x0018EF35
	public bool HardAim { get; set; }

	// Token: 0x170006AA RID: 1706
	// (get) Token: 0x06002722 RID: 10018 RVA: 0x00190D3E File Offset: 0x0018EF3E
	// (set) Token: 0x06002723 RID: 10019 RVA: 0x00190D46 File Offset: 0x0018EF46
	public BotGlobalAimingSettings AimingSettings { get; set; }

	// Token: 0x170006AB RID: 1707
	// (get) Token: 0x06002724 RID: 10020 RVA: 0x00190D4F File Offset: 0x0018EF4F
	public bool Boolean_0
	{
		get
		{
			return this.Float_12 > Time.time;
		}
	}

	// Token: 0x170006AC RID: 1708
	// (get) Token: 0x06002726 RID: 10022 RVA: 0x00190D5E File Offset: 0x0018EF5E
	// (set) Token: 0x06002725 RID: 10021 RVA: 0x0030F760 File Offset: 0x0030D960
	public AimStatus Status
	{
		get
		{
			return this.AimStatus_0;
		}
		set
		{
			if (this.AimStatus_0 != value && this.BotOwner_0.BotState == EBotState.Active)
			{
				this.AimStatus_0 = value;
				bool flag;
				if ((flag = ((this.Bool_0 || this.BotOwner_0.Memory.IsInCover || this.method_1()) && this.AimStatus_0 != AimStatus.NoTarget && this.method_0())) != this.BotOwner_0.WeaponManager.ShootController.IsAiming)
				{
					this.BotOwner_0.WeaponManager.ShootController.SetAim(flag);
				}
				this.HardAim = flag;
				if (this.AimStatus_0 == AimStatus.AimComplete)
				{
					this.BotOwner_0.BotPersonalStats.Aim(this.EndTargetPoint, this.Float_7);
				}
			}
		}
	}

	// Token: 0x170006AD RID: 1709
	// (get) Token: 0x06002727 RID: 10023 RVA: 0x00190D66 File Offset: 0x0018EF66
	// (set) Token: 0x06002728 RID: 10024 RVA: 0x00190D6E File Offset: 0x0018EF6E
	public Vector3 EndTargetPoint
	{
		get
		{
			return this.Vector3_1;
		}
		set
		{
			this.Vector3_1 = value;
			this.method_2();
		}
	}

	// Token: 0x170006AE RID: 1710
	// (get) Token: 0x06002729 RID: 10025 RVA: 0x00190D7D File Offset: 0x0018EF7D
	public bool IsReady
	{
		get
		{
			return this.AimStatus_0 == AimStatus.AimComplete;
		}
	}

	// Token: 0x170006AF RID: 1711
	// (get) Token: 0x0600272A RID: 10026 RVA: 0x00190D88 File Offset: 0x0018EF88
	// (set) Token: 0x0600272B RID: 10027 RVA: 0x00190D90 File Offset: 0x0018EF90
	public bool AlwaysTurnOnLight { get; set; }

	// Token: 0x170006B0 RID: 1712
	// (get) Token: 0x0600272C RID: 10028 RVA: 0x00190D99 File Offset: 0x0018EF99
	// (set) Token: 0x0600272D RID: 10029 RVA: 0x00190DA1 File Offset: 0x0018EFA1
	public Vector3 RealTargetPoint { get; set; }

	// Token: 0x170006B1 RID: 1713
	// (get) Token: 0x0600272E RID: 10030 RVA: 0x00190DAA File Offset: 0x0018EFAA
	// (set) Token: 0x0600272F RID: 10031 RVA: 0x00190DB2 File Offset: 0x0018EFB2
	public float LastDist2Target { get; set; }

	// Token: 0x06002730 RID: 10032 RVA: 0x0030F820 File Offset: 0x0030DA20
	public BotAimingClass(BotOwner owner)
	{
		this.AlwaysTurnOnLight = false;
		this.BotHitAffectClass = new BotHitAffectClass(owner);
		this.BotOwner_0 = owner;
		this.BifacialTransform_0 = this.BotOwner_0.WeaponRoot;
		this.BotDifficultySettingsClass = this.BotOwner_0.Settings;
	}

	// Token: 0x06002731 RID: 10033 RVA: 0x0030F88C File Offset: 0x0030DA8C
	public void Activate()
	{
		this.AimingSettings = this.BotOwner_0.Settings.FileSettings.Aiming;
		this.Bool_0 = GClass856.IsTrue100(this.AimingSettings.AIMING_ON_WAY);
		this.AlwaysTurnOnLight = GClass856.IsTrue100(this.AimingSettings.ANYTIME_LIGHT_WHEN_AIM_100);
		this.Int_4 = GClass856.RandomInclude(this.AimingSettings.BAD_SHOOTS_MIN, this.AimingSettings.BAD_SHOOTS_MAX);
		this.Float_13 = this.AimingSettings.START_TIME_COEF;
	}

	// Token: 0x06002732 RID: 10034 RVA: 0x0030F914 File Offset: 0x0030DB14
	public void GetHit(DamageInfoStruct damageInfo)
	{
		if (GClass856.Random(0f, 100f) < this.AimingSettings.DAMAGE_TO_DISCARD_AIM_0_100)
		{
			this.BotHitAffectClass.DoAffection();
			return;
		}
		this.Float_7 += GClass856.Random(this.AimingSettings.MIN_TIME_DISCARD_AIM_SEC, this.AimingSettings.MAX_TIME_DISCARD_AIM_SEC);
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x0030F974 File Offset: 0x0030DB74
	public void DrawGizmosSelected()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(this.RealTargetPoint, this.GetCurRadius());
		Gizmos.color = Color.green;
		Gizmos.DrawLine(this.BotOwner_0.MyHead.position, this.EndTargetPoint);
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x00190DBB File Offset: 0x0018EFBB
	public void ManualUpdate()
	{
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x00190DBD File Offset: 0x0018EFBD
	public void RotateX(float angToRotate)
	{
	}

	// Token: 0x06002736 RID: 10038 RVA: 0x00190DBF File Offset: 0x0018EFBF
	public void RotateY(float deltaAngle)
	{
	}

	// Token: 0x06002737 RID: 10039 RVA: 0x00190DC1 File Offset: 0x0018EFC1
	public void SetWeapon(Weapon weapon)
	{
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x00190DC3 File Offset: 0x0018EFC3
	public void SetTracers(bool isTracers)
	{
	}

	// Token: 0x06002739 RID: 10041 RVA: 0x00190DC5 File Offset: 0x0018EFC5
	public void LoseTarget()
	{
		this.Status = AimStatus.NoTarget;
		this.HardAim = false;
		BotWeaponManager weaponManager = this.BotOwner_0.WeaponManager;
		if (weaponManager == null)
		{
			return;
		}
		IFirearmHandsController shootController = weaponManager.ShootController;
		if (shootController == null)
		{
			return;
		}
		shootController.SetAim(this.HardAim);
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x0030F9C4 File Offset: 0x0030DBC4
	public void SetTarget(Vector3 trg)
	{
		if ((this.RealTargetPoint - trg).sqrMagnitude > 0f)
		{
			Action<Vector3> action = this.action_0;
			if (action != null)
			{
				action(trg);
			}
		}
		switch (this.AimStatus_0)
		{
		case AimStatus.Aiming:
		case AimStatus.AimComplete:
			this.method_4(trg);
			return;
		case AimStatus.NoTarget:
			this.method_5(trg);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600273B RID: 10043 RVA: 0x00190DFA File Offset: 0x0018EFFA
	public void SetNextAimingDelay(float nextAimingDelay)
	{
		if (this.Float_10 < nextAimingDelay)
		{
			this.Float_10 = nextAimingDelay;
		}
	}

	// Token: 0x0600273C RID: 10044 RVA: 0x0030FA28 File Offset: 0x0030DC28
	public void ShootDone(Weapon weapon)
	{
		float magnitude = (this.EndTargetPoint - this.BifacialTransform_0.position).magnitude;
		Debug.DrawRay(this.BifacialTransform_0.position, GClass855.NormalizeFastSelf(this.BotOwner_0.LookDirection) * magnitude, Color.green, 2f);
		Debug.DrawLine(this.BifacialTransform_0.position, this.EndTargetPoint, Color.red, 2f);
		this.EndTargetPoint - this.RealTargetPoint;
	}

	// Token: 0x0600273D RID: 10045 RVA: 0x0030FAB8 File Offset: 0x0030DCB8
	public void NodeUpdate()
	{
		this.Float_5 += Time.deltaTime;
		this.method_2();
		if (this.Float_5 > this.Float_7)
		{
			float value = (this.AimingSettings.MAX_AIM_PRECICING - this.Float_5 * this.BotOwner_0.Settings.Current.CurrentPrecicingSpeed) / this.AimingSettings.MAX_AIM_PRECICING;
			this.Float_13 = Mathf.Clamp(value, this.AimingSettings.MAX_AIMING_UPGRADE_BY_TIME, 1f);
			this.Status = AimStatus.AimComplete;
			Vector3 dir = this.BotHitAffectClass.Affect(this.Vector3_0);
			this.method_11(dir);
			return;
		}
		this.Status = AimStatus.Aiming;
		float num = this.Float_5 / this.Float_7;
		float t = num * num;
		Vector3 dir2 = Vector3.Lerp(this.Vector3_6, this.Vector3_0, t);
		Vector3 dir3 = this.BotHitAffectClass.Affect(dir2);
		this.method_11(dir3);
	}

	// Token: 0x0600273E RID: 10046 RVA: 0x00190E0C File Offset: 0x0018F00C
	public void Panic()
	{
		this.Float_12 = Time.time + this.AimingSettings.PANIC_TIME;
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x00190E25 File Offset: 0x0018F025
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawRay(this.Vector3_3, this.Vector3_2);
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x00190E42 File Offset: 0x0018F042
	public void DebugDraw()
	{
		Debug.DrawLine(this.BifacialTransform_0.position, this.EndTargetPoint, Color.yellow);
		Debug.DrawLine(this.BifacialTransform_0.position, this.RealTargetPoint, Color.red);
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x0030FBA0 File Offset: 0x0030DDA0
	public void Move(float speed = 0f)
	{
		float a = speed * Time.deltaTime;
		this.Float_8 = Mathf.Lerp(a, this.Float_8, 0.1f);
		this.Bool_1 = (this.Float_8 > this.AimingSettings.BOT_MOVE_IF_DELTA);
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x00190E7A File Offset: 0x0018F07A
	public void NextShotMiss(int missCount)
	{
		this.Int_0 = missCount;
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x0030FBE8 File Offset: 0x0030DDE8
	public void TriggerPressedDone()
	{
		this.Int_1++;
		if (this.Int_1 > this.Int_3)
		{
			this.Int_3 = GClass856.RandomInclude(this.AimingSettings.RECALC_MUST_TIME_MIN, this.AimingSettings.RECALC_MUST_TIME_MAX);
			this.Bool_2 = true;
		}
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x00190E83 File Offset: 0x0018F083
	public float GetCurRadius()
	{
		return this.Float_13 * this.LastSpreadCount;
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x0030FC3C File Offset: 0x0030DE3C
	public override string ToString()
	{
		return (this.Float_5 / this.Float_7).ToString("0.00") + " %  " + this.AimStatus_0.ToString();
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x0030FC80 File Offset: 0x0030DE80
	public bool method_0()
	{
		if (this.BotOwner_0.Settings.FileSettings.Aiming.HARD_AIM_CHANCE_100 > 100)
		{
			this.Bool_3 = true;
			return this.Bool_3;
		}
		if (Time.time > this.Float_11)
		{
			this.Bool_3 = GClass856.IsTrue100((float)this.BotOwner_0.Settings.FileSettings.Aiming.HARD_AIM_CHANCE_100);
			this.Float_11 = Time.time + 10f;
		}
		return this.Bool_3;
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x0030FD04 File Offset: 0x0030DF04
	public bool method_1()
	{
		if (this.BotOwner_0.Brain != null && this.BotOwner_0.Brain.LastDecision != null)
		{
			BotLogicDecision? lastDecision = this.BotOwner_0.Brain.LastDecision;
			if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.shootFromPlace & lastDecision != null))
			{
				lastDecision = this.BotOwner_0.Brain.LastDecision;
				if (!(lastDecision.GetValueOrDefault() == BotLogicDecision.dogFight & lastDecision != null))
				{
					lastDecision = this.BotOwner_0.Brain.LastDecision;
					return lastDecision.GetValueOrDefault() == BotLogicDecision.lay & lastDecision != null;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x0030FDB0 File Offset: 0x0030DFB0
	public void method_2()
	{
		Vector3 vector = this.Vector3_1 - this.BifacialTransform_0.position;
		if (vector.sqrMagnitude > 2.25f)
		{
			this.Vector3_3 = this.BifacialTransform_0.position;
			this.Vector3_0 = vector;
			return;
		}
		float num = this.method_3(vector);
		float num2 = 1.5f;
		if (this.BotOwner_0.GetPlayer.PoseLevel < 0.9f)
		{
			num2 = 0.9f;
		}
		Vector3 vector2 = this.BotOwner_0.LookDirection;
		vector2.y = 0f;
		vector2 = GClass855.NormalizeFastSelf(vector2);
		Vector3 vector3 = new Vector3(this.BotOwner_0.Position.x, this.BotOwner_0.Position.y + num2, this.BotOwner_0.Position.z);
		if (num > 0.25f)
		{
			Vector3 vector4 = GClass855.Rotate90(vector2, GClass855.SideTurn.right);
			vector4 *= 0.4f;
			vector3 += vector4;
		}
		Vector3 vector3_ = this.Vector3_1 - vector3;
		this.Vector3_3 = vector3;
		this.Vector3_0 = vector3_;
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x00190E92 File Offset: 0x0018F092
	public float method_3(Vector3 v)
	{
		return v.x * v.x + v.z * v.z;
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x0030FEC4 File Offset: 0x0030E0C4
	public void method_4(Vector3 target)
	{
		if (this.Bool_2)
		{
			this.method_5(target);
			return;
		}
		Vector3 vector = target - this.RealTargetPoint;
		bool flag = Mathf.Abs(vector.y) > this.AimingSettings.RECLC_Y_DIST;
		vector.y = 0f;
		if (flag | vector.sqrMagnitude > this.AimingSettings.RECALC_SQR_DIST)
		{
			this.method_5(target);
		}
		else
		{
			this.method_12(target);
		}
		this.method_13();
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x0030FF40 File Offset: 0x0030E140
	public void method_5(Vector3 v)
	{
		this.Bool_2 = false;
		this.BotOwner_0.Mover.Sprint(false, true);
		this.Int_1 = 0;
		this.Status = AimStatus.Aiming;
		this.Vector3_6 = this.BotOwner_0.LookDirection;
		this.RealTargetPoint = v;
		this.method_6(true);
		this.Float_5 = 0f;
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x0030FFA0 File Offset: 0x0030E1A0
	public void method_6(bool withTimeRecalc)
	{
		Vector3 to = this.RealTargetPoint - this.BifacialTransform_0.position;
		float num = Vector3.Angle(this.Vector3_6, to);
		this.LastDist2Target = to.magnitude;
		this.Float_9 = Time.time;
		this.Vector3_4 = this.method_9(this.LastDist2Target, num, 1f);
		if (withTimeRecalc)
		{
			this.Float_7 = this.method_7(this.LastDist2Target, num);
		}
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x00310018 File Offset: 0x0030E218
	public float method_7(float dist, float ang)
	{
		float num = 1f;
		if (this.Bool_1)
		{
			num *= this.AimingSettings.TIME_COEF_IF_MOVE;
		}
		float num2 = this.Boolean_0 ? this.AimingSettings.PANIC_COEF : 1f;
		float num3 = this.BotDifficultySettingsClass.Curv.AimAngCoef.Evaluate(ang);
		float num4 = this.BotDifficultySettingsClass.Curv.AimTime2Dist.Evaluate(dist);
		float num5 = 1f;
		if (this.BotOwner_0.Memory.IsInCover)
		{
			num5 = this.AimingSettings.COEF_FROM_COVER;
		}
		float num6 = num5 * this.AimingSettings.BOTTOM_COEF;
		float num7 = num3 * num4 * this.BotDifficultySettingsClass.Current.CurrentAccuratySpeed * num2;
		float num8 = (num6 + num7 + this.Float_10) * num;
		float max_AIM_TIME = this.AimingSettings.MAX_AIM_TIME;
		if (num8 > max_AIM_TIME)
		{
			num8 = max_AIM_TIME;
		}
		this.Float_10 = 0f;
		this.LastAimTime = num8;
		return num8;
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x00310110 File Offset: 0x0030E310
	public float method_8(float dist)
	{
		float f = this.BotOwner_0.WeaponManager.WeaponAIPreset.BaseShift + dist;
		float p = this.BotOwner_0.WeaponManager.IsCloseWeapon ? this.AimingSettings.SCATTERING_DIST_MODIF_CLOSE : this.AimingSettings.SCATTERING_DIST_MODIF;
		float num = Mathf.Pow(f, p);
		float num2 = this.BotOwner_0.WeaponManager.IsCloseWeapon ? this.BotDifficultySettingsClass.Current.CurrentScatteringClose : this.BotDifficultySettingsClass.Current.CurrentScattering;
		return num * num2;
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x0031019C File Offset: 0x0030E39C
	public Vector3 method_9(float dist, float angCoef, float additionCoef = 1f)
	{
		if (this.AimingSettings.DIST_TO_SHOOT_NO_OFFSET > dist)
		{
			return Vector3.zero;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy != null)
		{
			int shootByTarget = this.BotOwner_0.BotPersonalStats.GetShootByTarget(goalEnemy);
			int num = this.method_10(dist);
			if (shootByTarget < num)
			{
				flag = true;
			}
		}
		this.LastSpreadCount = this.method_8(dist) * additionCoef;
		if (this.Boolean_0)
		{
			this.LastSpreadCount *= this.AimingSettings.PANIC_ACCURATY_COEF;
		}
		if (this.HardAim)
		{
			this.LastSpreadCount *= this.AimingSettings.HARD_AIM;
		}
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.LastSpreadCount *= this.BotOwner_0.Settings.FileSettings.Lay.LAY_AIM;
		}
		if (this.Bool_1)
		{
			this.LastSpreadCount *= this.AimingSettings.COEF_IF_MOVE;
		}
		float num2 = 0f;
		float y = 0f;
		float num3 = 0f;
		float xz_COEF = this.BotOwner_0.WeaponManager.WeaponAIPreset.XZ_COEF;
		float num4 = Mathf.Clamp(angCoef, 0f, 60f);
		float num5 = 2f * dist * Mathf.Sin(0.017453292f * num4 / 2f) * xz_COEF + this.LastSpreadCount;
		float num6 = this.LastSpreadCount * this.AimingSettings.Y_TOP_OFFSET_COEF;
		float num7 = -this.LastSpreadCount * this.AimingSettings.Y_BOTTOM_OFFSET_COEF;
		AimingType aimingType = this.BotOwner_0.Settings.FileSettings.Core.AimingType;
		if (aimingType != AimingType.normal)
		{
			if (aimingType == AimingType.regular)
			{
				num2 = GClass856.Random(-num5, num5);
				y = GClass856.Random(num7, num6);
				num3 = GClass856.Random(-num5, num5);
			}
		}
		else
		{
			num2 = GClass855.RandomNormal(-num5, num5);
			y = GClass855.RandomNormal(num7, num6);
			num3 = GClass855.RandomNormal(-num5, num5);
		}
		if (this.Int_0 > 0)
		{
			this.Int_0--;
			y = this.AimingSettings.NEXT_SHOT_MISS_Y_OFFSET;
		}
		if (flag)
		{
			float x = (num2 > 0f) ? this.AimingSettings.BAD_SHOOTS_OFFSET : (-this.AimingSettings.BAD_SHOOTS_OFFSET);
			float z = (num3 > 0f) ? this.AimingSettings.BAD_SHOOTS_OFFSET : (-this.AimingSettings.BAD_SHOOTS_OFFSET);
			this.Vector3_5 = new Vector3(x, 0f, z);
		}
		else
		{
			this.Vector3_5 = Vector3.zero;
		}
		return new Vector3(num2, y, num3);
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x00190EAF File Offset: 0x0018F0AF
	public int method_10(float dist)
	{
		return this.Int_4 + (int)(this.AimingSettings.BAD_SHOOTS_MAIN_COEF * Mathf.Log(1.2f + dist * 0.2f));
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x00190ED7 File Offset: 0x0018F0D7
	public void method_11(Vector3 dir)
	{
		this.Vector3_2 = dir;
		this.BotOwner_0.Steering.LookToDirection(dir, 500f);
		this.BotOwner_0.Steering.SetYByDir(this.Vector3_0);
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x00190F0C File Offset: 0x0018F10C
	public void method_12(Vector3 v)
	{
		if (Time.time - this.Float_9 > this.AimingSettings.OFFSET_RECAL_ANYWAY_TIME)
		{
			this.method_6(false);
		}
		this.RealTargetPoint = v;
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x0031042C File Offset: 0x0030E62C
	public void method_13()
	{
		if (DebugBotData.UseDebugData && DebugBotData.Instance.TrueAim)
		{
			this.EndTargetPoint = this.RealTargetPoint;
			return;
		}
		this.EndTargetPoint = this.RealTargetPoint + this.Vector3_5 + this.Float_13 * (this.Vector3_4 + this.BotOwner_0.RecoilData.RecoilOffset);
	}

	// Token: 0x06002754 RID: 10068 RVA: 0x00190F35 File Offset: 0x0018F135
	public void Dispose()
	{
	}

	// Token: 0x04001B35 RID: 6965
	[NonSerialized]
	public const float Float_0 = 60f;

	// Token: 0x04001B36 RID: 6966
	[NonSerialized]
	public const float Float_1 = 0.4f;

	// Token: 0x04001B37 RID: 6967
	[NonSerialized]
	public const float Float_2 = 0.9f;

	// Token: 0x04001B38 RID: 6968
	[NonSerialized]
	public const float Float_3 = 2.25f;

	// Token: 0x04001B39 RID: 6969
	[NonSerialized]
	public const float Float_4 = 1.5f;

	// Token: 0x04001B3A RID: 6970
	public bool CanChangePart;

	// Token: 0x04001B3B RID: 6971
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001B3C RID: 6972
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001B3D RID: 6973
	[NonSerialized]
	public float Float_6;

	// Token: 0x04001B3E RID: 6974
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001B3F RID: 6975
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001B40 RID: 6976
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001B41 RID: 6977
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001B42 RID: 6978
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001B43 RID: 6979
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x04001B44 RID: 6980
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001B45 RID: 6981
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04001B46 RID: 6982
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x04001B47 RID: 6983
	[NonSerialized]
	public float Float_10;

	// Token: 0x04001B48 RID: 6984
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04001B49 RID: 6985
	[NonSerialized]
	public int Int_0;

	// Token: 0x04001B4A RID: 6986
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04001B4B RID: 6987
	[NonSerialized]
	public Vector3 Vector3_5;

	// Token: 0x04001B4C RID: 6988
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x04001B4D RID: 6989
	[NonSerialized]
	public float Float_11 = -1f;

	// Token: 0x04001B4E RID: 6990
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04001B4F RID: 6991
	[NonSerialized]
	public float Float_12;

	// Token: 0x04001B50 RID: 6992
	[NonSerialized]
	public BotDifficultySettingsClass BotDifficultySettingsClass;

	// Token: 0x04001B51 RID: 6993
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001B52 RID: 6994
	[NonSerialized]
	public Vector3 Vector3_6;

	// Token: 0x04001B53 RID: 6995
	[NonSerialized]
	public AimStatus AimStatus_0;

	// Token: 0x04001B54 RID: 6996
	[NonSerialized]
	public float Float_13 = 1f;

	// Token: 0x04001B55 RID: 6997
	[NonSerialized]
	public BotHitAffectClass BotHitAffectClass;

	// Token: 0x04001B56 RID: 6998
	[NonSerialized]
	public int Int_2;

	// Token: 0x04001B57 RID: 6999
	[NonSerialized]
	public int Int_3 = 2;

	// Token: 0x04001B58 RID: 7000
	[NonSerialized]
	public int Int_4;

	// Token: 0x04001B59 RID: 7001
	[CompilerGenerated]
	private Action<Vector3> action_0;

	// Token: 0x04001B5A RID: 7002
	[CompilerGenerated]
	[NonSerialized]
	public float Float_14;

	// Token: 0x04001B5B RID: 7003
	[CompilerGenerated]
	[NonSerialized]
	public float Float_15;

	// Token: 0x04001B5C RID: 7004
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001B5D RID: 7005
	[CompilerGenerated]
	[NonSerialized]
	public BotGlobalAimingSettings BotGlobalAimingSettings_0;

	// Token: 0x04001B5E RID: 7006
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001B5F RID: 7007
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_7;

	// Token: 0x04001B60 RID: 7008
	[CompilerGenerated]
	[NonSerialized]
	public float Float_16;
}
