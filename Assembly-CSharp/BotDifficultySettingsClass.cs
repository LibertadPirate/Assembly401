using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020004B7 RID: 1207
public class BotDifficultySettingsClass
{
	// Token: 0x17000704 RID: 1796
	// (get) Token: 0x060028CA RID: 10442 RVA: 0x00191DB5 File Offset: 0x0018FFB5
	public BotCurvSettings Curv { get; }

	// Token: 0x17000705 RID: 1797
	// (get) Token: 0x060028CB RID: 10443 RVA: 0x00191DBD File Offset: 0x0018FFBD
	// (set) Token: 0x060028CC RID: 10444 RVA: 0x00191DC5 File Offset: 0x0018FFC5
	public GClass615 Current { get; set; }

	// Token: 0x17000706 RID: 1798
	// (get) Token: 0x060028CD RID: 10445 RVA: 0x00191DCE File Offset: 0x0018FFCE
	// (set) Token: 0x060028CE RID: 10446 RVA: 0x00191DD6 File Offset: 0x0018FFD6
	public BotSettingsComponents FileSettings { get; set; }

	// Token: 0x17000707 RID: 1799
	// (get) Token: 0x060028CF RID: 10447 RVA: 0x00191DDF File Offset: 0x0018FFDF
	// (set) Token: 0x060028D0 RID: 10448 RVA: 0x00191DE7 File Offset: 0x0018FFE7
	public ScatteringSettingsClass CurrentScatteringSetting { get; set; }

	// Token: 0x17000708 RID: 1800
	// (get) Token: 0x060028D1 RID: 10449 RVA: 0x00191DF0 File Offset: 0x0018FFF0
	// (set) Token: 0x060028D2 RID: 10450 RVA: 0x00191DF8 File Offset: 0x0018FFF8
	public bool HaveDamaged { get; set; }

	// Token: 0x060028D3 RID: 10451 RVA: 0x00316CDC File Offset: 0x00314EDC
	public BotDifficultySettingsClass(BotDifficulty difficulty, WildSpawnType role, BotCurvSettings curv, GClass612[] scatterings, bool isPve)
	{
		this.BotDifficulty_0 = difficulty;
		this.WildSpawnType_0 = role;
		this.Curv = curv;
		this.FileSettings = LocalBotSettingsProviderClass.GetSettings(difficulty, role, isPve);
		this.CurrentScatteringSetting = new ScatteringSettingsClass(scatterings);
		this.method_0();
	}

	// Token: 0x060028D4 RID: 10452 RVA: 0x00191E01 File Offset: 0x00190001
	public BotDifficultySettingsClass Copy()
	{
		BotDifficultySettingsClass botDifficultySettingsClass = (BotDifficultySettingsClass)base.MemberwiseClone();
		botDifficultySettingsClass.FileSettings = this.FileSettings.Copy();
		botDifficultySettingsClass.method_0();
		return botDifficultySettingsClass;
	}

	// Token: 0x060028D5 RID: 10453 RVA: 0x00316D80 File Offset: 0x00314F80
	public void ApplyPresetLocation(BotLocationModifier modifier)
	{
		this.FileSettings.Core.AccuratySpeed *= modifier.AccuracySpeed;
		this.FileSettings.Look.VISIBILITY_CHANGE_SPEED *= modifier.GainSight;
		this.FileSettings.Core.ScatteringPerMeter *= modifier.Scattering;
		this.FileSettings.Core.VisibleDistance *= modifier.VisibleDistance;
		this.FileSettings.Look.RAIN_DEBUFF_SEENCOEFF_MULTIPLYER = Mathf.LerpUnclamped(this.FileSettings.Look.RAIN_DEBUFF_SEENCOEFF_MULTIPLYER, 1f, modifier.RainVisibilitySpeedCoef);
		this.FileSettings.Look.RAIN_DEBUFF_MAXVISIBILITY_MULTIPLYER = Mathf.LerpUnclamped(this.FileSettings.Look.RAIN_DEBUFF_MAXVISIBILITY_MULTIPLYER, 1f, modifier.RainVisibilityDistanceCoef);
		this.FileSettings.Look.FOG_DEBUFF_SEENCOEFF_MULTIPLYER = Mathf.LerpUnclamped(this.FileSettings.Look.FOG_DEBUFF_SEENCOEFF_MULTIPLYER, 1f, modifier.FogVisibilitySpeedCoef);
		this.FileSettings.Look.FOG_DEBUFF_MAXVISIBILITY_MULTIPLYER = Mathf.LerpUnclamped(this.FileSettings.Look.FOG_DEBUFF_MAXVISIBILITY_MULTIPLYER, 1f, modifier.FogVisibilityDistanceCoef);
		this.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN *= modifier.DistToPersueAxemanCoef;
		this.FileSettings.Mind.MAX_DIST_TO_RUN_PERSUE_AXEMAN *= modifier.DistToPersueAxemanCoef;
		if (this.FileSettings.Mind.MAX_DIST_TO_PERSUE_AXEMAN < 0f)
		{
			this.FileSettings.Mind.WILL_PERSUE_AXEMAN = false;
		}
	}

