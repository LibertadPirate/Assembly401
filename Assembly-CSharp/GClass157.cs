using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x0200035D RID: 861
public abstract class GClass157 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x06001BC5 RID: 7109 RVA: 0x00189441 File Offset: 0x00187641
	public GClass157(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass459_0 = new GClass459(bot);
	}

	// Token: 0x06001BC6 RID: 7110 RVA: 0x002E0478 File Offset: 0x002DE678
	public int method_13(out bool anywayAttack, bool resetCache = false)
	{
		if (this.Float_3 + 3f > Time.time && !resetCache)
		{
			anywayAttack = this.Bool_4;
			return this.Int_1;
		}
		int num = 0;
		this.List_0.Clear();
		anywayAttack = false;
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			if (Mathf.Abs(keyValuePair.Value.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_Y_DELTA_TO_BE_ENEMY_BOSS)
			{
				bool flag = keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DITANCE_TO_BE_ENEMY_BOSS;
				if (keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_ONE_IS_CLOSE)
				{
					anywayAttack = true;
				}
				if (flag)
				{
					num++;
					this.List_0.Add(keyValuePair.Value);
				}
			}
		}
		this.Float_3 = Time.time;
		this.Int_1 = num;
		this.Bool_4 = anywayAttack;
		return num;
	}

	// Token: 0x0400131E RID: 4894
	[NonSerialized]
	public GClass459 Gclass459_0;

	// Token: 0x0400131F RID: 4895
	[NonSerialized]
	public float Float_3;

	// Token: 0x04001320 RID: 4896
	[NonSerialized]
	public const float Float_4 = 3f;

	// Token: 0x04001321 RID: 4897
	[NonSerialized]
	public int Int_1;

	// Token: 0x04001322 RID: 4898
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04001323 RID: 4899
	[NonSerialized]
	public List<EnemyInfo> List_0 = new List<EnemyInfo>();
}
