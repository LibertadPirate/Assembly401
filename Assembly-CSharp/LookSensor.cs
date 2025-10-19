using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using EFT.Weather;
using UnityEngine;

// Token: 0x020004A4 RID: 1188
public class LookSensor : GInterface13
{
	// Token: 0x170006D7 RID: 1751
	// (get) Token: 0x06002832 RID: 10290 RVA: 0x0019167C File Offset: 0x0018F87C
	public Vector3 ShootStartPos
	{
		get
		{
			return this.LookSensorShootPosition.ShootStartPos;
		}
	}

	// Token: 0x170006D8 RID: 1752
	// (get) Token: 0x06002833 RID: 10291 RVA: 0x00191689 File Offset: 0x0018F889
	// (set) Token: 0x06002834 RID: 10292 RVA: 0x00191691 File Offset: 0x0018F891
	public LayerMask Mask { get; set; }

	// Token: 0x170006D9 RID: 1753
	// (get) Token: 0x06002835 RID: 10293 RVA: 0x0019169A File Offset: 0x0018F89A
	public float PreferedShootDist
	{
		get
		{
			if (this.PreferedFireDist < 1f)
			{
				return 50f;
			}
			return this.PreferedFireDist;
		}
	}

	// Token: 0x170006DA RID: 1754
	// (get) Token: 0x06002836 RID: 10294 RVA: 0x001916B5 File Offset: 0x0018F8B5
	// (set) Token: 0x06002837 RID: 10295 RVA: 0x001916BD File Offset: 0x0018F8BD
	public float MaxShootDist { get; set; } = 200f;

	// Token: 0x170006DB RID: 1755
	// (get) Token: 0x06002838 RID: 10296 RVA: 0x001916C6 File Offset: 0x0018F8C6
	// (set) Token: 0x06002839 RID: 10297 RVA: 0x001916CE File Offset: 0x0018F8CE
	public float VisibleDist { get; set; }

	// Token: 0x170006DC RID: 1756
	// (get) Token: 0x0600283A RID: 10298 RVA: 0x001916D7 File Offset: 0x0018F8D7
	// (set) Token: 0x0600283B RID: 10299 RVA: 0x001916DF File Offset: 0x0018F8DF
	public float ClearVisibleDist { get; set; }

	// Token: 0x170006DD RID: 1757
	// (get) Token: 0x0600283C RID: 10300 RVA: 0x001916E8 File Offset: 0x0018F8E8
	// (set) Token: 0x0600283D RID: 10301 RVA: 0x001916F0 File Offset: 0x0018F8F0
	public int HourServer { get; set; }

	// Token: 0x170006DE RID: 1758
	// (get) Token: 0x0600283E RID: 10302 RVA: 0x001916F9 File Offset: 0x0018F8F9
	// (set) Token: 0x0600283F RID: 10303 RVA: 0x00191701 File Offset: 0x0018F901
	public bool CurLookThroughGrass { get; set; }

	// Token: 0x170006DF RID: 1759
	// (get) Token: 0x06002840 RID: 10304 RVA: 0x0019170A File Offset: 0x0018F90A
	public bool IsFullSectorView
	{
		get
		{
			return this.IsFullSectorView_1;
		}
	}

