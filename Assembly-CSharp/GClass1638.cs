using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Quests;

// Token: 0x020021A0 RID: 8608
public class GClass1638 : GClass1634<AchievementTaskClass>, IDisposable
{
	// Token: 0x06010B82 RID: 68482 RVA: 0x0022DDCC File Offset: 0x0022BFCC
	public GClass1638(string profileId, EPlayerSide profileGroup, Dictionary<MongoID, int> achievementsData, Dictionary<MongoID, float> globalProgressData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters) : base(profileId, profileGroup, conditionCounters)
	{
		this.Dictionary_1 = achievementsData;
		this.Dictionary_2 = globalProgressData;
	}

	// Token: 0x06010B83 RID: 68483 RVA: 0x00639F4C File Offset: 0x0063814C
	public void method_8(GClass4061 template)
	{
		GClass1638.Class3631 @class = new GClass1638.Class3631();
		@class.template = template;
		AchievementDataClass statusData = this.method_9(this.Dictionary_1.FirstOrDefault(new Func<KeyValuePair<MongoID, int>, bool>(@class.method_0)).Value, @class.template);
		AchievementTaskClass newItem = this.method_11(@class.template, statusData, this.Dictionary_0);
		this.Add(newItem);
	}

	// Token: 0x06010B84 RID: 68484 RVA: 0x00639FB0 File Offset: 0x006381B0
	public override void LoadAll()
	{
		foreach (GClass4061 template in GClass4014.Instance.GetAllAchievementTemplates())
		{
			this.method_10(template);
		}
	}

	// Token: 0x06010B85 RID: 68485 RVA: 0x0063A004 File Offset: 0x00638204
	public AchievementDataClass method_9(int unlockDate, GClass4061 template)
	{
		AchievementDataClass achievementDataClass = new AchievementDataClass
		{
			TemplateId = template.Id,
			UnlockDate = unlockDate,
			Status = ((unlockDate == 0) ? EQuestStatus.Started : EQuestStatus.Success),
			GlobalProgressPercent = ((this.Dictionary_2.IsNullOrEmpty<KeyValuePair<MongoID, float>>() || !this.Dictionary_2.ContainsKey(template.Id)) ? 0f : ((float)Math.Round((double)this.Dictionary_2[template.Id], 2)))
		};
		template.GlobalProgress = achievementDataClass.GlobalProgressPercent;
		return achievementDataClass;
	}

	// Token: 0x06010B86 RID: 68486 RVA: 0x0063A094 File Offset: 0x00638294
	public void method_10(GClass4061 template)
	{
		GClass1638.Class3632 @class = new GClass1638.Class3632();
		@class.template = template;
		if (this.Any(new Func<AchievementTaskClass, bool>(@class.method_0)))
		{
			return;
		}
		this.method_8(@class.template);
	}

	// Token: 0x06010B87 RID: 68487 RVA: 0x0022DDE7 File Offset: 0x0022BFE7
	public AchievementTaskClass method_11(GClass4061 template, AchievementDataClass statusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters)
	{
		return new AchievementTaskClass(template, statusData, conditionCounters);
	}

	// Token: 0x06010B88 RID: 68488 RVA: 0x0063A0D0 File Offset: 0x006382D0
	public override void RemoveConditionalsWithoutTemplate()
	{
		GClass1638.Class3633 @class = new GClass1638.Class3633();
		@class.gclass1638_0 = this;
		IReadOnlyCollection<GClass4061> allAchievementTemplates = GClass4014.Instance.GetAllAchievementTemplates();
		@class.i = base.Count - 1;
		while (@class.i >= 0)
		{
			IEnumerable<GClass4061> source = allAchievementTemplates;
			Func<GClass4061, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<GClass4061, bool>(@class.method_0));
			}
			if (!source.Any(predicate))
			{
				base.RemoveAt(@class.i);
			}
			int i = @class.i;
			@class.i = i - 1;
		}
	}

	// Token: 0x06010B89 RID: 68489 RVA: 0x0063A154 File Offset: 0x00638354
	public override void Dispose()
	{
		foreach (AchievementTaskClass achievementTaskClass in this)
		{
			achievementTaskClass.Dispose();
		}
	}

	// Token: 0x0400CD0D RID: 52493
	[NonSerialized]
	public Dictionary<MongoID, int> Dictionary_1;

	// Token: 0x0400CD0E RID: 52494
	[NonSerialized]
	public Dictionary<MongoID, float> Dictionary_2;

	// Token: 0x020038F6 RID: 14582
	[CompilerGenerated]
	public class Class3631
	{
		// Token: 0x060159AB RID: 88491 RVA: 0x002634FB File Offset: 0x002616FB
		public bool method_0(KeyValuePair<MongoID, int> s)
		{
			return s.Key == this.template.Id;
		}

		// Token: 0x040125FB RID: 75259
		public GClass4061 template;
	}

	// Token: 0x020038F7 RID: 14583
	[CompilerGenerated]
	public class Class3632
	{
		// Token: 0x060159AD RID: 88493 RVA: 0x00263521 File Offset: 0x00261721
		public bool method_0(AchievementTaskClass existingAchievement)
		{
			return existingAchievement.Template.Id == this.template.Id;
		}

		// Token: 0x040125FC RID: 75260
		public GClass4061 template;
	}

	// Token: 0x020038F8 RID: 14584
	[CompilerGenerated]
	public class Class3633
	{
		// Token: 0x060159AF RID: 88495 RVA: 0x00263546 File Offset: 0x00261746
		public bool method_0(GClass4061 x)
		{
			return x.Id == this.gclass1638_0[this.i].Template.Id;
		}

		// Token: 0x040125FD RID: 75261
		public GClass1638 gclass1638_0;

		// Token: 0x040125FE RID: 75262
		public int i;

		// Token: 0x040125FF RID: 75263
		public Func<GClass4061, bool> func_0;
	}
}
