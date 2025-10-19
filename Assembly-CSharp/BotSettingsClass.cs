using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200046C RID: 1132
public class BotSettingsClass
{
	// Token: 0x170005FD RID: 1533
	// (get) Token: 0x060024FF RID: 9471 RVA: 0x0018F74D File Offset: 0x0018D94D
	// (set) Token: 0x06002500 RID: 9472 RVA: 0x0018F755 File Offset: 0x0018D955
	public bool IsLastPositionChecked { get; set; }

	// Token: 0x170005FE RID: 1534
	// (get) Token: 0x06002501 RID: 9473 RVA: 0x0018F75E File Offset: 0x0018D95E
	// (set) Token: 0x06002502 RID: 9474 RVA: 0x0018F766 File Offset: 0x0018D966
	public float LastChangeVisionTime { get; set; }

	// Token: 0x170005FF RID: 1535
	// (get) Token: 0x06002503 RID: 9475 RVA: 0x0018F76F File Offset: 0x0018D96F
	// (set) Token: 0x06002504 RID: 9476 RVA: 0x0018F777 File Offset: 0x0018D977
	public float EnemyLastSeenTimeSense { get; set; }

	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x06002505 RID: 9477 RVA: 0x0018F780 File Offset: 0x0018D980
	// (set) Token: 0x06002506 RID: 9478 RVA: 0x0018F788 File Offset: 0x0018D988
	public float EnemyLastSeenTimeReal { get; set; }

	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x06002507 RID: 9479 RVA: 0x0018F791 File Offset: 0x0018D991
	// (set) Token: 0x06002508 RID: 9480 RVA: 0x0018F799 File Offset: 0x0018D999
	public Vector3 SuppressedPos { get; set; }

	// Token: 0x17000602 RID: 1538
	// (get) Token: 0x06002509 RID: 9481 RVA: 0x0018F7A2 File Offset: 0x0018D9A2
	// (set) Token: 0x0600250A RID: 9482 RVA: 0x0018F7AA File Offset: 0x0018D9AA
	public float Single_0 { get; set; }

	// Token: 0x17000603 RID: 1539
	// (get) Token: 0x0600250B RID: 9483 RVA: 0x0018F7B3 File Offset: 0x0018D9B3
	// (set) Token: 0x0600250C RID: 9484 RVA: 0x0018F7BB File Offset: 0x0018D9BB
	public bool IsHaveSeen { get; set; }

	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x0600250D RID: 9485 RVA: 0x0018F7C4 File Offset: 0x0018D9C4
	// (set) Token: 0x0600250E RID: 9486 RVA: 0x0018F7CC File Offset: 0x0018D9CC
	public Vector3 EnemyWeaponRootLastPos { get; set; }

	// Token: 0x17000605 RID: 1541
	// (get) Token: 0x0600250F RID: 9487 RVA: 0x0018F7D5 File Offset: 0x0018D9D5
	// (set) Token: 0x06002510 RID: 9488 RVA: 0x0018F7DD File Offset: 0x0018D9DD
	public EBotEnemyCause Cause { get; set; }

	// Token: 0x17000606 RID: 1542
	// (get) Token: 0x06002511 RID: 9489 RVA: 0x0018F7E6 File Offset: 0x0018D9E6
	// (set) Token: 0x06002512 RID: 9490 RVA: 0x0018F7EE File Offset: 0x0018D9EE
	public Vector3 EnemyLastVisiblePosition
	{
		get
		{
			return this.Vector3_1;
		}
		set
		{
			this.Vector3_1 = value;
			this.EnemyLastSeenTimeReal = Time.time;
			this.BotsGroup_0.SetLastVisionEnemyTimeReal(this.EnemyLastSeenTimeReal, this.Vector3_1);
		}
	}

	// Token: 0x17000607 RID: 1543
	// (get) Token: 0x06002513 RID: 9491 RVA: 0x0018F819 File Offset: 0x0018DA19
	// (set) Token: 0x06002514 RID: 9492 RVA: 0x0018F821 File Offset: 0x0018DA21
	public Vector3 EnemyLastPosition
	{
		get
		{
			return this.Vector3_0;
		}
		set
		{
			this.Vector3_0 = value;
			this.EnemyLastSeenTimeSense = Time.time;
			this.BotsGroup_0.SetLastVisionEnemyTimeSence(this.EnemyLastSeenTimeSense, this.Vector3_0);
			this.IsHaveSeen = true;
		}
	}