	// Token: 0x060028D6 RID: 10454 RVA: 0x00316F24 File Offset: 0x00315124
	public void ApplyPreset(BotPresetClass settings)
	{
		if (settings.UseThis)
		{
			if (settings.SCATTERING_DIST_MODIF <= 3f && settings.SCATTERING_DIST_MODIF >= 0.3f)
			{
				this.FileSettings.Aiming.SCATTERING_DIST_MODIF = settings.SCATTERING_DIST_MODIF;
			}
			float visibleAngle = settings.VisibleAngle;
			if (visibleAngle <= 90f && visibleAngle >= 50f)
			{
				this.FileSettings.Core.VisibleAngle = settings.VisibleAngle;
			}
			if (settings.VisibleDistance <= 500f && settings.VisibleDistance >= 40f)
			{
				this.FileSettings.Core.VisibleDistance = settings.VisibleDistance;
			}
			if (settings.ScatteringPerMeter <= 0.5f && settings.ScatteringPerMeter > 0f)
			{
				this.FileSettings.Core.ScatteringPerMeter = settings.ScatteringPerMeter;
			}
			if (settings.HearingSense <= 5f && settings.HearingSense > 0f)
			{
				this.FileSettings.Core.HearingSense = settings.HearingSense;
			}
			if (settings.MAX_AIMING_UPGRADE_BY_TIME >= 0f && settings.MAX_AIMING_UPGRADE_BY_TIME < 2f)
			{
				this.FileSettings.Aiming.MAX_AIMING_UPGRADE_BY_TIME = settings.MAX_AIMING_UPGRADE_BY_TIME;
			}
			if (settings.FIRST_CONTACT_ADD_SEC >= 0f && settings.FIRST_CONTACT_ADD_SEC < 100f)
			{
				this.FileSettings.Aiming.FIRST_CONTACT_ADD_SEC = settings.FIRST_CONTACT_ADD_SEC;
			}
			if (settings.COEF_IF_MOVE >= 0f && settings.COEF_IF_MOVE < 100f)
			{
				this.FileSettings.Aiming.COEF_IF_MOVE = settings.COEF_IF_MOVE;
			}
			if (settings.VISIBILITY_CHANGE_SPEED > 0f)
			{
				this.FileSettings.Look.VISIBILITY_CHANGE_SPEED = settings.VISIBILITY_CHANGE_SPEED;
			}
		}
	}

	// Token: 0x060028D7 RID: 10455 RVA: 0x00191E25 File Offset: 0x00190025
	public void Activate()
	{
		if (this.CurrentScatteringSetting == null)
		{
			Debug.LogError("Current scattering settings is NULL pls check backend. default settings loaded");
			this.CurrentScatteringSetting = new ScatteringSettingsClass(null);
		}
		this.CurrentScatteringSetting.Check(this.FileSettings.Scattering);
	}

	// Token: 0x060028D8 RID: 10456 RVA: 0x003170DC File Offset: 0x003152DC
	public void DebugUpdateSettingsExternal(bool isPve)
	{
		BotSettingsComponents settings = LocalBotSettingsProviderClass.GetSettings(this.BotDifficulty_0, this.WildSpawnType_0, isPve);
		this.FileSettings = settings.Copy();
	}

	// Token: 0x060028D9 RID: 10457 RVA: 0x00317108 File Offset: 0x00315308
	public bool SetAttribute(object obj, string fieldName, object val)
	{
		FieldInfo field = obj.GetType().GetField(fieldName);
		if (field == null)
		{
			Debug.LogError("can't find bot setting field by name:" + fieldName);
			return false;
		}
		if (field.FieldType == typeof(float))
		{
			float num = Convert.ToSingle(val);
			field.SetValue(obj, num);
			return true;
		}
		if (field.FieldType == typeof(int))
		{
			int num2 = Convert.ToInt32(val);
			field.SetValue(obj, num2);
			return true;
		}
		return false;
	}

