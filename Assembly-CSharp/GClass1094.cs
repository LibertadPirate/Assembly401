using System;
using JetBrains.Annotations;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x02000A35 RID: 2613
public class GClass1094 : GClass1087.GInterface66
{
	// Token: 0x060054A6 RID: 21670 RVA: 0x001B0982 File Offset: 0x001AEB82
	public GClass1094([CanBeNull] JsonSerializerSettings serializerSettings, params GClass1094.GInterface67[] versions)
	{
		this.Uint_0 = (uint)versions.Length;
		this.Ginterface67_0 = versions;
		this.Jproperty_0 = new JProperty("Version", this.Uint_0);
		this.JsonSerializer_0 = JsonSerializer.CreateDefault(serializerSettings);
	}

	// Token: 0x060054A7 RID: 21671 RVA: 0x003DB0BC File Offset: 0x003D92BC
	public T Populate<T>(JObject json, T item, out bool needReSave)
	{
		if (json == null)
		{
			needReSave = true;
			return item;
		}
		needReSave = this.method_0(json);
		using (JsonReader jsonReader = json.CreateReader())
		{
			this.JsonSerializer_0.Populate(jsonReader, item);
		}
		return item;
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x003DB110 File Offset: 0x003D9310
	public JObject PrepareToSave<T>(T item)
	{
		JObject jobject = JObject.FromObject(item);
		if (this.Uint_0 > 0U)
		{
			JToken first = jobject.First;
			if (first != null)
			{
				first.AddBeforeSelf(this.Jproperty_0);
			}
		}
		return jobject;
	}

	// Token: 0x060054A9 RID: 21673 RVA: 0x003DB14C File Offset: 0x003D934C
	public bool method_0([NotNull] JObject json)
	{
		JToken jtoken = json["Version"];
		int num = (jtoken != null) ? jtoken.Value<int>() : 0;
		if ((long)num > (long)((ulong)this.Uint_0))
		{
			throw new Exception(string.Format("Version {0} of Settings JSON is more than {1}", num, "_currentVersion"));
		}
		if ((long)num == (long)((ulong)this.Uint_0))
		{
			return false;
		}
		while ((long)num < (long)((ulong)this.Uint_0))
		{
			this.Ginterface67_0[num++].Upgrade(json);
		}
		return true;
	}

	// Token: 0x04004AB1 RID: 19121
	public const string VERSION_KEY = "Version";

	// Token: 0x04004AB2 RID: 19122
	[NonSerialized]
	public uint Uint_0;

	// Token: 0x04004AB3 RID: 19123
	[NonSerialized]
	public GClass1094.GInterface67[] Ginterface67_0;

	// Token: 0x04004AB4 RID: 19124
	[NonSerialized]
	public JProperty Jproperty_0;

	// Token: 0x04004AB5 RID: 19125
	[NonSerialized]
	public JsonSerializer JsonSerializer_0;

	// Token: 0x0200267B RID: 9851
	public interface GInterface67
	{
		// Token: 0x060119BC RID: 72124
		void Upgrade(JObject data);
	}
}