	// Token: 0x06002841 RID: 10305 RVA: 0x00313714 File Offset: 0x00311914
	public LookSensor(BotOwner botOwner)
	{
		this.BotOwner = botOwner;
		this.OwnerTransform = botOwner.Transform;
		this.WeaponRootTransform = this.BotOwner.Fireport;
		this.BotSettings = botOwner.Settings;
		this.VISIBLE_ANGLE = Mathf.Cos(this.BotSettings.FileSettings.Core.VisibleAngle * 0.017453292f);
		this.VISIBLE_ANGLE_LIGHT = Mathf.Cos(this.BotSettings.FileSettings.Look.VISIBLE_ANG_LIGHT * 0.017453292f);
		this.VISIBLE_ANGLE_NIGHTVISION = Mathf.Cos(this.BotSettings.FileSettings.Look.VISIBLE_ANG_NIGHTVISION * 0.017453292f);
		this.ShootFromEyes = this.BotSettings.FileSettings.Look.SHOOT_FROM_EYES;
		this.IsFullSectorView_1 = this.BotSettings.FileSettings.Look.FULL_SECTOR_VIEW;
		if (this.BotSettings.FileSettings.Look.SELF_NIGHTVISION)
		{
			this.VisionCurve = this.BotOwner.Settings.Curv.NightVisionSettings;
		}
		else
		{
			this.VisionCurve = this.BotOwner.Settings.Curv.StandartVisionSettings;
		}
		if (botOwner.Profile.Info.Settings.Role == WildSpawnType.shooterBTR)
		{
			this.LookSensorShootPosition = new GClass610(this.BotOwner);
		}
		else
		{
			this.LookSensorShootPosition = new GClass609(this.BotOwner);
		}
		this.CheckEnemiesLookAllData = new LookAllDataClass();
		this.TaskManager = this.BotOwner.BotsController.AiTaskManager;
	}

	// Token: 0x06002842 RID: 10306 RVA: 0x00191712 File Offset: 0x0018F912
	public void UpdateZoneValue(BotZone botZone)
	{
		this.PreferedFireDist *= botZone.DistanceCoef;
	}

	// Token: 0x06002843 RID: 10307 RVA: 0x0031391C File Offset: 0x00311B1C
	public void Activate()
	{
		this.method_2();
		this.TaskMaxWaitPeriod = this.BotOwner.Settings.FileSettings.Look.POSIBLE_VISION_SPACE * 0.75f;
		this.IsBossOrFollower = this.BotOwner.Profile.Info.Settings.IsBossOrFollower();
		this.TaskManager.RegisterRegularTask(EAITaskGroupType.LookSensor, this);
	}

	// Token: 0x06002844 RID: 10308 RVA: 0x00313984 File Offset: 0x00311B84
	public void Init()
	{
		this.CanLookThroughGrassBySettings = this.BotOwner.Settings.FileSettings.Look.LOOK_THROUGH_GRASS;
		if (!this.CanLookThroughGrassBySettings && this.BotOwner.Settings.FileSettings.Look.LOOK_THROUGH_PERIOD_BY_HIT > 0f)
		{
			this.BotOwner.GetPlayer.BeingHitAction += this.method_0;
		}
		this.method_1(this.CanLookThroughGrassBySettings);
		Weapon currentWeapon = this.BotOwner.WeaponManager.CurrentWeapon;
		int bEffDist = currentWeapon.Template.bEffDist;
		this.MaxShootDist = (float)bEffDist * this.BotSettings.FileSettings.Shoot.MAX_DIST_COEF;
		if (currentWeapon is PistolItemClass)
		{
			this.PreferedFireDist = this.BotSettings.FileSettings.Core.PistolFireDistancePref;
		}
		else if (currentWeapon is ShotgunItemClass)
		{
			this.PreferedFireDist = this.BotSettings.FileSettings.Core.ShotgunFireDistancePref;
		}
		else
		{
			this.PreferedFireDist = this.BotSettings.FileSettings.Core.RifleFireDistancePref;
		}
		if (this.MaxShootDist < 30f)
		{
			Debug.LogError("weapon.Template.bEffDist < 30. Name:" + currentWeapon.Template.Name);
			this.MaxShootDist = 30f;
		}
		if (this.PreferedFireDist <= 20f)
		{
			this.PreferedFireDist = 20f;
			string str = (currentWeapon == null) ? "weapon null" : ("TemplateId" + currentWeapon.TemplateId);
			Debug.LogError("Bot shoot Preferred DIST is LESS  <= 20 meters!!!!!!!  Watafak!!!!! + _preferedFireDist <= 1f weapon:" + str);
		}
		this.MaxShootDist *= UnityEngine.Random.Range(0.9f, 1.1f);
		this.PreferedFireDist = GClass856.GreateRandom(this.PreferedFireDist);
		this.WeaponShootDistMaxSqr = this.MaxShootDist * this.MaxShootDist;
		this.WeaponShootDistMaxSqr = this.MaxShootDist * this.MaxShootDist;
	}

