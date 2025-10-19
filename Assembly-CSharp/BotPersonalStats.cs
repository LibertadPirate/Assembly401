using System;
using System.Collections.Generic;
using System.IO;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020004D1 RID: 1233
public class BotPersonalStats
{
	// Token: 0x0600293F RID: 10559 RVA: 0x0031BAF4 File Offset: 0x00319CF4
	public static int GetIndex(float d)
	{
		for (int i = 0; i < BotPersonalStats.DISTANCES.Length; i++)
		{
			if (d < BotPersonalStats.DISTANCES[i])
			{
				return i;
			}
		}
		return BotPersonalStats.DISTANCES.Length - 1;
	}

	// Token: 0x14000067 RID: 103
	// (add) Token: 0x06002940 RID: 10560 RVA: 0x0031BB28 File Offset: 0x00319D28
	// (remove) Token: 0x06002941 RID: 10561 RVA: 0x0031BB60 File Offset: 0x00319D60
	public event Action<string, DamageInfoStruct> OnKillTarget;

	// Token: 0x14000068 RID: 104
	// (add) Token: 0x06002942 RID: 10562 RVA: 0x0031BB98 File Offset: 0x00319D98
	// (remove) Token: 0x06002943 RID: 10563 RVA: 0x0031BBD0 File Offset: 0x00319DD0
	public event Action<IPlayer, DamageInfoStruct, EBodyPart> OnHitTarget;

	// Token: 0x17000710 RID: 1808
	// (get) Token: 0x06002944 RID: 10564 RVA: 0x0019203E File Offset: 0x0019023E
	public bool IsEnable
	{
		get
		{
			return this.IsEnable_1;
		}
	}

	// Token: 0x06002945 RID: 10565 RVA: 0x0031BC08 File Offset: 0x00319E08
	public void Init(BotOwner owner, string Zone)
	{
		if (owner == null)
		{
			this.IsEnable_1 = false;
			return;
		}
		this.HaveGrenadesStart = owner.WeaponManager.Grenades.GetGrenadeCount();
		this.Owner = owner;
		GClass628.AddBot(this);
		this.ProfileId = owner.Profile.Id;
		InfoClass info = owner.Profile.Info;
		string wildType;
		if (info != null)
		{
			ProfileInfoSettingsClass settings = info.Settings;
			if (settings != null)
			{
				if ((wildType = settings.Role.ToString()) != null)
				{
					goto IL_7D;
				}
			}
		}
		wildType = "Unknown_Role_Profile.Info.Settings_is_null";
		IL_7D:
		this.WildType = wildType;
		this.Zone = Zone;
		this.Difficulty = ((owner.Profile.Info == null || owner.Profile.Info.Settings == null) ? "not set" : owner.Profile.Info.Settings.BotDifficulty.ToString());
		this.CurStandByTime = Time.time;
		this.MySide = owner.Side.ToString();
		this.BornTime = Time.time;
		foreach (object obj in Enum.GetValues(typeof(BotStandByType)))
		{
			BotStandByType key = (BotStandByType)obj;
			this.StandByTimes.Add(key, 0f);
		}
	}

	// Token: 0x06002946 RID: 10566 RVA: 0x0031BD7C File Offset: 0x00319F7C
	public void Enable(bool val = true)
	{
		if (val && this.Owner == null)
		{
			Debug.LogError("can't enable stat without owner");
			return;
		}
		this.IsEnable_1 = val;
		if (this.IsEnable_1 && this.Owner.WeaponManager.CurrentWeapon != null)
		{
			this.SetWeapon(this.Owner.WeaponManager.CurrentWeapon);
		}
	}

	// Token: 0x06002947 RID: 10567 RVA: 0x00192046 File Offset: 0x00190246
	public void SetWeapon(Weapon weapon)
	{
		if (!this.IsEnable)
		{
			return;
		}
		if (weapon == null)
		{
			return;
		}
		this.WeaponType = weapon.TemplateId;
	}

	// Token: 0x06002948 RID: 10568 RVA: 0x0031BDDC File Offset: 0x00319FDC
	public int GetShootByTarget(EnemyInfo person)
	{
		GClass634 gclass;
		if (this.targetStats.TryGetValue(person.Person.ProfileId, out gclass))
		{
			return gclass.TotalShots;
		}
		return 0;
	}

