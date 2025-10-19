using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003BB RID: 955
public class GClass478 : BotEnemyChooser
{
	// Token: 0x06001EDB RID: 7899 RVA: 0x0018B719 File Offset: 0x00189919
	public GClass478([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x0018B72D File Offset: 0x0018992D
	public override void Activate()
	{
		if (this.BotOwner_0.SpawnProfileData.SpawnParams.TriggerType == SpawnTriggerType.byQuest)
		{
			this.String_0 = this.BotOwner_0.SpawnProfileData.SpawnParams.Id_spawn;
		}
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x002F1320 File Offset: 0x002EF520
	public override float CalcWeight(float dist, EnemyInfo enemyInfo)
	{
		float num = dist;
		bool flag = false;
		if (!this.String_0.IsNullOrEmpty<char>() && !this.Dictionary_0.TryGetValue(enemyInfo, out flag))
		{
			Player everExistedPlayerByID = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(enemyInfo.Person.ProfileId);
			if (everExistedPlayerByID != null && everExistedPlayerByID.AbstractQuestControllerClass != null)
			{
				flag = (everExistedPlayerByID.AbstractQuestControllerClass.Quests.GetConditional(this.String_0) != null);
				this.Dictionary_0.Add(enemyInfo, flag);
			}
		}
		if (!flag)
		{
			num += 10000f;
		}
		if (!enemyInfo.IsVisible)
		{
			num += 10000f;
		}
		if (!enemyInfo.CanShoot)
		{
			num += 10000f;
		}
		return num;
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x0018B762 File Offset: 0x00189962
	public override void Dispose()
	{
		this.Dictionary_0.Clear();
		base.Dispose();
	}

	// Token: 0x04001644 RID: 5700
	[NonSerialized]
	public string String_0;

	// Token: 0x04001645 RID: 5701
	[NonSerialized]
	public Dictionary<EnemyInfo, bool> Dictionary_0 = new Dictionary<EnemyInfo, bool>();
}
