using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000369 RID: 873
public class GClass173 : GClass167
{
	// Token: 0x06001C95 RID: 7317 RVA: 0x00189D77 File Offset: 0x00187F77
	public GClass173(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x06001C96 RID: 7318 RVA: 0x00189D8C File Offset: 0x00187F8C
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.gesture, "gestus", null);
	}

	// Token: 0x06001C97 RID: 7319 RVA: 0x002E7288 File Offset: 0x002E5488
	public override bool ShallUseNow()
	{
		if (this.Bool_4)
		{
			return true;
		}
		if (this.Float_8 > Time.time)
		{
			return false;
		}
		float num = 3f;
		this.Float_8 = Time.time + num;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
		{
			float magnitude = (keyValuePair.Key.Position - this.BotOwner_0.Position).magnitude;
			if (magnitude < 30f)
			{
				num = 1f;
			}
			if (magnitude < 15f)
			{
				float num2;
				if (this.Dictionary_0.TryGetValue(keyValuePair.Key.Id, out num2) && Time.time - num2 < 8f)
				{
					base.method_13().AddEnemy(keyValuePair.Key, EBotEnemyCause.zryachiyLogic);
					return false;
				}
				if (magnitude < 10f)
				{
					EInteraction einteraction = EInteraction.ThereGesture;
					if (this.BotOwner_0.BotLay.IsLay)
					{
						this.BotOwner_0.BotLay.GetUp(false);
					}
					GClass426 request = new GClass426(keyValuePair.Key, new EInteraction?(einteraction), new GClass425(einteraction));
					this.BotOwner_0.Gesture.TryAddRequest(request, true, false);
					this.Dictionary_0.ForceAddValue(keyValuePair.Key.Id, Time.time);
					this.Float_8 = Time.time + 5f;
					this.Bool_4 = true;
					return true;
				}
				return false;
			}
		}
		this.Float_8 = Time.time + num;
		return false;
	}

	// Token: 0x06001C98 RID: 7320 RVA: 0x00189D9B File Offset: 0x00187F9B
	public override string Name()
	{
		return "CheckZryachiy";
	}

	// Token: 0x06001C99 RID: 7321 RVA: 0x00189DA2 File Offset: 0x00187FA2
	public override AICoreActionEndStruct EndGestus()
	{
		if (this.BotOwner_0.Gesture.CurRequestExecuting())
		{
			return this.AICoreActionEndStruct_1;
		}
		this.Bool_4 = false;
		return base.EndGestus();
	}

	// Token: 0x06001C9A RID: 7322 RVA: 0x00189DCA File Offset: 0x00187FCA
	public override AICoreActionEndStruct EndLayNode()
	{
		return new AICoreActionEndStruct("GetUp", true);
	}

	// Token: 0x06001C9B RID: 7323 RVA: 0x00189DD7 File Offset: 0x00187FD7
	public override AICoreActionEndStruct EndHoldPosition()
	{
		return new AICoreActionEndStruct("DoGestus", true);
	}

	// Token: 0x0400139C RID: 5020
	public const float DIST_TO_BECOM_ENEMY = 7f;

	// Token: 0x0400139D RID: 5021
	[NonSerialized]
	public const float Float_3 = 30f;

	// Token: 0x0400139E RID: 5022
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x0400139F RID: 5023
	[NonSerialized]
	public const float Float_5 = 15f;

	// Token: 0x040013A0 RID: 5024
	[NonSerialized]
	public const float Float_6 = 5f;

	// Token: 0x040013A1 RID: 5025
	[NonSerialized]
	public const float Float_7 = 8f;

	// Token: 0x040013A2 RID: 5026
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x040013A3 RID: 5027
	[NonSerialized]
	public float Float_8;

	// Token: 0x040013A4 RID: 5028
	[NonSerialized]
	public Dictionary<int, float> Dictionary_0 = new Dictionary<int, float>();
}
