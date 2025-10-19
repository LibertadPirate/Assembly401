using System;
using System.Collections.Generic;
using System.Text;
using EFT;

// Token: 0x020003AF RID: 943
public class GClass540 : EnemyInfo
{
	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x06001E25 RID: 7717 RVA: 0x0018AF17 File Offset: 0x00189117
	public bool CanAttack
	{
		get
		{
			return base.HaveSeenPersonal;
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x06001E26 RID: 7718 RVA: 0x0018AF1F File Offset: 0x0018911F
	public override EEnemyPartVisibleType VisibleType
	{
		get
		{
			if (!this.CanAttack)
			{
				return base.VisibleType;
			}
			return EEnemyPartVisibleType.Visible;
		}
	}

	// Token: 0x06001E27 RID: 7719 RVA: 0x002EDBF4 File Offset: 0x002EBDF4
	public GClass540(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotSettingsClass groupInfo) : base(botsGroup, enemy, owner, groupInfo)
	{
		base.Person.AIData.OnComeToPlace += this.method_24;
		base.Person.AIData.OnLeavePlace += this.method_23;
		this.method_22();
	}

	// Token: 0x06001E28 RID: 7720 RVA: 0x002EDC58 File Offset: 0x002EBE58
	public void method_22()
	{
		foreach (AIPlaceInfo aiplaceInfo in base.Person.AIData.CurrentZones)
		{
			if (aiplaceInfo.InfoLogicAllEnemy != null)
			{
				AIPlaceInfoLogicBoar aiplaceInfoLogicBoar = aiplaceInfo.InfoLogicAllEnemy as AIPlaceInfoLogicBoar;
				if (aiplaceInfoLogicBoar != null)
				{
					this.HashSet_0.Add(aiplaceInfoLogicBoar);
					bool boolean_ = this.Boolean_0;
				}
			}
		}
		this.method_25(this.HashSet_0);
	}

	// Token: 0x06001E29 RID: 7721 RVA: 0x002EDCEC File Offset: 0x002EBEEC
	public override string GetDebugInfo()
	{
		return string.Format(" [V:{0} origin:{1}]  [S:{2}(origin:{3})]", new object[]
		{
			this.IsVisible,
			base.IsVisible,
			this.CanShoot,
			this.CanShoot_1
		}) + string.Format(" VisibleType:{0}  VisibleDist:{1} EnemyDistance:{2}  ", this.VisibleType, base.Owner.LookSensor.VisibleDist, base.Distance);
	}

	// Token: 0x06001E2A RID: 7722 RVA: 0x002EDD7C File Offset: 0x002EBF7C
	public void method_23(AIPlaceInfo place)
	{
		if (place.InfoLogicAllEnemy != null)
		{
			AIPlaceInfoLogicBoar aiplaceInfoLogicBoar = place.InfoLogicAllEnemy as AIPlaceInfoLogicBoar;
			if (aiplaceInfoLogicBoar != null)
			{
				this.HashSet_0.Remove(aiplaceInfoLogicBoar);
				bool boolean_ = this.Boolean_0;
			}
		}
		this.method_25(this.HashSet_0);
	}

	// Token: 0x06001E2B RID: 7723 RVA: 0x002EDDC8 File Offset: 0x002EBFC8
	public void method_24(AIPlaceInfo place)
	{
		if (place.InfoLogicAllEnemy != null)
		{
			AIPlaceInfoLogicBoar aiplaceInfoLogicBoar = place.InfoLogicAllEnemy as AIPlaceInfoLogicBoar;
			if (aiplaceInfoLogicBoar != null)
			{
				this.HashSet_0.Add(aiplaceInfoLogicBoar);
				bool boolean_ = this.Boolean_0;
			}
		}
		this.method_25(this.HashSet_0);
	}

	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x06001E2C RID: 7724 RVA: 0x0018AF31 File Offset: 0x00189131
	public bool Boolean_0
	{
		get
		{
			return GClass398.Instance.IsTraceEnable();
		}
	}

	// Token: 0x06001E2D RID: 7725 RVA: 0x002EDE14 File Offset: 0x002EC014
	public void method_25(HashSet<AIPlaceInfoLogicBoar> current)
	{
		bool bool_ = false;
		using (HashSet<AIPlaceInfoLogicBoar>.Enumerator enumerator = current.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.PermanentVision)
				{
					bool_ = true;
				}
			}
		}
		this.Bool_0 = bool_;
		if (this.Boolean_0)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format("Recheck boar. Count:{0}  botId:{1}  enemy:{2} ", current.Count, base.Owner.Id, base.Person.Profile.Nickname));
			stringBuilder.AppendLine(" Recheck:");
			foreach (AIPlaceInfoLogicBoar aiplaceInfoLogicBoar in current)
			{
				stringBuilder.Append(string.Format(" {0} logic.PermanentVision:{1} ", aiplaceInfoLogicBoar.name, aiplaceInfoLogicBoar.PermanentVision));
			}
			stringBuilder.AppendLine("");
			stringBuilder.Append(string.Format("RESULT: _isPermanentVision:{0}", this.Bool_0));
		}
	}

	// Token: 0x06001E2E RID: 7726 RVA: 0x0018AF3D File Offset: 0x0018913D
	public override void Dispose()
	{
		base.Person.AIData.OnComeToPlace -= this.method_24;
		base.Person.AIData.OnLeavePlace -= this.method_23;
		base.Dispose();
	}

	// Token: 0x040015E5 RID: 5605
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040015E6 RID: 5606
	[NonSerialized]
	public HashSet<AIPlaceInfoLogicBoar> HashSet_0 = new HashSet<AIPlaceInfoLogicBoar>();
}