	// Token: 0x06002949 RID: 10569 RVA: 0x0031BE0C File Offset: 0x0031A00C
	public void ShootToTarget(EnemyInfo person, Vector3? pos = null)
	{
		if (person != null && person.Person != null)
		{
			float magnitude = (this.Owner.Transform.position - person.Person.Transform.position).magnitude;
			GClass634 gclass;
			if (this.targetStats.TryGetValue(person.Person.ProfileId, out gclass))
			{
				gclass.AddDistShot(magnitude);
			}
			else
			{
				gclass = new GClass634();
				gclass.AddDistShot(magnitude);
				this.targetStats.Add(person.Person.ProfileId, gclass);
			}
			this.Owner.Loyalty.MarkAsAggressor(person.Person);
		}
		else if (pos != null)
		{
			float magnitude = (this.Owner.Transform.position - pos.Value).magnitude;
			GClass634 gclass;
			if (this.targetStats.TryGetValue("Null_id", out gclass))
			{
				gclass.AddDistShot(magnitude);
				return;
			}
			gclass = new GClass634();
			gclass.AddDistShot(magnitude);
			this.targetStats.Add("Null_id", gclass);
			return;
		}
	}

	// Token: 0x0600294A RID: 10570 RVA: 0x00192066 File Offset: 0x00190266
	public void KillTarget(string killer, DamageInfoStruct info)
	{
		Action<string, DamageInfoStruct> onKillTarget = this.OnKillTarget;
		if (onKillTarget != null)
		{
			onKillTarget(killer, info);
		}
		if (!this.IsEnable)
		{
			return;
		}
		if (!this.Frags.ContainsKey(killer))
		{
			this.Frags.Add(killer, new GClass627(info));
		}
	}

	// Token: 0x0600294B RID: 10571 RVA: 0x0031BF20 File Offset: 0x0031A120
	public void HitTarget(IPlayer person, DamageInfoStruct damageInfo, EBodyPart bodyPart)
	{
		Action<IPlayer, DamageInfoStruct, EBodyPart> onHitTarget = this.OnHitTarget;
		if (onHitTarget != null)
		{
			onHitTarget(person, damageInfo, bodyPart);
		}
		if (!this.IsEnable)
		{
			return;
		}
		try
		{
			this.TotalDamage += damageInfo.Damage;
			GClass634 gclass;
			if (this.targetStats.TryGetValue(person.ProfileId, out gclass))
			{
				float magnitude = (this.Owner.Transform.position - person.Transform.position).magnitude;
				gclass.AddDistHit(magnitude, (damageInfo.HitCollider != null) ? damageInfo.HitCollider.name : "Null", damageInfo.Damage, damageInfo.FireIndex, bodyPart, damageInfo.ArmorDamage);
			}
		}
		catch (Exception)
		{
			string[] array = new string[11];
			array[0] = " Bot personal stat HitTarget NPE:";
			array[1] = damageInfo.ToString();
			array[2] = ";";
			int num = 3;
			Collider hitCollider = damageInfo.HitCollider;
			array[num] = ((hitCollider != null) ? hitCollider.ToString() : null);
			array[4] = ";";
			array[5] = ((person != null) ? person.ToString() : null);
			array[6] = ";";
			int num2 = 7;
			BotOwner owner = this.Owner;
			array[num2] = ((owner != null) ? owner.ToString() : null);
			array[8] = ";";
			int num3 = 9;
			Dictionary<string, GClass634> dictionary = this.targetStats;
			array[num3] = ((dictionary != null) ? dictionary.ToString() : null);
			array[10] = ";";
			Debug.LogError(string.Concat(array));
		}
	}

	// Token: 0x0600294C RID: 10572 RVA: 0x0031C094 File Offset: 0x0031A294
	public void GrendateThrow(Vector3? trg)
	{
		if (!this.IsEnable)
		{
			return;
		}
		this.GrenadeTrowed++;
		if (trg != null)
		{
			float magnitude = (this.Owner.Transform.position - trg.Value).magnitude;
			this.middleGrendaThrowDist = (this.middleGrendaThrowDist * (float)(this.GrenadeTrowed - 1) + magnitude) / (float)this.GrenadeTrowed;
		}
	}