	// Token: 0x06002845 RID: 10309 RVA: 0x00191727 File Offset: 0x0018F927
	public void UpdateGroupsValue(BotsGroup botsGroup)
	{
		this.PreferedFireDist *= botsGroup.BotZone.DistanceCoef;
	}

	// Token: 0x06002846 RID: 10310 RVA: 0x00191741 File Offset: 0x0018F941
	public void ManualUpdate()
	{
		if (this.LookingThroughGrassTemporary && this.EndLookingThroughGrassTemporary < Time.time)
		{
			this.LookingThroughGrassTemporary = false;
			this.method_1(false);
		}
	}

	// Token: 0x06002847 RID: 10311 RVA: 0x00313B70 File Offset: 0x00311D70
	public bool CheckLookSimple(Player from, Player to)
	{
		EnemyPart enemyPart = from.MainParts[BodyPartType.head];
		Vector3 direction = to.MainParts[BodyPartType.head].Position - enemyPart.Position;
		float magnitude = direction.magnitude;
		RaycastHit raycastHit;
		return !Physics.Raycast(new Ray(enemyPart.Position, direction), out raycastHit, magnitude, LayerMaskClass.HighPolyWithTerrainMask);
	}

	// Token: 0x06002848 RID: 10312 RVA: 0x00313BD0 File Offset: 0x00311DD0
	public bool EnoughDistToShoot(out bool canRunNoAmmo)
	{
		if (this.BotOwner.Memory.GoalEnemy == null)
		{
			canRunNoAmmo = false;
			return false;
		}
		float sqrMagnitude = (this.BotOwner.Memory.GoalEnemy.CurrPosition - this.OwnerTransform.position).sqrMagnitude;
		canRunNoAmmo = (sqrMagnitude > this.BotOwner.Settings.FileSettings.Shoot.RUN_DIST_NO_AMMO_SQRT);
		return sqrMagnitude < this.WeaponShootDistMaxSqr;
	}

	// Token: 0x06002849 RID: 10313 RVA: 0x00313C4C File Offset: 0x00311E4C
	public void DrawGizmosSelected()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawWireSphere(this.WeaponRootPoint, 0.3f);
		Gizmos.DrawWireSphere(this.WeaponRootPoint, 0.26f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(this.LookSensorShootPosition.ShootStartPos, 0.2f);
	}

	// Token: 0x0600284A RID: 10314 RVA: 0x00191766 File Offset: 0x0018F966
	public void method_0(DamageInfoStruct arg1, EBodyPart arg2, float arg3)
	{
		if (this.CanLookThroughGrassBySettings)
		{
			return;
		}
		this.method_1(true);
		this.LookingThroughGrassTemporary = true;
		this.EndLookingThroughGrassTemporary = Time.time + this.BotOwner.Settings.FileSettings.Look.LOOK_THROUGH_PERIOD_BY_HIT;
	}

	// Token: 0x0600284B RID: 10315 RVA: 0x001917A5 File Offset: 0x0018F9A5
	public void method_1(bool val)
	{
		this.CurLookThroughGrass = val;
		if (this.CurLookThroughGrass)
		{
			this.Mask = LayerMaskClass.HighPolyWithTerrainMask;
			return;
		}
		this.Mask = LayerMaskClass.HighPolyWithTerrainMaskAI;
	}