	// Token: 0x17000608 RID: 1544
	// (get) Token: 0x06002515 RID: 9493 RVA: 0x0018F853 File Offset: 0x0018DA53
	// (set) Token: 0x06002516 RID: 9494 RVA: 0x0018F85B File Offset: 0x0018DA5B
	public float LastShootTime { get; set; }

	// Token: 0x06002517 RID: 9495 RVA: 0x0018F864 File Offset: 0x0018DA64
	public BotSettingsClass(Player player, BotsGroup botGroup, EBotEnemyCause cause = EBotEnemyCause.Unknown)
	{
		this.Cause = cause;
		this.IsLastPositionChecked = true;
		this.Player = player;
		this.BotsGroup_0 = botGroup;
	}

	// Token: 0x06002518 RID: 9496 RVA: 0x0018F894 File Offset: 0x0018DA94
	public void Clear()
	{
		this.IsLastPositionChecked = true;
		this.EnemyLastSeenTimeSense = Time.time;
	}

	// Token: 0x06002519 RID: 9497 RVA: 0x0030BB74 File Offset: 0x00309D74
	public Vector3 GetPositionForSearch(int searchIndex)
	{
		if (searchIndex < this.Vector3_2.Length)
		{
			float num = Time.time - this.EnemyLastSeenTimeReal;
			float num2 = Time.time - this.Float_0;
			if (num > 5f || num2 > 5f)
			{
				this.Float_0 = Time.time;
				for (int i = 0; i < this.Vector3_2.Length; i++)
				{
					NavMeshHit navMeshHit;
					Vector3 vector;
					if (NavMesh.SamplePosition(this.Vector3_0 + GClass369.BaseDirections[i], out navMeshHit, 2f, -1))
					{
						vector = navMeshHit.position;
					}
					else
					{
						vector = this.Vector3_0;
					}
					this.Vector3_2[i] = vector;
				}
			}
			return this.Vector3_2[searchIndex];
		}
		return this.Vector3_0;
	}

	// Token: 0x0600251A RID: 9498 RVA: 0x0018F8A8 File Offset: 0x0018DAA8
	public void Sync(EnemyInfo info)
	{
		this.EnemyLastSeenTimeReal = info.TimeLastSeenReal;
		this.EnemyLastSeenTimeSense = info.TimeLastSeen;
	}

	// Token: 0x0600251B RID: 9499 RVA: 0x0018F8C2 File Offset: 0x0018DAC2
	public void SetSuppressEndTime(float suppressedEndTime)
	{
		this.Single_0 = suppressedEndTime;
		this.SuppressedPos = this.Vector3_0;
	}

	// Token: 0x0600251C RID: 9500 RVA: 0x0018F8D7 File Offset: 0x0018DAD7
	public bool IsSuppressed()
	{
		return this.Single_0 > Time.time;
	}

	// Token: 0x0600251D RID: 9501 RVA: 0x0030BC2C File Offset: 0x00309E2C
	public bool ShallISuppress()
	{
		return (this.EnemyLastPosition - this.Player.Position).sqrMagnitude <= LocalBotSettingsProviderClass.Core.DELTA_SUPRESS_DISTANCE_SQRT;
	}

	// Token: 0x0600251E RID: 9502 RVA: 0x0018F8E6 File Offset: 0x0018DAE6
	public void SetLastVisionChange(float lastChangeVisionTime)
	{
		this.LastChangeVisionTime = lastChangeVisionTime;
	}

	// Token: 0x0600251F RID: 9503 RVA: 0x0018F8EF File Offset: 0x0018DAEF
	public void SetLastShootTime()
	{
		this.LastShootTime = Time.time;
	}

	// Token: 0x04001A2F RID: 6703
	public Player Player;

	// Token: 0x04001A30 RID: 6704
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001A31 RID: 6705
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001A32 RID: 6706
	[NonSerialized]
	public BotsGroup BotsGroup_0;

	// Token: 0x04001A33 RID: 6707
	[NonSerialized]
	public Vector3[] Vector3_2 = new Vector3[4];

	// Token: 0x04001A34 RID: 6708
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001A35 RID: 6709
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001A36 RID: 6710
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001A37 RID: 6711
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04001A38 RID: 6712
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001A39 RID: 6713
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x04001A3A RID: 6714
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x04001A3B RID: 6715
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001A3C RID: 6716
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x04001A3D RID: 6717
	[CompilerGenerated]
	[NonSerialized]
	public EBotEnemyCause EbotEnemyCause_0;

	// Token: 0x04001A3E RID: 6718
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;
}
