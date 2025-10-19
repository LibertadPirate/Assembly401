using System;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

// Token: 0x02000A36 RID: 2614
public class GClass1088 : GClass1087
{
	// Token: 0x060054AA RID: 21674 RVA: 0x001B09C1 File Offset: 0x001AEBC1
	public GClass1088(JObject json, [NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders) : base(serializer, fallbackProviders)
	{
		this.Jobject_0 = json;
	}

	// Token: 0x060054AB RID: 21675 RVA: 0x001B09D2 File Offset: 0x001AEBD2
	public GClass1088(string json, [NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders) : base(serializer, fallbackProviders)
	{
		this.Jobject_0 = JObject.Parse(json);
	}

	// Token: 0x060054AC RID: 21676 RVA: 0x001B09E8 File Offset: 0x001AEBE8
	public override Task<JObject> LoadJson()
	{
		return Task.FromResult<JObject>(this.Jobject_0);
	}

	// Token: 0x060054AD RID: 21677 RVA: 0x001B09F5 File Offset: 0x001AEBF5
	public override Task SaveJson(JObject json)
	{
		this.Jobject_0 = json;
		return Task.CompletedTask;
	}

	// Token: 0x060054AE RID: 21678 RVA: 0x001B0A03 File Offset: 0x001AEC03
	public override string ToString()
	{
		return string.Format("{0}:\n{1}", "JsonDirectSettingsProvider", this.Jobject_0);
	}

	// Token: 0x04004AB6 RID: 19126
	[NonSerialized]
	public JObject Jobject_0;
}
