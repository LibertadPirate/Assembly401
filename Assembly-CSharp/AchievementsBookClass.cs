using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;

// Token: 0x020015CD RID: 5581
public class AchievementsBookClass : GClass1634<GClass3994>, IDisposable
{
	// Token: 0x0600B08B RID: 45195 RVA: 0x001ED7F1 File Offset: 0x001EB9F1
	public AchievementsBookClass(string profileId, EPlayerSide profileGroup, IEnumerable<GClass2660> prestigeStatusData, Dictionary<MongoID, TaskConditionCounterClass> conditionCounters) : base(profileId, profileGroup, conditionCounters)
	{
		this.Ienumerable_0 = prestigeStatusData;
		this.Ienumerable_1 = Singleton<BackendConfigSettingsClass>.Instance.PrestigeSettings.Templates;
	}

	// Token: 0x0600B08C RID: 45196 RVA: 0x00514FA4 File Offset: 0x005131A4
	public void method_8(GClass2661 template)
	{
		GClass2660 statusData = this.method_9(template);
		GClass3994 newItem = new GClass3994(template, this.Dictionary_0, statusData);
		this.Add(newItem);
	}

	// Token: 0x0600B08D RID: 45197 RVA: 0x00514FD0 File Offset: 0x005131D0
	public override void LoadAll()
	{
		foreach (GClass2661 template in this.Ienumerable_1)
		{
			this.method_10(template);
		}
	}

	// Token: 0x0600B08E RID: 45198 RVA: 0x00515020 File Offset: 0x00513220
	public GClass2660 method_9(GClass2661 template)
	{
		foreach (GClass2660 gclass in this.Ienumerable_0)
		{
			if (gclass.TemplateId == template.Id)
			{
				return gclass;
			}
		}
		return null;
	}

	// Token: 0x0600B08F RID: 45199 RVA: 0x00515084 File Offset: 0x00513284
	public void method_10(GClass2661 template)
	{
		AchievementsBookClass.Class2137 @class = new AchievementsBookClass.Class2137();
		@class.template = template;
		if (this.Any(new Func<GClass3994, bool>(@class.method_0)))
		{
			return;
		}
		this.method_8(@class.template);
	}

	// Token: 0x0600B090 RID: 45200 RVA: 0x005150C0 File Offset: 0x005132C0
	public override void RemoveConditionalsWithoutTemplate()
	{
		AchievementsBookClass.Class2138 @class = new AchievementsBookClass.Class2138();
		@class.AchievementsBookClass = this;
		@class.i = base.Count - 1;
		while (@class.i >= 0)
		{
			IEnumerable<GClass2661> ienumerable_ = this.Ienumerable_1;
			Func<GClass2661, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<GClass2661, bool>(@class.method_0));
			}
			if (!ienumerable_.Any(predicate))
			{
				base.RemoveAt(@class.i);
			}
			int i = @class.i;
			@class.i = i - 1;
		}
	}

	// Token: 0x0600B091 RID: 45201 RVA: 0x0051513C File Offset: 0x0051333C
	public override void Dispose()
	{
		foreach (GClass3994 gclass in this)
		{
			gclass.Dispose();
		}
	}

	// Token: 0x04008F0E RID: 36622
	[NonSerialized]
	public IEnumerable<GClass2660> Ienumerable_0;

	// Token: 0x04008F0F RID: 36623
	[NonSerialized]
	public IEnumerable<GClass2661> Ienumerable_1;

	// Token: 0x02002F25 RID: 12069
	[CompilerGenerated]
	public class Class2137
	{
		// Token: 0x0601383A RID: 79930 RVA: 0x0024BDC1 File Offset: 0x00249FC1
		public bool method_0(GClass3994 existingPrestigeLevel)
		{
			return existingPrestigeLevel.Template.Id == this.template.Id;
		}

		// Token: 0x04010475 RID: 66677
		public GClass2661 template;
	}

	// Token: 0x02002F26 RID: 12070
	[CompilerGenerated]
	public class Class2138
	{
		// Token: 0x0601383C RID: 79932 RVA: 0x0024BDE6 File Offset: 0x00249FE6
		public bool method_0(GClass2661 x)
		{
			return x.Id == this.AchievementsBookClass[this.i].Template.Id;
		}

		// Token: 0x04010476 RID: 66678
		public AchievementsBookClass AchievementsBookClass;

		// Token: 0x04010477 RID: 66679
		public int i;

		// Token: 0x04010478 RID: 66680
		public Func<GClass2661, bool> func_0;
	}
}
