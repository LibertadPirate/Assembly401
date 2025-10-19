using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x0200211D RID: 8477
public class GClass4014
{
	// Token: 0x17002BE1 RID: 11233
	// (get) Token: 0x0601092F RID: 67887 RVA: 0x0022C649 File Offset: 0x0022A849
	public static GClass4014 Instance
	{
		get
		{
			return GClass4014.Lazy_0.Value;
		}
	}

	// Token: 0x06010930 RID: 67888 RVA: 0x0022C655 File Offset: 0x0022A855
	public IReadOnlyCollection<RawQuestClass> GetAllProfileQuestTemplates(string profileId)
	{
		return this.method_0<RawQuestClass, GClass4056>(this.GlobalQuestTemplates, this.Dictionary_0, profileId);
	}

	// Token: 0x06010931 RID: 67889 RVA: 0x0022C66A File Offset: 0x0022A86A
	public IReadOnlyCollection<RawQuestClass> GetAllQuestTemplates()
	{
		return this.method_0<RawQuestClass, GClass4056>(this.GlobalQuestTemplates, this.Dictionary_0, "");
	}

	// Token: 0x06010932 RID: 67890 RVA: 0x0022C683 File Offset: 0x0022A883
	public IReadOnlyCollection<GClass4061> GetAllAchievementTemplates()
	{
		return this.method_0<GClass4061, GClass4057>(this.GlobalAchievementTemplates, null, "");
	}

	// Token: 0x06010933 RID: 67891 RVA: 0x00632710 File Offset: 0x00630910
	public IReadOnlyCollection<T> method_0<T, U>(IReadOnlyCollection<T> templatesCollection, Dictionary<string, U> profileTemplatesDict = null, string profileId = "") where T : class where U : GClass4055<T>
	{
		IReadOnlyCollection<T> readOnlyCollection = templatesCollection;
		if (profileTemplatesDict == null)
		{
			return readOnlyCollection;
		}
		if (profileId.IsNullOrEmpty())
		{
			foreach (U u in profileTemplatesDict.Values)
			{
				readOnlyCollection = readOnlyCollection.Concat(u).ToArray<T>();
			}
			return readOnlyCollection;
		}
		U u2;
		if (profileTemplatesDict.TryGetValue(profileId, out u2))
		{
			readOnlyCollection = readOnlyCollection.Concat(u2).ToArray<T>();
		}
		return readOnlyCollection;
	}

	// Token: 0x06010934 RID: 67892 RVA: 0x0022C697 File Offset: 0x0022A897
	public void AddGlobalQuestTemplates(IEnumerable<RawQuestClass> globalTemplates)
	{
		this.GlobalQuestTemplates.AddRange(globalTemplates);
	}

	// Token: 0x06010935 RID: 67893 RVA: 0x0022C6A5 File Offset: 0x0022A8A5
	public void AddGlobalAchievementTemplates(IEnumerable<GClass4061> globalTemplates)
	{
		this.GlobalAchievementTemplates.AddRange(globalTemplates);
	}

	// Token: 0x06010936 RID: 67894 RVA: 0x0022C6B3 File Offset: 0x0022A8B3
	public void RemoveProfileQuestTemplate(string profileId, RawQuestClass template)
	{
		this.Dictionary_0[profileId].Remove(template);
	}

	// Token: 0x06010937 RID: 67895 RVA: 0x0022C6C7 File Offset: 0x0022A8C7
	public void AddProfileQuestTemplates(string profileId, IEnumerable<RawQuestClass> profileTemplates)
	{
		this.method_1<RawQuestClass, GClass4056>(profileId, this.Dictionary_0).AddRange(profileTemplates);
	}

	// Token: 0x06010938 RID: 67896 RVA: 0x0022C6DC File Offset: 0x0022A8DC
	public bool AddProfileQuestTemplate(string profileId, RawQuestClass profileTemplate)
	{
		return this.method_1<RawQuestClass, GClass4056>(profileId, this.Dictionary_0).Add(profileTemplate);
	}

	// Token: 0x06010939 RID: 67897 RVA: 0x006327A0 File Offset: 0x006309A0
	public U method_1<T, U>(string profileId, IDictionary<string, U> conditionalTemplatesCollection) where T : class where U : GClass4055<T>, new()
	{
		U u;
		if (conditionalTemplatesCollection.TryGetValue(profileId, out u))
		{
			return u;
		}
		u = Activator.CreateInstance<U>();
		conditionalTemplatesCollection[profileId] = u;
		return u;
	}

	// Token: 0x0601093A RID: 67898 RVA: 0x006327CC File Offset: 0x006309CC
	public void SetChangeRequirements(Dictionary<string, GStruct459> requirements)
	{
		foreach (KeyValuePair<string, GStruct459> keyValuePair in requirements)
		{
			string text;
			GStruct459 gstruct;
			keyValuePair.Deconstruct(out text, out gstruct);
			string key = text;
			GStruct459 value = gstruct;
			this.Dictionary_1[key] = value;
		}
	}

	// Token: 0x0601093B RID: 67899 RVA: 0x0022C6F1 File Offset: 0x0022A8F1
	public GStruct459 GetChangeRequirements(string templateId)
	{
		return this.Dictionary_1[templateId];
	}

	// Token: 0x0601093C RID: 67900 RVA: 0x0022C6FF File Offset: 0x0022A8FF
	public void SetFreeChanges(string templateId, int current, int max)
	{
		this.Dictionary_2[templateId] = new GClass4014.GStruct457(current, max);
	}

	// Token: 0x0601093D RID: 67901 RVA: 0x0022C714 File Offset: 0x0022A914
	public bool TryGetFreeChanges(string templateId, out GClass4014.GStruct457 value)
	{
		return !this.Dictionary_2.TryGetValue(templateId, out value) && value.CurrentValue > 0;
	}

	// Token: 0x0601093E RID: 67902 RVA: 0x0022C730 File Offset: 0x0022A930
	public void Clear()
	{
		this.Dictionary_0.Clear();
		this.Dictionary_1.Clear();
	}

	// Token: 0x0400CBCF RID: 52175
	[NonSerialized]
	public static Lazy<GClass4014> Lazy_0 = new Lazy<GClass4014>();

	// Token: 0x0400CBD0 RID: 52176
	public readonly GClass4056 GlobalQuestTemplates = new GClass4056();

	// Token: 0x0400CBD1 RID: 52177
	public readonly GClass4057 GlobalAchievementTemplates = new GClass4057();

	// Token: 0x0400CBD2 RID: 52178
	[NonSerialized]
	public Dictionary<string, GClass4056> Dictionary_0 = new Dictionary<string, GClass4056>();

	// Token: 0x0400CBD3 RID: 52179
	[NonSerialized]
	public Dictionary<string, GStruct459> Dictionary_1 = new Dictionary<string, GStruct459>();

	// Token: 0x0400CBD4 RID: 52180
	[NonSerialized]
	public Dictionary<string, GClass4014.GStruct457> Dictionary_2 = new Dictionary<string, GClass4014.GStruct457>();

	// Token: 0x02003888 RID: 14472
	public struct GStruct457
	{
		// Token: 0x0601584A RID: 88138 RVA: 0x002621E3 File Offset: 0x002603E3
		public GStruct457(int currentValue, int maxValue)
		{
			this.CurrentValue = currentValue;
			this.MaxValue = maxValue;
		}

		// Token: 0x04012470 RID: 74864
		public int CurrentValue;

		// Token: 0x04012471 RID: 74865
		public int MaxValue;
	}
}
