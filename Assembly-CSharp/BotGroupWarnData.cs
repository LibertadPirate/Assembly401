using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000299 RID: 665
public class BotGroupWarnData
{
	// Token: 0x17000431 RID: 1073
	// (get) Token: 0x06001211 RID: 4625 RVA: 0x00181C04 File Offset: 0x0017FE04
	public BotOwner Boss
	{
		get
		{
			return this.Group.BossGroup.Boss;
		}
	}

	// Token: 0x17000432 RID: 1074
	// (get) Token: 0x06001212 RID: 4626 RVA: 0x00181C16 File Offset: 0x0017FE16
	public float Single_0
	{
		get
		{
			return this.Boss.Settings.FileSettings.Boss.WARN_PLAYER_PERIOD;
		}
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00181C32 File Offset: 0x0017FE32
	public BotGroupWarnData(BotsGroup group)
	{
		this.Group = group;
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x002B07E4 File Offset: 0x002AE9E4
	public virtual void UpdateDistToScavsPlayersAndWarnIntruders()
	{
		List<Player> list = new List<Player>();
		this.WarnTargets = this.method_10(this.WarnTargets);
		if (this.Boss == null)
		{
			return;
		}
		foreach (BotSettingsClass botSettingsClass in this.WarnTargets)
		{
			Player player = botSettingsClass.Player;
			if (player.HealthController.IsAlive && !this.Boss.PlayerFollowData.IsFollower(player) && this.Boss.Settings.IsPlayerWarn(player))
			{
				float sqrMagnitude = (player.Position - this.Boss.Position).sqrMagnitude;
				if (Mathf.Abs(player.Position.y - this.Boss.Position.y) < this.method_1(player) && sqrMagnitude < this.method_2(player))
				{
					list.Add(player);
				}
				else if (!this.WarningPlayers.Contains(player.Id))
				{
					this.method_0(botSettingsClass, ref list);
				}
			}
		}
		this.method_6(list);
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x002B0924 File Offset: 0x002AEB24
	public void method_0(BotSettingsClass targetToWarn, ref List<Player> players2Enemies)
	{
		Player player = targetToWarn.Player;
		float num = this.method_2(player);
		float num2 = this.method_3(player);
		EPlayerSide side = player.Profile.Side;
		float num3;
		if (side != EPlayerSide.Usec)
		{
			if (side != EPlayerSide.Bear)
			{
				num3 = this.method_3(player);
			}
			else
			{
				num3 = this.method_4(player);
			}
		}
		else
		{
			num3 = this.method_5(player);
		}
		BotOwner botOwner = null;
		float num4 = float.MaxValue;
		for (int i = 0; i < this.Group.MembersCount; i++)
		{
			BotOwner botOwner2 = this.Group.Member(i);
			bool flag = Mathf.Abs(player.Position.y - botOwner2.Position.y) < this.method_1(player);
			float sqrMagnitude = (botOwner2.Position - player.Position).sqrMagnitude;
			if (flag && (sqrMagnitude < num || (this.Boss.Boss.Followers.Count < this.Boss.Settings.FileSettings.Boss.COUNT_FOLLOWERS_TO_WARN && !this.Boss.BotsController.BotTradersServices.LighthouseKeeperServices.ShallWarn(this.Boss, player))) && sqrMagnitude < num2)
			{
				players2Enemies.Add(player);
				return;
			}
			float sqrMagnitude2 = (botOwner2.Position - player.Position).sqrMagnitude;
			GClass428 gclass2;
			if (sqrMagnitude2 < num3)
			{
				bool flag2 = Mathf.Abs(player.Position.y - botOwner2.Position.y) < this.Boss.Settings.FileSettings.Patrol.MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER;
				if (this.Boss.Settings.FileSettings.Boss.SHALL_WARN)
				{
					GClass428 gclass;
					if (this.PlayersWarned.TryGetValue(player, out gclass))
					{
						if (gclass.ShallAttack(this.Boss, player))
						{
							players2Enemies.Add(player);
						}
						else if (gclass.ComeInsideTime + this.Single_0 < Time.time)
						{
							this.PlayersWarned.Remove(player);
						}
					}
					else if (sqrMagnitude2 < num4)
					{
						botOwner = botOwner2;
						num4 = sqrMagnitude2;
					}
				}
				else if (sqrMagnitude < this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_SHOOT_SQRT && flag2)
				{
					players2Enemies.Add(player);
				}
			}
			else if (this.PlayersWarned.TryGetValue(player, out gclass2))
			{
				gclass2.ComeAway();
			}
		}
		if (botOwner != null)
		{
			this.method_7(player, botOwner);
		}
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x002B0BA0 File Offset: 0x002AEDA0
	public float method_1(Player player)
	{
		if (this.Boss.BotsGroup.IsAlly(player))
		{
			return this.Boss.Settings.FileSettings.Patrol.MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER_ALLY;
		}
		return this.Boss.Settings.FileSettings.Patrol.MAX_YDIST_TO_START_WARN_REQUEST_TO_REQUESTER;
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x002B0BF8 File Offset: 0x002AEDF8
	public float method_2(Player player)
	{
		if (this.Boss.BotsGroup.IsAlly(player))
		{
			return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_SHOOT_SQRT_ALLY;
		}
		return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_SHOOT_SQRT;
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x002B0C50 File Offset: 0x002AEE50
	public float method_3(Player player)
	{
		if (this.Boss.BotsGroup.IsAlly(player))
		{
			return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT_ALLY;
		}
		return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT;
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x002B0CA8 File Offset: 0x002AEEA8
	public float method_4(Player player)
	{
		if (this.Boss.BotsGroup.IsAlly(player))
		{
			return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT_BEAR_ALLY;
		}
		return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT_BEAR;
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x002B0D00 File Offset: 0x002AEF00
	public float method_5(Player player)
	{
		if (this.Boss.BotsGroup.IsAlly(player))
		{
			return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT_USEC_ALLY;
		}
		return this.Boss.Settings.FileSettings.Boss.BOSS_DIST_TO_WARNING_SQRT_USEC;
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00181C6D File Offset: 0x0017FE6D
	public void PlayerDead(Player player)
	{
		this.PlayersWarned.Remove(player);
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x002B0D58 File Offset: 0x002AEF58
	public void method_6(List<Player> players2Enemies)
	{
		for (int i = 0; i < players2Enemies.Count; i++)
		{
			Player player = players2Enemies[i];
			if (!(player == null))
			{
				for (int j = 0; j < this.Boss.BotsGroup.MembersCount; j++)
				{
					this.Boss.BotsGroup.AddPointToSearch(player.Position, 150f, this.Boss, true, true);
				}
				this.PlayersWarned.Remove(player);
				this.Boss.BotsGroup.AddEnemy(player, EBotEnemyCause.warn);
				if (this.Boss.Settings.FileSettings.Boss.SET_CHEAT_VISIBLE_WHEN_ADD_TO_ENEMY)
				{
					for (int k = 0; k < this.Boss.BotsGroup.MembersCount; k++)
					{
						foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.Boss.BotsGroup.Member(k).EnemiesController.EnemyInfos)
						{
							if (keyValuePair.Key.Id == player.Id)
							{
								keyValuePair.Value.SetVisible(true);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x002B0EA4 File Offset: 0x002AF0A4
	public void method_7(Player playerToWarn, BotOwner closestBot)
	{
		closestBot.BotTalk.Say(EPhraseTrigger.Scav, false, null);
		GClass428 gclass;
		if (this.PlayersWarned.TryGetValue(playerToWarn, out gclass))
		{
			gclass.Return();
			return;
		}
		GClass428 gclass2 = new GClass428();
		this.PlayersWarned.Add(playerToWarn, gclass2);
		if (closestBot.WarnData.ThrowWarnPlayerRequest(playerToWarn, gclass2))
		{
			this.WarningPlayers.Add(playerToWarn.Id);
		}
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x002B0F14 File Offset: 0x002AF114
	public void method_8(Dictionary<int, BotSettingsClass> warnTargets)
	{
		foreach (Player player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
		{
			if (player != null)
			{
				Player player2 = player;
				if (!this.method_9(player2) && !this.Boss.EnemiesController.IsEnemy(player) && !warnTargets.ContainsKey(player2.Id))
				{
					if (!player2.AIData.IsAI && ((player2.Profile.Info.Side == EPlayerSide.Bear && this.Boss.Settings.FileSettings.Mind.DEFAULT_BEAR_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn)) || (player2.Profile.Info.Side == EPlayerSide.Usec && this.Boss.Settings.FileSettings.Mind.DEFAULT_USEC_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn)) || (player2.Profile.Info.Side == EPlayerSide.Savage && this.Boss.Settings.FileSettings.Mind.DEFAULT_SAVAGE_BEHAVIOUR.HasFlag(EWarnBehaviour.Warn))))
					{
						warnTargets.Add(player2.Id, new BotSettingsClass(player2, this.Boss.BotsGroup, EBotEnemyCause.Unknown));
					}
					else if (player2.AIData.IsAI && this.Boss.Settings.FileSettings.Mind.WARN_BOT_TYPES.Contains(player2.Profile.Info.Settings.Role) && player2.AIData.BotOwner.BotState == EBotState.Active && !this.Boss.BotsGroup.Contains(player2.AIData.BotOwner))
					{
						warnTargets.Add(player2.Id, new BotSettingsClass(player2, this.Boss.BotsGroup, EBotEnemyCause.Unknown));
					}
				}
			}
		}
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x002B1138 File Offset: 0x002AF338
	public bool method_9(Player enemyInfo)
	{
		WildSpawnType role = this.Boss.Profile.Info.Settings.Role;
		if (role <= WildSpawnType.followerBirdEye)
		{
			if (role == WildSpawnType.pmcBot)
			{
				return false;
			}
			switch (role)
			{
			case WildSpawnType.sectantWarrior:
			case WildSpawnType.sectantPriest:
			case WildSpawnType.exUsec:
			case WildSpawnType.bossKnight:
			case WildSpawnType.followerBigPipe:
			case WildSpawnType.followerBirdEye:
				return false;
			}
		}
		else if (role == WildSpawnType.arenaFighterEvent || role - WildSpawnType.peacefullZryachiyEvent <= 2)
		{
			return false;
		}
		return enemyInfo.Loyalty.BossNoAttack;
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x002B11B4 File Offset: 0x002AF3B4
	public List<BotSettingsClass> method_10(List<BotSettingsClass> warnTargets)
	{
		this.WarnTargetsByPlayerId.Clear();
		this.method_8(this.WarnTargetsByPlayerId);
		warnTargets.Clear();
		foreach (KeyValuePair<int, BotSettingsClass> keyValuePair in this.WarnTargetsByPlayerId)
		{
			BotSettingsClass value = keyValuePair.Value;
			if (value.Player.HealthController.IsAlive)
			{
				if (this.Boss.PlayerFollowData.HaveToFollow)
				{
					if (!value.Player.AIData.IsAI && !this.Boss.PlayerFollowData.IsFollower(value.Player))
					{
						string followGroupId = this.Boss.PlayerFollowData.FollowGroupId;
						if (followGroupId.IsNullOrEmpty<char>() || value.Player.GroupId.IsNullOrEmpty<char>() || value.Player.GroupId != followGroupId)
						{
							warnTargets.Add(value);
						}
					}
				}
				else if (this.method_11(value))
				{
					warnTargets.Add(value);
				}
			}
		}
		return warnTargets;
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x002B12D8 File Offset: 0x002AF4D8
	public bool method_11(BotSettingsClass enemyInfo)
	{
		return !enemyInfo.Player.IsAI || ((enemyInfo.Player.GroupId != this.Boss.GroupId || enemyInfo.Player.GroupId == null) && enemyInfo.Player.AIData.BotOwner != null && !enemyInfo.Player.AIData.BotOwner.IsDead);
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x002B1350 File Offset: 0x002AF550
	public void WarnComplete(Player player)
	{
		this.WarningPlayers.Remove(player.Id);
		GClass428 gclass;
		if (this.PlayersWarned.TryGetValue(player, out gclass))
		{
			gclass.WarnedTime = Time.time;
		}
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x00181C7C File Offset: 0x0017FE7C
	public void DisposeCallback(Player player)
	{
		this.WarningPlayers.Remove(player.Id);
	}

	// Token: 0x04000E34 RID: 3636
	[NonSerialized]
	public Dictionary<Player, GClass428> PlayersWarned = new Dictionary<Player, GClass428>();

	// Token: 0x04000E35 RID: 3637
	[NonSerialized]
	public List<BotSettingsClass> WarnTargets = new List<BotSettingsClass>();

	// Token: 0x04000E36 RID: 3638
	[NonSerialized]
	public BotsGroup Group;

	// Token: 0x04000E37 RID: 3639
	[NonSerialized]
	public Dictionary<int, BotSettingsClass> WarnTargetsByPlayerId = new Dictionary<int, BotSettingsClass>();

	// Token: 0x04000E38 RID: 3640
	[NonSerialized]
	public HashSet<int> WarningPlayers = new HashSet<int>();
}