	// Token: 0x0600284C RID: 10316 RVA: 0x00313CA4 File Offset: 0x00311EA4
	public void method_2()
	{
		if (this.NextUpdateVisibleDist < Time.time)
		{
			float currentVisibleDistance = this.BotOwner.Settings.Current.CurrentVisibleDistance;
			float num = 1f;
			if (this.BotOwner.GameDateTime != null && this.VisionCurve != null)
			{
				DateTime dateTime = this.BotOwner.GameDateTime.Calculate();
				float time = (float)dateTime.Hour + (float)dateTime.Minute / 60f;
				num = this.VisionCurve.Evaluate(time);
				this.HourServer = (int)((short)dateTime.Hour);
			}
			BotGlobalLookData look = this.BotOwner.Settings.FileSettings.Look;
			IAIData aidata = this.BotOwner.AIData;
			float num3;
			float num4;
			float num2 = (aidata == null || !aidata.IsInside) ? this.WeatherVisibilityK(look.RAIN_DEBUFF_MAXVISIBILITY_MULTIPLYER, look.FOG_DEBUFF_MAXVISIBILITY_MULTIPLYER, out num3, out num4) : 1f;
			this.ClearVisibleDist = Mathf.Clamp(currentVisibleDistance * num * num2, look.MINIMUM_VISIBLE_DIST, 9999f);
			this.VisibleDist = this.BotOwner.NightVision.UpdateVision(this.ClearVisibleDist);
			this.VisibleDist = this.BotOwner.BotLight.UpdateLightEnable(this.VisibleDist);
			this.NextUpdateVisibleDist = Time.time + (float)(this.BotOwner.FlashGrenade.IsFlashed ? 3 : 10);
		}
		this.BotOwner.BotLight.UpdateStrope();
	}

	// Token: 0x0600284D RID: 10317 RVA: 0x001917CD File Offset: 0x0018F9CD
	public void AIPeriodicUpdate(float deltaTime)
	{
		this.method_3(deltaTime);
	}

	// Token: 0x0600284E RID: 10318 RVA: 0x00313E10 File Offset: 0x00312010
	public void method_3(float deltaTime)
	{
		this.method_2();
		if (!(this.BotOwner == null) && !this.BotOwner.IsDead && this.BotOwner.LeaveData != null && !this.BotOwner.LeaveData.LeaveComplete)
		{
			this.WeaponRootPoint = this.WeaponRootTransform.position;
			this.LookSensorShootPosition.UpdateShootPosition(this.WeaponRootPoint);
			this.HeadPoint = this.BotOwner.MyHead.position;
			this.CheckEnemiesLookAllData.Reset();
			this.CheckAllEnemies(this.CheckEnemiesLookAllData, deltaTime);
			LookAllDataClass checkEnemiesLookAllData = this.CheckEnemiesLookAllData;
			if (this.CacheToLookEnemyInfos.Count > 0 && !this.IsBossOrFollower && !this.BotOwner.Tactic.IsCurTactic(BotsGroup.BotCurrentTactic.Protect))
			{
				BotsGroup.BotCurrentTactic tactic = (checkEnemiesLookAllData.MinDistance > this.BotOwner.WeaponManager.AmbushDistance) ? BotsGroup.BotCurrentTactic.Ambush : BotsGroup.BotCurrentTactic.Attack;
				this.BotOwner.Tactic.SetTactic(tactic, false, -1f);
			}
			for (int i = 0; i < checkEnemiesLookAllData.ReportsData.Count; i++)
			{
				BotReportsDataClass botReportsDataClass = checkEnemiesLookAllData.ReportsData[i];
				this.BotOwner.BotsGroup.ReportAboutEnemy(botReportsDataClass.Enemy, botReportsDataClass.VisibleOnlyBySence, this.BotOwner);
			}
			if (checkEnemiesLookAllData.ReportsData.Count > 0)
			{
				this.BotOwner.Memory.SetLastTimeSeeEnemy();
			}
			if (checkEnemiesLookAllData.ShallRecalcGoal)
			{
				this.BotOwner.CalcGoal();
			}
			this.CheckEnemiesLookAllData.Reset();
			return;
		}
	}

