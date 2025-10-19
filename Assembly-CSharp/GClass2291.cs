using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x0200120A RID: 4618
public class GClass2291
{
	// Token: 0x060090F4 RID: 37108 RVA: 0x004B01AC File Offset: 0x004AE3AC
	public ETagStatus GetGroupStatus(PhraseSpeakerClass speaker)
	{
		float num = 9000f;
		foreach (Player player in this.Members)
		{
			if (player.HealthController.IsAlive && player.PlayerId != speaker.Id && player.Transform != null && !(player.Transform.Original == null))
			{
				float num2 = Vector3.Distance(speaker.TrackTransform.position, player.Transform.position);
				if (num2 < num)
				{
					num = num2;
				}
			}
		}
		if (num >= 50f)
		{
			return ETagStatus.Solo;
		}
		return ETagStatus.Coop;
	}

	// Token: 0x060090F5 RID: 37109 RVA: 0x004B0264 File Offset: 0x004AE464
	public void OnPhraseToldInGroup(EPhraseTrigger @event, TaggedClip clip, TagBank bankPlayed, PhraseSpeakerClass speaker)
	{
		GClass2291.Class1465 @class = new GClass2291.Class1465();
		@class.speaker = speaker;
		if (bankPlayed.Blocker > 0f)
		{
			this.Blockers.Add(new Blocker
			{
				Event = @event,
				Time = Time.time + bankPlayed.Blocker
			});
		}
		if (bankPlayed.ChainEvent != null && bankPlayed.ChainEvent.Event != EPhraseTrigger.PhraseNone && bankPlayed.ChainEvent.Event != EPhraseTrigger.None)
		{
			if (UnityEngine.Random.Range(0, 100) > bankPlayed.ChainEvent.Probability)
			{
				return;
			}
			if (bankPlayed.ChainEvent.Who == Chain.ESpeaker.Group)
			{
				Player[] array = this.Members.Where(new Func<Player, bool>(@class.method_0)).ToArray<Player>();
				if (array.Length != 0)
				{
					array[UnityEngine.Random.Range(0, array.Length)].Say(bankPlayed.ChainEvent.Event, false, clip.Length, (ETagStatus)0, 100, false);
				}
			}
		}
	}

	// Token: 0x0400796C RID: 31084
	public string GroupId;

	// Token: 0x0400796D RID: 31085
	public List<Player> Members = new List<Player>();

	// Token: 0x0400796E RID: 31086
	public List<Blocker> Blockers = new List<Blocker>();

	// Token: 0x0400796F RID: 31087
	public Action<EPhraseTrigger, GClass2291, PhraseSpeakerClass> OnEvent;

	// Token: 0x02002A92 RID: 10898
	[CompilerGenerated]
	public class Class1465
	{
		// Token: 0x06012A66 RID: 76390 RVA: 0x00242F46 File Offset: 0x00241146
		public bool method_0(Player member)
		{
			return member.PlayerId != this.speaker.Id;
		}

		// Token: 0x0400F1BC RID: 61884
		public PhraseSpeakerClass speaker;
	}
}