	// Token: 0x0600294D RID: 10573 RVA: 0x0031C108 File Offset: 0x0031A308
	public void Death(EDamageType damageType)
	{
		if (!this.IsEnable)
		{
			return;
		}
		if (damageType == EDamageType.GrenadeFragment)
		{
			this.KilledByGrenade++;
		}
		this.IsDead = true;
		this.LifeTime = Time.time - this.BornTime;
		this.SetStandByState(this.Owner.StandBy.StandByType);
	}

	// Token: 0x0600294E RID: 10574 RVA: 0x001920A4 File Offset: 0x001902A4
	public void CoverTaken()
	{
		if (!this.IsEnable)
		{
			return;
		}
		this.TimeComeToCover = Time.time;
		this.CoverPointsTaken++;
	}

	// Token: 0x0600294F RID: 10575 RVA: 0x0031C160 File Offset: 0x0031A360
	public void LeaveCover()
	{
		if (!this.IsEnable)
		{
			return;
		}
		float num = Time.time - this.TimeComeToCover;
		this.TotaTimeInCover += num;
		this.MiddleTimeInCover = (this.MiddleTimeInCover * (float)this.CoverPointsTaken + num) / (float)(this.CoverPointsTaken + 1);
	}

	// Token: 0x06002950 RID: 10576 RVA: 0x0031C1B4 File Offset: 0x0031A3B4
	public void GetHit(DamageInfoStruct damageInfo, EBodyPart bodyType)
	{
		if (!this.IsEnable)
		{
			return;
		}
		if (damageInfo.Player != null && damageInfo.Player.iPlayer.Transform != null)
		{
			Vector3 position = damageInfo.Player.iPlayer.Transform.position;
			float magnitude = (this.Owner.Transform.position - position).magnitude;
			string profileId = damageInfo.Player.iPlayer.ProfileId;
			GClass634 gclass;
			if (!this.HitsGain.TryGetValue(profileId, out gclass))
			{
				gclass = new GClass634();
				this.HitsGain.Add(profileId, gclass);
			}
			string bone = (damageInfo.HitCollider == null) ? "null" : damageInfo.HitCollider.name;
			gclass.AddDistHit(magnitude, bone, damageInfo.Damage, damageInfo.FireIndex, bodyType, damageInfo.ArmorDamage);
			return;
		}
		Debug.LogError("damage info without player or player transform " + (damageInfo.Player == null).ToString());
	}

	// Token: 0x06002951 RID: 10577 RVA: 0x001920C8 File Offset: 0x001902C8
	public void AddGetVision(float distanceToEnemy, float visibilityK)
	{
		if (!this.IsEnable)
		{
			return;
		}
		this.gainSightStats.AddGainSIght(distanceToEnemy, visibilityK);
	}

	// Token: 0x06002952 RID: 10578 RVA: 0x0031C2B8 File Offset: 0x0031A4B8
	public void Aim(Vector3 to, float time)
	{
		if (!this.IsEnable)
		{
			return;
		}
		float magnitude = (this.Owner.Transform.position - to).magnitude;
		this.AimingStats.AddAim(magnitude, time);
	}

	// Token: 0x06002953 RID: 10579 RVA: 0x0031C2FC File Offset: 0x0031A4FC
	public void SetStandByState(BotStandByType prevByType)
	{
		if (!this.IsEnable)
		{
			return;
		}
		float num = Time.time - this.CurStandByTime;
		Dictionary<BotStandByType, float> standByTimes = this.StandByTimes;
		standByTimes[prevByType] += num;
		this.CurStandByTime = Time.time;
	}

	// Token: 0x06002954 RID: 10580 RVA: 0x0031C344 File Offset: 0x0031A544
	public void method_0()
	{
		if (!this.IsEnable)
		{
			return;
		}
		if (this.IsWritten)
		{
			return;
		}
		this.IsWritten = true;
		string contents = this.ToPrettyJson(Array.Empty<JsonConverter>());
		string path = this.Owner.Profile.Id + BotPersonalStats.STAT_INDEX.ToString() + ".botStat";
		BotPersonalStats.STAT_INDEX++;
		File.WriteAllText(path, contents);
	}

