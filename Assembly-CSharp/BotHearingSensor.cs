using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020004A2 RID: 1186
public class BotHearingSensor
{
	// Token: 0x06002827 RID: 10279 RVA: 0x0019162C File Offset: 0x0018F82C
	public BotHearingSensor(BotOwner onwer)
	{
		this.BotOwner = onwer;
		this.BotSettings = this.BotOwner.Settings;
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x0019164C File Offset: 0x0018F84C
	public void Init()
	{
		Singleton<BotEventHandler>.Instance.OnSoundPlayed += this.method_0;
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x00312F28 File Offset: 0x00311128
	public void method_0(IPlayer player, Vector3 position, float power, AISoundType type)
	{
		BotHearingSensor.Class286 @class = new BotHearingSensor.Class286();
		@class.botHearingSensor_0 = this;
		@class.player = player;
		@class.position = position;
		@class.power = power;
		@class.type = type;
		if (@class.player.AIData.IsMute)
		{
			return;
		}
		if (this.BotOwner.Memory.GoalEnemy != null)
		{
			this.method_1(@class.player, @class.position, @class.power, @class.type);
			return;
		}
		float num;
		if (this.BotOwner.Memory.GoalTarget.HavePlaceTarget())
		{
			num = this.BotOwner.Settings.FileSettings.Hearing.HEAR_DELAY_WHEN_HAVE_SMT;
		}
		else
		{
			num = this.BotOwner.Settings.FileSettings.Hearing.HEAR_DELAY_WHEN_PEACE;
		}
		if (num > 0f)
		{
			this.BotOwner.AITaskManager.RegisterDelayedTask(this.BotOwner, num, new Action(@class.method_0));
			return;
		}
		this.method_1(@class.player, @class.position, @class.power, @class.type);
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x00313040 File Offset: 0x00311240
	public void method_1(IPlayer player, Vector3 position, float power, AISoundType type)
	{
		if (player != null && this.BotOwner.GetPlayer == Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId))
		{
			return;
		}
		float num = 0f;
		bool flag = false;
		if (player != null)
		{
			if (!this.BotOwner.BotsGroup.IsEnemy(player))
			{
				if ((type == AISoundType.gun || type == AISoundType.silencedGun) && this.BotOwner.BotsGroup.Neutrals.ContainsKey(player))
				{
					flag = true;
				}
				if (!flag && !this.BotOwner.BotsGroup.Enemies.ContainsKey(player))
				{
					return;
				}
			}
			if (flag)
			{
				this.BotOwner.BotsGroup.LastSoundsController.AddNeutralSound(player, position);
				return;
			}
			bool wasHeard = this.method_6(position, power, out num);
			if (type != AISoundType.step)
			{
				if (num < this.BotOwner.Settings.FileSettings.Cover.SOUND_TO_GET_SPOTTED)
				{
					this.BotOwner.Memory.Spotted(false, null, null);
				}
				this.method_2(player, position, power, wasHeard, type);
				return;
			}
			if (this.method_7(num))
			{
				this.method_2(player, position, power, wasHeard, type);
				return;
			}
		}
		else
		{
			bool wasHeard2 = this.method_6(position, power, out num);
			this.method_2(null, position, power, wasHeard2, type);
		}
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x0031317C File Offset: 0x0031137C
	public void method_2(IPlayer enemy, Vector3 pos, float power, bool wasHeard, AISoundType type)
	{
		if (enemy != null && enemy.AIData.IsAI && this.BotOwner.BotsGroup.Contains(enemy.AIData.BotOwner))
		{
			return;
		}
		Vector3 bDir = this.BotOwner.Transform.position - pos;
		float magnitude = bDir.magnitude;
		if (wasHeard)
		{
			float num;
			if (type != AISoundType.step && type - AISoundType.silencedGun <= 1)
			{
				num = magnitude / this.BotOwner.Settings.FileSettings.Hearing.DISPERSION_COEF_GUN;
			}
			else
			{
				num = magnitude / this.BotOwner.Settings.FileSettings.Hearing.DISPERSION_COEF;
			}
			float num2 = GClass856.Random(-num, num);
			float num3 = GClass856.Random(-num, num);
			Vector3 vector = new Vector3(pos.x + num2, pos.y, pos.z + num3);
			PlaceForCheck placeForCheck = this.BotOwner.BotsGroup.AddPointToSearch(vector, power, this.BotOwner, true, true);
			if (placeForCheck == null)
			{
				return;
			}
			if (magnitude < this.BotOwner.Settings.FileSettings.Hearing.RESET_TIMER_DIST)
			{
				this.BotOwner.LookData.ResetUpdateTime();
			}
			GDelegate7 onEnemySounHearded = this.OnEnemySounHearded;
			if (onEnemySounHearded != null)
			{
				onEnemySounHearded(vector, magnitude, type);
			}
			if (enemy != null && magnitude < this.BotOwner.Settings.FileSettings.Mind.BULLET_FEEL_DIST && (type == AISoundType.gun || type == AISoundType.silencedGun))
			{
				if (magnitude >= this.BotOwner.Settings.FileSettings.Hearing.BOT_CLOSE_PANIC_DIST && !this.method_5(this.BotOwner, bDir.magnitude, enemy.LookDirection, bDir))
				{
					this.BotOwner.Memory.SetPanicPoint(placeForCheck, false);
				}
				else
				{
					Vector3 to = pos + enemy.LookDirection;
					bool flag = this.method_3(pos, to, this.BotOwner.Settings.FileSettings.Mind.BULLET_FEEL_CLOSE_SDIST);
					this.BotOwner.Memory.SetPanicPoint(placeForCheck, flag);
					if (flag)
					{
						if (this.BotOwner.Memory.IsInCover)
						{
							this.BotOwner.Memory.BotCurrentCoverInfo.AddShootDirection();
						}
						this.BotOwner.Memory.SetUnderFire(enemy);
						if (magnitude > this.BotOwner.Settings.FileSettings.Hearing.ENEMY_SNIPER_SHOOT_DIST)
						{
							this.BotOwner.BotTalk.Say(EPhraseTrigger.SniperPhrase, false, null);
						}
					}
				}
			}
			if (!this.BotOwner.Memory.GoalTarget.HavePlaceTarget() && this.BotOwner.Memory.GoalEnemy == null)
			{
				this.BotOwner.BotsGroup.CalcGoalForBot(this.BotOwner);
				return;
			}
		}
		else if ((type == AISoundType.gun || type == AISoundType.silencedGun) && magnitude < this.BotOwner.Settings.FileSettings.Mind.BULLET_FEEL_DIST && enemy != null)
		{
			Vector3 to2 = pos + enemy.LookDirection;
			if (this.method_3(pos, to2, this.BotOwner.Settings.FileSettings.Mind.BULLET_FEEL_CLOSE_SDIST))
			{
				if (this.BotOwner.Memory.IsInCover)
				{
					this.BotOwner.Memory.Spotted(false, null, null);
				}
				PlaceForCheck placeForCheck2 = this.BotOwner.BotsGroup.AddPointToSearch(pos, power, this.BotOwner, true, true);
				if (placeForCheck2 == null)
				{
					return;
				}
				this.BotOwner.Memory.SetPanicPoint(placeForCheck2, false);
			}
		}
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x00313514 File Offset: 0x00311714
	public bool method_3(Vector3 from, Vector3 to, float maxSDist)
	{
		return (GClass369.GetProjectionPoint(this.BotOwner.Position + Vector3.up, from, to) - this.BotOwner.Position).sqrMagnitude < maxSDist;
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x00313558 File Offset: 0x00311758
	public bool method_4(Vector3 from, Vector3 to, Vector3 dir, float dist, float maxSDist)
	{
		from += BotOwner.STAY_HEIGHT;
		to += BotOwner.STAY_HEIGHT;
		RaycastHit raycastHit;
		return !Physics.Raycast(new Ray(from, dir), out raycastHit, dist, LayerMaskClass.HighPolyWithTerrainMask) || (raycastHit.point - to).sqrMagnitude < maxSDist;
	}

	// Token: 0x0600282E RID: 10286 RVA: 0x003135BC File Offset: 0x003117BC
	public bool method_5(BotOwner bot, float bDist, Vector3 dir, Vector3 bDir)
	{
		if (Vector3.Dot(dir, bDir) < 0f)
		{
			return false;
		}
		float num = Vector3.Angle(dir, bDir);
		return num < bot.Settings.FileSettings.Hearing.SOUND_DIR_DEEFREE && bDist * Mathf.Tan(num * 0.017453292f) < 23f;
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x00313614 File Offset: 0x00311814
	public bool method_6(Vector3 position, float power, out float dist)
	{
		if (this.BotOwner.IsDead)
		{
			dist = 0f;
			return false;
		}
		dist = (this.BotOwner.Transform.position - position).magnitude;
		float num = this.BotSettings.Current.CurrentHearingSense * power;
		return dist < num;
	}

	// Token: 0x06002830 RID: 10288 RVA: 0x00313670 File Offset: 0x00311870
	public bool method_7(float d)
	{
		if (d < this.BotOwner.Settings.Current.CloseHearingSense)
		{
			return true;
		}
		if (d > this.BotOwner.Settings.Current.FarHearingSense)
		{
			return false;
		}
		float num = this.BotOwner.Settings.Current.FarHearingSense - this.BotOwner.Settings.Current.CloseHearingSense;
		float num2 = d - this.BotOwner.Settings.Current.CloseHearingSense;
		float num3 = 1f - num2 / num;
		return GClass856.Random(0f, 1f) < num3;
	}

	// Token: 0x06002831 RID: 10289 RVA: 0x00191664 File Offset: 0x0018F864
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnSoundPlayed -= this.method_0;
	}

	// Token: 0x04001BD1 RID: 7121
	[NonSerialized]
	public BotOwner BotOwner;

	// Token: 0x04001BD2 RID: 7122
	[NonSerialized]
	public BotDifficultySettingsClass BotSettings;

	// Token: 0x04001BD3 RID: 7123
	public GDelegate7 OnEnemySounHearded;

	// Token: 0x020022E5 RID: 8933
	[CompilerGenerated]
	public class Class286
	{
		// Token: 0x06010F5B RID: 69467 RVA: 0x00230825 File Offset: 0x0022EA25
		public void method_0()
		{
			if (!this.botHearingSensor_0.BotOwner.IsDead)
			{
				this.botHearingSensor_0.method_1(this.player, this.position, this.power, this.type);
			}
		}

		// Token: 0x0400D1F5 RID: 53749
		public BotHearingSensor botHearingSensor_0;

		// Token: 0x0400D1F6 RID: 53750
		public IPlayer player;

		// Token: 0x0400D1F7 RID: 53751
		public Vector3 position;

		// Token: 0x0400D1F8 RID: 53752
		public float power;

		// Token: 0x0400D1F9 RID: 53753
		public AISoundType type;
	}
}