	// Token: 0x060028DA RID: 10458 RVA: 0x00191E5B File Offset: 0x0019005B
	public T GetAttribute<T>(object obj, string _name)
	{
		return (T)((object)obj.GetType().GetField(_name).GetValue(obj));
	}

	// Token: 0x060028DB RID: 10459 RVA: 0x00317198 File Offset: 0x00315398
	public bool DebugChangeParameter(string cls, string prm, object val)
	{
		object attribute = this.GetAttribute<object>(this.FileSettings, cls);
		return attribute != null && this.SetAttribute(attribute, prm, val);
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x00191E74 File Offset: 0x00190074
	public void UpdateManual()
	{
	}

	// Token: 0x060028DD RID: 10461 RVA: 0x00191E76 File Offset: 0x00190076
	public void method_0()
	{
		this.Current = new GClass615(this.FileSettings, this.CurrentScatteringSetting);
	}

	// Token: 0x060028DE RID: 10462 RVA: 0x00191E8F File Offset: 0x0019008F
	public bool IgnoreBackendHostility()
	{
		return DebugBotData.Instance != null && DebugBotData.Instance.IgnoreBackendHostilitySettings;
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x003171C8 File Offset: 0x003153C8
	public List<WildSpawnType> GetAlwaysFriendlyBotTypes()
	{
		if (this.List_0.Count == 0)
		{
			this.List_0.AddRange(this.FileSettings.Mind.FRIENDLY_BOT_TYPES);
			AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
			if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
			{
				foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
				{
					if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
					{
						this.List_0.AddRange(additionalHostilitySettings2.AlwaysFriends);
						foreach (WildSpawnType item in additionalHostilitySettings2.AlwaysEnemies)
						{
							this.List_0.Remove(item);
						}
						break;
					}
				}
			}
		}
		return this.List_0;
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x00317288 File Offset: 0x00315488
	public List<WildSpawnType> GetFriendlyBotTypes()
	{
		if (this.List_2.Count == 0)
		{
			this.List_2.AddRange(this.FileSettings.Mind.FRIENDLY_BOT_TYPES);
			AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
			if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
			{
				foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
				{
					if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
					{
						this.List_2.AddRange(additionalHostilitySettings2.AlwaysFriends);
						this.List_2.AddRange(additionalHostilitySettings2.Neutral);
						foreach (WildSpawnType item in additionalHostilitySettings2.AlwaysEnemies)
						{
							this.List_2.Remove(item);
						}
						break;
					}
				}
			}
		}
		return this.List_2;
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x0031735C File Offset: 0x0031555C
	public List<WildSpawnType> GetFriendNoWarnBotTypes()
	{
		AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
		if (this.List_1.Count == 0 && additionalHostilitySettings != null && !this.IgnoreBackendHostility())
		{
			foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
			{
				if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
				{
					this.List_1.AddRange(additionalHostilitySettings2.AlwaysFriends);
					foreach (WildSpawnType item in additionalHostilitySettings2.AlwaysEnemies)
					{
						this.List_1.Remove(item);
					}
					break;
				}
			}
		}
		return this.List_1;
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x00317400 File Offset: 0x00315600
	public List<WildSpawnType> GetWarnBotTypes()
	{
		if (this.List_3.Count == 0)
		{
			this.List_3.AddRange(this.FileSettings.Mind.WARN_BOT_TYPES);
			AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
			if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
			{
				foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
				{
					if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
					{
						this.List_3.AddRange(additionalHostilitySettings2.Warn);
						foreach (WildSpawnType item in additionalHostilitySettings2.AlwaysFriends)
						{
							this.List_3.Remove(item);
						}
						foreach (WildSpawnType item2 in additionalHostilitySettings2.Neutral)
						{
							this.List_3.Remove(item2);
						}
						foreach (WildSpawnType item3 in additionalHostilitySettings2.AlwaysEnemies)
						{
							this.List_3.Remove(item3);
						}
						break;
					}
				}
			}
		}
		return this.List_3;
	}

	// Token: 0x060028E3 RID: 10467 RVA: 0x00317524 File Offset: 0x00315724
	public List<WildSpawnType> GetEnemyBotTypes()
	{
		if (this.List_4.Count == 0)
		{
			this.List_4.AddRange(this.FileSettings.Mind.ENEMY_BOT_TYPES);
			AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
			if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
			{
				foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
				{
					if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
					{
						this.List_4.AddRange(additionalHostilitySettings2.AlwaysEnemies);
						foreach (WildSpawnType item in additionalHostilitySettings2.AlwaysFriends)
						{
							this.List_4.Remove(item);
						}
						foreach (WildSpawnType item2 in additionalHostilitySettings2.Neutral)
						{
							this.List_4.Remove(item2);
						}
						foreach (WildSpawnType item3 in additionalHostilitySettings2.Warn)
						{
							this.List_4.Remove(item3);
						}
						foreach (AdditionalHostilitySettings.ChancedEnemy chancedEnemy in additionalHostilitySettings2.ChancedEnemies)
						{
							this.List_4.Remove(chancedEnemy.Role);
						}
						break;
					}
				}
			}
		}
		return this.List_4;
	}

	// Token: 0x060028E4 RID: 10468 RVA: 0x0031767C File Offset: 0x0031587C
	public List<WildSpawnType> GetPotentialByChanceEnemyBotTypes()
	{
		if (this.List_5.Count == 0)
		{
			AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
			if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
			{
				foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
				{
					if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
					{
						for (int j = 0; j < additionalHostilitySettings2.ChancedEnemies.Length; j++)
						{
							AdditionalHostilitySettings.ChancedEnemy chancedEnemy = additionalHostilitySettings2.ChancedEnemies[j];
							if (chancedEnemy.EnemyChance > 0)
							{
								this.List_5.Add(chancedEnemy.Role);
							}
						}
					}
				}
			}
		}
		return this.List_5;
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x00317718 File Offset: 0x00315918
	public bool IsEnemyByChance(BotOwner bot)
	{
		AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
		if (this.List_6.Contains(bot.BotsGroup))
		{
			return true;
		}
		if (this.List_7.Contains(bot.BotsGroup))
		{
			return false;
		}
		if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
		{
			foreach (AdditionalHostilitySettings additionalHostilitySettings2 in additionalHostilitySettings)
			{
				if (additionalHostilitySettings2.BotRole == this.WildSpawnType_0)
				{
					int j = 0;
					while (j < additionalHostilitySettings2.ChancedEnemies.Length)
					{
						AdditionalHostilitySettings.ChancedEnemy chancedEnemy = additionalHostilitySettings2.ChancedEnemies[j];
						if (chancedEnemy.Role == bot.Profile.Info.Settings.Role)
						{
							bool flag = GClass856.IsTrue100((float)chancedEnemy.EnemyChance);
							if (flag)
							{
								this.List_6.Add(bot.BotsGroup);
								return flag;
							}
							this.List_7.Add(bot.BotsGroup);
							return flag;
						}
						else
						{
							j++;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060028E6 RID: 10470 RVA: 0x0031780C File Offset: 0x00315A0C
	public bool IsPlayerEnemy(IPlayer player)
	{
		AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
		AdditionalHostilitySettings additionalHostilitySettings2 = null;
		if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
		{
			foreach (AdditionalHostilitySettings additionalHostilitySettings3 in additionalHostilitySettings)
			{
				if (additionalHostilitySettings3.BotRole == this.WildSpawnType_0)
				{
					additionalHostilitySettings2 = additionalHostilitySettings3;
					break;
				}
			}
		}
		bool flag = false;
		switch (player.Side)
		{
		case EPlayerSide.Usec:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends) || additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return false;
				}
				if (additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysEnemies))
				{
					return true;
				}
				if (additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.ChancedEnemies))
				{
					flag = (flag || GClass856.IsTrue100((float)additionalHostilitySettings2.UsecEnemyChance));
				}
			}
			return this.FileSettings.Mind.DEFAULT_USEC_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies) || flag;
		case EPlayerSide.Bear:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends) || additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return false;
				}
				if (additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysEnemies))
				{
					return true;
				}
				if (additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.ChancedEnemies))
				{
					return flag || GClass856.IsTrue100((float)additionalHostilitySettings2.BearEnemyChance);
				}
			}
			return this.FileSettings.Mind.DEFAULT_BEAR_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies) || flag;
		case EPlayerSide.Savage:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends) || additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return false;
				}
				if (additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysEnemies))
				{
					return true;
				}
				if (additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.ChancedEnemies))
				{
					flag = (flag || GClass856.IsTrue100((float)additionalHostilitySettings2.SavageEnemyChance));
				}
			}
			return this.FileSettings.Mind.DEFAULT_SAVAGE_BEHAVIOUR.HasFlag(EWarnBehaviour.AlwaysEnemies) || flag;
		}
		return false;
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x00317AC8 File Offset: 0x00315CC8
	public bool IsPlayerWarn(IPlayer player)
	{
		AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
		AdditionalHostilitySettings additionalHostilitySettings2 = null;
		if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
		{
			foreach (AdditionalHostilitySettings additionalHostilitySettings3 in additionalHostilitySettings)
			{
				if (additionalHostilitySettings3.BotRole == this.WildSpawnType_0)
				{
					additionalHostilitySettings2 = additionalHostilitySettings3;
					break;
				}
			}
		}
		bool flag = false;
		switch (player.Side)
		{
		case EPlayerSide.Usec:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return true;
				}
				if (additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends))
				{
					return false;
				}
			}
			return this.FileSettings.Mind.DEFAULT_USEC_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn) || flag;
		case EPlayerSide.Bear:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return true;
				}
				if (additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends))
				{
					return false;
				}
			}
			return this.FileSettings.Mind.DEFAULT_BEAR_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn);
		case EPlayerSide.Savage:
			if (additionalHostilitySettings2 != null)
			{
				if (additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.Warn))
				{
					return true;
				}
				if (additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.Neutral) || additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends))
				{
					return false;
				}
			}
			return this.FileSettings.Mind.DEFAULT_SAVAGE_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn) || flag;
		}
		return false;
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x00317CA8 File Offset: 0x00315EA8
	public bool IsPlayerAlwaysFriends(IPlayer player)
	{
		AdditionalHostilitySettings[] additionalHostilitySettings = Singleton<IBotGame>.Instance.BotsController.BotLocationModifier.AdditionalHostilitySettings;
		AdditionalHostilitySettings additionalHostilitySettings2 = null;
		if (additionalHostilitySettings != null && !this.IgnoreBackendHostility())
		{
			foreach (AdditionalHostilitySettings additionalHostilitySettings3 in additionalHostilitySettings)
			{
				if (additionalHostilitySettings3.BotRole == this.WildSpawnType_0)
				{
					additionalHostilitySettings2 = additionalHostilitySettings3;
					break;
				}
			}
		}
		switch (player.Side)
		{
		case EPlayerSide.Usec:
			if (additionalHostilitySettings2 != null)
			{
				return additionalHostilitySettings2.UsecPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends);
			}
			break;
		case EPlayerSide.Bear:
			if (additionalHostilitySettings2 != null)
			{
				return additionalHostilitySettings2.BearPlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends);
			}
			break;
		case EPlayerSide.Savage:
			if (additionalHostilitySettings2 != null)
			{
				return additionalHostilitySettings2.SavagePlayerBehaviour.HasFlag(EWarnBehaviour.AlwaysFriends);
			}
			break;
		}
		return false;
	}

	// Token: 0x04001D32 RID: 7474
	[NonSerialized]
	public BotDifficulty BotDifficulty_0;

	// Token: 0x04001D33 RID: 7475
	[NonSerialized]
	public WildSpawnType WildSpawnType_0;

	// Token: 0x04001D34 RID: 7476
	[NonSerialized]
	public List<WildSpawnType> List_0 = new List<WildSpawnType>();

	// Token: 0x04001D35 RID: 7477
	[NonSerialized]
	public List<WildSpawnType> List_1 = new List<WildSpawnType>();

	// Token: 0x04001D36 RID: 7478
	[NonSerialized]
	public List<WildSpawnType> List_2 = new List<WildSpawnType>();

	// Token: 0x04001D37 RID: 7479
	[NonSerialized]
	public List<WildSpawnType> List_3 = new List<WildSpawnType>();

	// Token: 0x04001D38 RID: 7480
	[NonSerialized]
	public List<WildSpawnType> List_4 = new List<WildSpawnType>();

	// Token: 0x04001D39 RID: 7481
	[NonSerialized]
	public List<WildSpawnType> List_5 = new List<WildSpawnType>();

	// Token: 0x04001D3A RID: 7482
	[NonSerialized]
	public List<BotsGroup> List_6 = new List<BotsGroup>();

	// Token: 0x04001D3B RID: 7483
	[NonSerialized]
	public List<BotsGroup> List_7 = new List<BotsGroup>();

	// Token: 0x04001D3C RID: 7484
	[CompilerGenerated]
	[NonSerialized]
	public BotCurvSettings BotCurvSettings_0;

	// Token: 0x04001D3D RID: 7485
	[CompilerGenerated]
	[NonSerialized]
	public GClass615 Gclass615_0;

	// Token: 0x04001D3E RID: 7486
	[CompilerGenerated]
	[NonSerialized]
	public BotSettingsComponents BotSettingsComponents_0;

	// Token: 0x04001D3F RID: 7487
	[CompilerGenerated]
	[NonSerialized]
	public ScatteringSettingsClass ScatteringSettingsClass;

	// Token: 0x04001D40 RID: 7488
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