	// Token: 0x0600284F RID: 10319 RVA: 0x00313FA0 File Offset: 0x003121A0
	public void CheckAllEnemies(LookAllDataClass lookAll, float deltaTime)
	{
		this.CacheToLookEnemyInfos.Clear();
		this.CacheToLookEnemyInfos.AddRange(this.BotOwner.EnemiesController.EnemyInfos.Values);
		this.BotOwner.EnemiesController.BestObservedEnemy = null;
		foreach (EnemyInfo enemyInfo in this.CacheToLookEnemyInfos)
		{
			try
			{
				enemyInfo.CheckLookEnemy(lookAll, deltaTime);
				goto IL_17E;
			}
			catch (Exception ex)
			{
				this.BotOwner.BotsGroup.BotGame.BotsController.DebugLogsAboultRemoveEnemies();
				this.BotOwner.EnemiesController.EnemyInfos.Remove(enemyInfo.Person);
				bool flag = enemyInfo.Person.HealthController != null && enemyInfo.Person.HealthController.IsAlive;
				Debug.LogError(string.Format(" enemyInfo.ProfileId:{0} byBotId:{1}   botProfileId:{2}  isAlive:{3} error:{4}", new object[]
				{
					enemyInfo.ProfileId,
					this.BotOwner.Id,
					this.BotOwner.Profile.Id,
					flag,
					ex
				}));
				goto IL_17E;
			}
			IL_115:
			if (enemyInfo.IsVisible)
			{
				continue;
			}
			if (this.BotOwner.EnemiesController.BestObservedEnemy == null)
			{
				this.BotOwner.EnemiesController.BestObservedEnemy = enemyInfo;
				continue;
			}
			if (enemyInfo.VisibilityLevel > this.BotOwner.EnemiesController.BestObservedEnemy.VisibilityLevel)
			{
				this.BotOwner.EnemiesController.BestObservedEnemy = enemyInfo;
				continue;
			}
			continue;
			IL_17E:
			if (enemyInfo.VisibilityLevel > 0f)
			{
				goto IL_115;
			}
		}
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x00314184 File Offset: 0x00312384
	public bool IsPointInVisibleSector(Vector3 position)
	{
		if (this.IsFullSectorView)
		{
			return true;
		}
		Vector3 v = position - this.BotOwner.Position;
		float cos;
		if (this.BotOwner.NightVision.UsingNow)
		{
			cos = this.VISIBLE_ANGLE_NIGHTVISION;
		}
		else
		{
			cos = (this.BotOwner.BotLight.IsEnable ? this.VISIBLE_ANGLE_LIGHT : this.VISIBLE_ANGLE);
		}
		return GClass855.IsAngLessNormalized(this.BotOwner.LookDirection, GClass855.NormalizeFastSelf(v), cos);
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x001917D6 File Offset: 0x0018F9D6
	public void Dispose()
	{
		this.BotOwner.GetPlayer.BeingHitAction -= this.method_0;
		this.CacheToLookEnemyInfos.Clear();
		this.TaskManager.UnregisterRegularTask(this);
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x00314200 File Offset: 0x00312400
	public float method_4()
	{
		if (WeatherController.Instance == null)
		{
			return 0f;
		}
		BotOwner botOwner = this.BotOwner;
		bool flag;
		if (botOwner == null)
		{
			flag = (null != null);
		}
		else
		{
			BotsController botsController = botOwner.BotsController;
			if (botsController == null)
			{
				flag = (null != null);
			}
			else
			{
				IBotGame botGame = botsController.BotGame;
				flag = (((botGame != null) ? botGame.WeatherCurve : null) != null);
			}
		}
		if (!flag)
		{
			return 0f;
		}
		return this.BotOwner.BotsController.BotGame.WeatherCurve.Fog;
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x0031426C File Offset: 0x0031246C
	public float method_5()
	{
		if (WeatherController.Instance == null)
		{
			return 0f;
		}
		BotOwner botOwner = this.BotOwner;
		bool flag;
		if (botOwner == null)
		{
			flag = (null != null);
		}
		else
		{
			BotsController botsController = botOwner.BotsController;
			if (botsController == null)
			{
				flag = (null != null);
			}
			else
			{
				IBotGame botGame = botsController.BotGame;
				flag = (((botGame != null) ? botGame.WeatherCurve : null) != null);
			}
		}
		if (!flag)
		{
			return 0f;
		}
		return this.BotOwner.BotsController.BotGame.WeatherCurve.Rain;
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x003142D8 File Offset: 0x003124D8
	public float WeatherVisibilityK(float rainMaxInfluenceK, float fogMaxInfluenceK, out float rainK, out float fogK)
	{
		float t = this.method_5();
		float t2 = GClass2603.NormalizeFogValueToActualMinMax(this.method_4());
		rainK = Mathf.Lerp(1f, rainMaxInfluenceK, t);
		fogK = Mathf.Lerp(1f, fogMaxInfluenceK, t2);
		return rainK * fogK;
	}

	// Token: 0x06002855 RID: 10325 RVA: 0x0019180B File Offset: 0x0018FA0B
	public bool HardToSeeFor(EnemyInfo enemy)
	{
		return Physics.OverlapCapsuleNonAlloc(this.HeadPoint, enemy.CurrPosition + Vector3.up, 1f, this.LookObstaclesBuffer, LayerMaskClass.Foliage) > 0;
	}

	// Token: 0x04001BD9 RID: 7129
	public readonly float VISIBLE_ANGLE = -0.3420201f;

	// Token: 0x04001BDA RID: 7130
	public readonly float VISIBLE_ANGLE_LIGHT = 0.5f;

	// Token: 0x04001BDB RID: 7131
	public readonly float VISIBLE_ANGLE_NIGHTVISION = 0.5f;

	// Token: 0x04001BDC RID: 7132
	[NonSerialized]
	public BotOwner BotOwner;

	// Token: 0x04001BDD RID: 7133
	[NonSerialized]
	public BifacialTransform WeaponRootTransform;

	// Token: 0x04001BDE RID: 7134
	[NonSerialized]
	public BifacialTransform OwnerTransform;

	// Token: 0x04001BDF RID: 7135
	[NonSerialized]
	public Vector3 WeaponRootPoint;

	// Token: 0x04001BE0 RID: 7136
	[NonSerialized]
	public GClass609 LookSensorShootPosition;

	// Token: 0x04001BE1 RID: 7137
	public Vector3 HeadPoint;

	// Token: 0x04001BE2 RID: 7138
	[NonSerialized]
	public float UpdateTimer;

	// Token: 0x04001BE3 RID: 7139
	[NonSerialized]
	public int LookCount;

	// Token: 0x04001BE4 RID: 7140
	[NonSerialized]
	public AnimationCurve VisionCurve;

	// Token: 0x04001BE5 RID: 7141
	[NonSerialized]
	public bool IsTaskCompleted = true;

	// Token: 0x04001BE6 RID: 7142
	[NonSerialized]
	public BotDifficultySettingsClass BotSettings;

	// Token: 0x04001BE7 RID: 7143
	[NonSerialized]
	public float WeaponShootDistMaxSqr = 200f;

	// Token: 0x04001BE8 RID: 7144
	[NonSerialized]
	public float PreferedFireDist = 30f;

	// Token: 0x04001BE9 RID: 7145
	[NonSerialized]
	public float NextUpdateVisibleDist;

	// Token: 0x04001BEA RID: 7146
	[NonSerialized]
	public bool IsBossOrFollower;

	// Token: 0x04001BEB RID: 7147
	[NonSerialized]
	public float TaskMaxWaitPeriod = 0.5f;

	// Token: 0x04001BEC RID: 7148
	[NonSerialized]
	public List<EnemyInfo> CacheToLookEnemyInfos = new List<EnemyInfo>(16);

	// Token: 0x04001BED RID: 7149
	[NonSerialized]
	public float TimeAddTask;

	// Token: 0x04001BEE RID: 7150
	[NonSerialized]
	public bool CanLookThroughGrassBySettings;

	// Token: 0x04001BEF RID: 7151
	[NonSerialized]
	public LookAllDataClass CheckEnemiesLookAllData;

	// Token: 0x04001BF0 RID: 7152
	[NonSerialized]
	public bool LookingThroughGrassTemporary;

	// Token: 0x04001BF1 RID: 7153
	[NonSerialized]
	public float EndLookingThroughGrassTemporary;

	// Token: 0x04001BF3 RID: 7155
	[NonSerialized]
	public AITaskManager TaskManager;

	// Token: 0x04001BF9 RID: 7161
	public bool ShootFromEyes;

	// Token: 0x04001BFA RID: 7162
	[NonSerialized]
	public bool IsFullSectorView_1;

	// Token: 0x04001BFB RID: 7163
	[NonSerialized]
	public Collider[] LookObstaclesBuffer = new Collider[1];
}
