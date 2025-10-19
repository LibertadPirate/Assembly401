using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000122 RID: 290
public class GClass386 : IPositionPoint
{
	// Token: 0x17000208 RID: 520
	// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0017A662 File Offset: 0x00178862
	// (set) Token: 0x060007AA RID: 1962 RVA: 0x0017A66A File Offset: 0x0017886A
	public Vector3 Position { get; set; }

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x060007AB RID: 1963 RVA: 0x0017A673 File Offset: 0x00178873
	// (set) Token: 0x060007AC RID: 1964 RVA: 0x0017A67B File Offset: 0x0017887B
	public bool IsOnNavMesh { get; set; }

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x060007AD RID: 1965 RVA: 0x0017A684 File Offset: 0x00178884
	public EPlayerSide Side { get; }

	// Token: 0x1700020B RID: 523
	// (get) Token: 0x060007AE RID: 1966 RVA: 0x0017A68C File Offset: 0x0017888C
	public Vector3 BodyPosition { get; }

	// Token: 0x060007AF RID: 1967 RVA: 0x00285288 File Offset: 0x00283488
	public GClass386(BotsGroup coreGroup, List<BotsGroup> groups, bool isAI, EPlayerSide side, Vector3 pos, IPlayer player)
	{
		this.Player = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(player.ProfileId);
		if (this.Player != null && this.Player.PlayerBones != null && this.Player.PlayerBones.Ribcage != null)
		{
			this.BodyPosition = this.Player.PlayerBones.Ribcage.position;
		}
		this.List_0 = groups;
		this.Side = side;
		this.Bool_2 = isAI;
		NavMeshHit navMeshHit;
		this.IsOnNavMesh = NavMesh.SamplePosition(pos, out navMeshHit, 1f, -1);
		if (this.IsOnNavMesh)
		{
			this.Position = navMeshHit.position;
		}
		else
		{
			this.Position = pos;
		}
		this.CreatedTime = Time.time;
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0017A694 File Offset: 0x00178894
	public bool IsEnemiesBody(EPlayerSide sideFounder)
	{
		return !this.Bool_2 || this.Side != sideFounder;
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x0017A6AC File Offset: 0x001788AC
	public void ConnectedToGroups()
	{
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x0028535C File Offset: 0x0028355C
	public bool IsVisibleBy(BotOwner owner)
	{
		if (!this.Bool_0 && (owner.Transform.position - this.Position).sqrMagnitude < owner.Settings.FileSettings.Mind.DIST_TO_FOUND_SQRT && !Physics.Linecast(owner.MyHead.position, this.Position, LayerMaskClass.HighPolyWithTerrainMask))
		{
			this.Bool_0 = true;
			return true;
		}
		return false;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x002853D4 File Offset: 0x002835D4
	public void AddEnemyToGroups(IPlayer person, BotOwner bot, EBotEnemyCause cause)
	{
		Vector3 position = bot.Transform.position;
		Vector3 v = this.Position - position;
		Vector3 suspectedPoint = this.Position + GClass855.NormalizeFastSelf(v) * 50f;
		foreach (BotsGroup botsGroup in this.List_0)
		{
			botsGroup.AddPointToSearch(suspectedPoint, 350f, bot, true, true);
			if (person != null)
			{
				botsGroup.AddEnemy(person, cause);
			}
		}
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x0017A6AE File Offset: 0x001788AE
	public void InspectionComplete()
	{
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x0017A6B0 File Offset: 0x001788B0
	public void SetUnderWork(BotOwner owner)
	{
		this.Int_0 = owner.Id;
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x0017A6BE File Offset: 0x001788BE
	public bool IsFreeFor(BotOwner owner)
	{
		return this.Int_0 <= 0 || this.Int_0 == owner.Id;
	}

	// Token: 0x040006DA RID: 1754
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040006DB RID: 1755
	public float CreatedTime;

	// Token: 0x040006DC RID: 1756
	public Player Player;

	// Token: 0x040006DD RID: 1757
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040006DE RID: 1758
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040006DF RID: 1759
	[NonSerialized]
	public List<BotsGroup> List_0;

	// Token: 0x040006E0 RID: 1760
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040006E1 RID: 1761
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x040006E2 RID: 1762
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerSide EplayerSide_0;

	// Token: 0x040006E3 RID: 1763
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_1;
}
