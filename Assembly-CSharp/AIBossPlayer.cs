using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000474 RID: 1140
public class AIBossPlayer : IBossToFollow
{
	// Token: 0x1700060B RID: 1547
	// (get) Token: 0x06002539 RID: 9529 RVA: 0x0018FAFE File Offset: 0x0018DCFE
	public bool IAmBoos { get; }

	// Token: 0x1700060C RID: 1548
	// (get) Token: 0x0600253A RID: 9530 RVA: 0x0018FB06 File Offset: 0x0018DD06
	public bool NeedProtection
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700060D RID: 1549
	// (get) Token: 0x0600253B RID: 9531 RVA: 0x0018FB09 File Offset: 0x0018DD09
	// (set) Token: 0x0600253C RID: 9532 RVA: 0x0018FB11 File Offset: 0x0018DD11
	public PatrollingData PatrollingData { get; set; }

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x0600253D RID: 9533 RVA: 0x0018FB1A File Offset: 0x0018DD1A
	public Vector3 Position
	{
		get
		{
			return this.Player.Position;
		}
	}

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x0600253E RID: 9534 RVA: 0x0018FB27 File Offset: 0x0018DD27
	public Vector3 PositionOrTargetCover
	{
		get
		{
			return this.Player.Position;
		}
	}

	// Token: 0x17000610 RID: 1552
	// (get) Token: 0x0600253F RID: 9535 RVA: 0x0018FB34 File Offset: 0x0018DD34
	public List<BotOwner> Followers { get; } = new List<BotOwner>();

	// Token: 0x17000611 RID: 1553
	// (get) Token: 0x06002540 RID: 9536 RVA: 0x0018FB3C File Offset: 0x0018DD3C
	public int FollowersTargetCount
	{
		get
		{
			return 1;
		}
	}

	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x06002541 RID: 9537 RVA: 0x0018FB3F File Offset: 0x0018DD3F
	public bool IsAlive
	{
		get
		{
			return this.Player.HealthController.IsAlive;
		}
	}

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x06002542 RID: 9538 RVA: 0x0018FB51 File Offset: 0x0018DD51
	public Vector3 PositionIfInCover
	{
		get
		{
			return this.Player.Position;
		}
	}

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x06002543 RID: 9539 RVA: 0x0018FB5E File Offset: 0x0018DD5E
	public float MoveSpeed
	{
		get
		{
			return 0.7f;
		}
	}

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x06002544 RID: 9540 RVA: 0x0018FB65 File Offset: 0x0018DD65
	public bool IsAI
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002545 RID: 9541 RVA: 0x0030BF9C File Offset: 0x0030A19C
	public AIBossPlayer(Player player)
	{
		this.Player = player;
		if (player.Profile.Info.Settings == null)
		{
			this.IAmBoos = 0;
			return;
		}
		this.IAmBoos = player.Profile.Info.Settings.IsBoss();
	}

	// Token: 0x06002546 RID: 9542 RVA: 0x0018FB68 File Offset: 0x0018DD68
	public PatrolPoint GetPatrolPosByIndex(int botFollowerIndex)
	{
		return null;
	}

	// Token: 0x06002547 RID: 9543 RVA: 0x0018FB6B File Offset: 0x0018DD6B
	public ABossLogic GetBossLogic()
	{
		return null;
	}

	// Token: 0x06002548 RID: 9544 RVA: 0x0018FB6E File Offset: 0x0018DD6E
	public void RemoveFollower(BotOwner owner)
	{
		this.Followers.Remove(owner);
	}

	// Token: 0x06002549 RID: 9545 RVA: 0x0018FB7D File Offset: 0x0018DD7D
	public bool IsMe(IPlayer player)
	{
		return player == this.Player;
	}

	// Token: 0x0600254A RID: 9546 RVA: 0x0018FB88 File Offset: 0x0018DD88
	public IPlayer Player()
	{
		return this.Player;
	}

	// Token: 0x0600254B RID: 9547 RVA: 0x0018FB90 File Offset: 0x0018DD90
	public EnemyInfo CurEnemy()
	{
		return null;
	}

	// Token: 0x0600254C RID: 9548 RVA: 0x0030BFF8 File Offset: 0x0030A1F8
	public BotOwner GetFirstFollower(bool withGrenade)
	{
		for (int i = 0; i < this.Followers.Count; i++)
		{
			BotOwner botOwner = this.Followers[i];
			if (botOwner.HealthController.IsAlive && (!withGrenade || botOwner.WeaponManager.Grenades.HaveGrenade))
			{
				return botOwner;
			}
		}
		return null;
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x0018FB93 File Offset: 0x0018DD93
	public void OfferBot(BotOwner bot)
	{
		this.Followers.Add(bot);
		bot.BotFollower.PatrolDataFollower.InitPlayer(this.Player);
		bot.BotFollower.SetToFollow(this, this.Followers.Count - 1, false);
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x0030C050 File Offset: 0x0030A250
	public void Dispose()
	{
		if (this.IAmBoos)
		{
			BotOwner[] array = this.Followers.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].BotFollower.Dispose();
			}
			this.Followers.Clear();
		}
	}

	// Token: 0x04001A61 RID: 6753
	[NonSerialized]
	public Player Player;
}
