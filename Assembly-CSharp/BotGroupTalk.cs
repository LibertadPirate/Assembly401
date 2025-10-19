using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000459 RID: 1113
public class BotGroupTalk
{
	// Token: 0x0600242A RID: 9258 RVA: 0x00308130 File Offset: 0x00306330
	public BotGroupTalk()
	{
		foreach (EPhraseTrigger key in (EPhraseTrigger[])Enum.GetValues(typeof(EPhraseTrigger)))
		{
			this.NextPossibleTalkTTime.Add(key, 0f);
		}
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x0030819C File Offset: 0x0030639C
	public void PhraseSad(BotOwner bot, EPhraseTrigger ePhrase)
	{
		this.GroupAnyPhraseDelay = bot.Settings.FileSettings.Mind.GROUP_ANY_PHRASE_DELAY;
		this.GroupExactlyPhraseDelay = GClass856.Random(bot.Settings.FileSettings.Mind.GROUP_EXACTLY_PHRASE_DELAY, bot.Settings.FileSettings.Mind.GROUP_EXACTLY_PHRASE_DELAY_MAX);
		this.TotalNextTime = Time.time + this.GroupAnyPhraseDelay;
		this.NextPossibleTalkTTime[ePhrase] = Time.time + this.GroupExactlyPhraseDelay;
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x00308224 File Offset: 0x00306424
	public bool CanSay(BotOwner bot, EPhraseTrigger ePhrase)
	{
		float num;
		return this.TotalNextTime <= Time.time && (!this.NextPossibleTalkTTime.TryGetValue(ePhrase, out num) || num <= Time.time);
	}

	// Token: 0x04001988 RID: 6536
	[NonSerialized]
	public float GroupAnyPhraseDelay = -1f;

	// Token: 0x04001989 RID: 6537
	[NonSerialized]
	public float GroupExactlyPhraseDelay = -1f;

	// Token: 0x0400198A RID: 6538
	[NonSerialized]
	public Dictionary<EPhraseTrigger, float> NextPossibleTalkTTime = new Dictionary<EPhraseTrigger, float>();

	// Token: 0x0400198B RID: 6539
	[NonSerialized]
	public float TotalNextTime;
}