	// Token: 0x06002955 RID: 10581 RVA: 0x0031C3AC File Offset: 0x0031A5AC
	public void Dispose()
	{
		if (!this.IsEnable)
		{
			return;
		}
		if (!this.IsDead)
		{
			try
			{
				this.SetStandByState(this.Owner.StandBy.StandByType);
				this.LifeTime = Time.time - this.BornTime;
			}
			catch (Exception)
			{
				string str = "";
				if (this.Owner == null)
				{
					str = "owner is null";
				}
				else if (this.Owner.StandBy == null)
				{
					str = "standby is null. BotState:" + this.Owner.BotState.ToString();
				}
				Debug.LogError("DISPOSE bot stat error " + str);
			}
		}
	}

	// Token: 0x040020A3 RID: 8355
	public const float DIST1 = 13f;

	// Token: 0x040020A4 RID: 8356
	public const float DIST2 = 27f;

	// Token: 0x040020A5 RID: 8357
	public const float DIST3 = 43f;

	// Token: 0x040020A6 RID: 8358
	public const float DIST4 = 60f;

	// Token: 0x040020A7 RID: 8359
	public const float DIST5 = 86f;

	// Token: 0x040020A8 RID: 8360
	public const float DIST6 = 120f;

	// Token: 0x040020A9 RID: 8361
	public const float DIST7 = 160f;

	// Token: 0x040020AA RID: 8362
	[NonSerialized]
	public const string NULL_ID = "Null_id";

	// Token: 0x040020AB RID: 8363
	public static float[] DISTANCES = new float[]
	{
		13f,
		27f,
		43f,
		60f,
		86f,
		120f,
		160f
	};

	// Token: 0x040020AC RID: 8364
	public static int STAT_INDEX = 1;

	// Token: 0x040020AD RID: 8365
	public float LifeTime;

	// Token: 0x040020AE RID: 8366
	public int CoverPointsTaken;

	// Token: 0x040020AF RID: 8367
	public bool IsDead;

	// Token: 0x040020B0 RID: 8368
	public float TotaTimeInCover;

	// Token: 0x040020B1 RID: 8369
	public float middleGrendaThrowDist;

	// Token: 0x040020B2 RID: 8370
	public float MiddleTimeInCover;

	// Token: 0x040020B3 RID: 8371
	public string WeaponType;

	// Token: 0x040020B4 RID: 8372
	public string Zone;

	// Token: 0x040020B5 RID: 8373
	public string MySide;

	// Token: 0x040020B6 RID: 8374
	public string ProfileId;

	// Token: 0x040020B7 RID: 8375
	public string Difficulty;

	// Token: 0x040020B8 RID: 8376
	public float TotalDamage;

	// Token: 0x040020B9 RID: 8377
	public float BornTime;

	// Token: 0x040020BA RID: 8378
	public int HaveGrenadesStart;

	// Token: 0x040020BB RID: 8379
	public int GrenadeTrowed;

	// Token: 0x040020BC RID: 8380
	public int KilledByGrenade;

	// Token: 0x040020BD RID: 8381
	public Dictionary<string, GClass634> targetStats = new Dictionary<string, GClass634>();

	// Token: 0x040020BE RID: 8382
	public Dictionary<string, GClass634> HitsGain = new Dictionary<string, GClass634>();

	// Token: 0x040020BF RID: 8383
	public Dictionary<string, GClass627> Frags = new Dictionary<string, GClass627>();

	// Token: 0x040020C0 RID: 8384
	public Dictionary<BotStandByType, float> StandByTimes = new Dictionary<BotStandByType, float>();

	// Token: 0x040020C1 RID: 8385
	public GClass631 gainSightStats = new GClass631();

	// Token: 0x040020C2 RID: 8386
	public GClass625 AimingStats = new GClass625();

	// Token: 0x040020C3 RID: 8387
	[NonSerialized]
	public float TimeComeToCover;

	// Token: 0x040020C4 RID: 8388
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x040020C5 RID: 8389
	[NonSerialized]
	public bool IsWritten;

	// Token: 0x040020C6 RID: 8390
	[NonSerialized]
	public float CurStandByTime;

	// Token: 0x040020C7 RID: 8391
	public string WildType;

	// Token: 0x040020CA RID: 8394
	[NonSerialized]
	public bool IsEnable_1;
}
