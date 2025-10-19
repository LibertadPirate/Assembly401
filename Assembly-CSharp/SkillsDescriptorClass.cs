using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x020011A7 RID: 4519
[GAttribute29]
public class SkillsDescriptorClass
{
	// Token: 0x06008E33 RID: 36403 RVA: 0x001D767B File Offset: 0x001D587B
	public SkillsDescriptorClass()
	{
	}

	// Token: 0x06008E34 RID: 36404 RVA: 0x004A450C File Offset: 0x004A270C
	public SkillsDescriptorClass(SkillManager skillManager)
	{
		if (skillManager.Skills != null)
		{
			this.Common = skillManager.Skills.Select(new Func<SkillClass, SkillsDescriptorClass.GClass2225>(SkillsDescriptorClass.Class1418.class1418_0.method_0)).ToArray<SkillsDescriptorClass.GClass2225>();
		}
		if (skillManager.Mastering != null)
		{
			this.Mastering = skillManager.Mastering.Select(new Func<KeyValuePair<string, MasterSkillClass>, SkillsDescriptorClass.GClass2226>(SkillsDescriptorClass.Class1418.class1418_0.method_1)).ToArray<SkillsDescriptorClass.GClass2226>();
		}
	}

	// Token: 0x0400760C RID: 30220
	[JsonProperty("Common")]
	public SkillsDescriptorClass.GClass2225[] Common = Array.Empty<SkillsDescriptorClass.GClass2225>();

	// Token: 0x0400760D RID: 30221
	[JsonProperty("Mastering")]
	public SkillsDescriptorClass.GClass2226[] Mastering = Array.Empty<SkillsDescriptorClass.GClass2226>();

	// Token: 0x02002A41 RID: 10817
	[GAttribute29]
	public class GClass2225
	{
		// Token: 0x0400F055 RID: 61525
		[JsonProperty("Id")]
		public ESkillId Id;

		// Token: 0x0400F056 RID: 61526
		[JsonProperty("Progress")]
		public float Progress;

		// Token: 0x0400F057 RID: 61527
		[JsonProperty("PointsEarnedDuringSession")]
		public float PointsEarnedDuringSession;

		// Token: 0x0400F058 RID: 61528
		[JsonProperty("LastAccess")]
		public int LastAccess;
	}

	// Token: 0x02002A42 RID: 10818
	[GAttribute29]
	public class GClass2226
	{
		// Token: 0x0400F059 RID: 61529
		[JsonProperty("Id")]
		public string Id;

		// Token: 0x0400F05A RID: 61530
		[JsonProperty("Progress")]
		public float Progress;
	}

	// Token: 0x02002A43 RID: 10819
	[CompilerGenerated]
	[Serializable]
	public class Class1418
	{
		// Token: 0x06012961 RID: 76129 RVA: 0x0068B52C File Offset: 0x0068972C
		public SkillsDescriptorClass.GClass2225 method_0(SkillClass skill)
		{
			return new SkillsDescriptorClass.GClass2225
			{
				Id = skill.Id,
				Progress = Mathf.Clamp(skill.Current, 0f, 5100f),
				LastAccess = (int)skill.LastCall.ToUnixTime(),
				PointsEarnedDuringSession = skill.PointsEarned
			};
		}

		// Token: 0x06012962 RID: 76130 RVA: 0x002423BC File Offset: 0x002405BC
		public SkillsDescriptorClass.GClass2226 method_1(KeyValuePair<string, MasterSkillClass> m)
		{
			return new SkillsDescriptorClass.GClass2226
			{
				Id = m.Value.MasteringGroup.Id,
				Progress = m.Value.Current
			};
		}

		// Token: 0x0400F05B RID: 61531
		public static readonly SkillsDescriptorClass.Class1418 class1418_0 = new SkillsDescriptorClass.Class1418();

		// Token: 0x0400F05C RID: 61532
		public static Func<SkillClass, SkillsDescriptorClass.GClass2225> func_0;

		// Token: 0x0400F05D RID: 61533
		public static Func<KeyValuePair<string, MasterSkillClass>, SkillsDescriptorClass.GClass2226> func_1;
	}
}
