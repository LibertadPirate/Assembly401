using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020002A0 RID: 672
public class BotLoyaltyData : GClass429
{
	// Token: 0x0600126B RID: 4715 RVA: 0x001820C7 File Offset: 0x001802C7
	public BotLoyaltyData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x002B2530 File Offset: 0x002B0730
	public void Activate()
	{
		this.BotOwner_0.BotsGroup.OnAddNeutral += this.method_0;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
		{
			this.method_0(keyValuePair.Key);
		}
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x002B25B0 File Offset: 0x002B07B0
	public bool CanApply(IPlayer person)
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)
		{
			return person.AIData.IsDrunk;
		}
		bool flag;
		return !this.ShallApplyFollowRequestByLoyalty.TryGetValue(person, out flag) || flag;
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x002B25F8 File Offset: 0x002B07F8
	public void method_0(IPlayer neutral)
	{
		if (this.ShallApplyFollowRequestByLoyalty.ContainsKey(neutral))
		{
			return;
		}
		bool value = GClass856.IsTrue100(neutral.Loyalty.ChanceApplyFollowRequest);
		if (DebugBotData.UseDebugData && DebugBotData.Instance.PhraseRequestAlwaysGood)
		{
			value = true;
		}
		this.ShallApplyFollowRequestByLoyalty.Add(neutral, value);
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x001820DB File Offset: 0x001802DB
	public void Dispose()
	{
		this.BotOwner_0.BotsGroup.OnAddNeutral -= this.method_0;
	}

	// Token: 0x04000E6E RID: 3694
	[NonSerialized]
	public Dictionary<IPlayer, bool> ShallApplyFollowRequestByLoyalty = new Dictionary<IPlayer, bool>();
}
