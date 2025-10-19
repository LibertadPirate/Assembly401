using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

// Token: 0x02000A37 RID: 2615
public class GClass1089 : GClass1087
{
	// Token: 0x060054AF RID: 21679 RVA: 0x001B0A1A File Offset: 0x001AEC1A
	public GClass1089(string path, [NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders) : base(serializer, fallbackProviders)
	{
		this.String_0 = path;
	}

	// Token: 0x060054B0 RID: 21680 RVA: 0x003DB1C4 File Offset: 0x003D93C4
	public override Task<JObject> LoadJson()
	{
		GClass1089.Struct198 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<JObject>.Create();
		@struct.gclass1089_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1089.Struct198>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060054B1 RID: 21681 RVA: 0x003DB208 File Offset: 0x003D9408
	public override Task SaveJson(JObject json)
	{
		GClass1089.Struct199 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1089_0 = this;
		@struct.json = json;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1089.Struct199>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060054B2 RID: 21682 RVA: 0x003DB254 File Offset: 0x003D9454
	public void MakeCopy(string postfix)
	{
		if (!string.IsNullOrEmpty(this.String_0) && File.Exists(this.String_0))
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(this.String_0);
			File.Copy(this.String_0, this.String_0.Replace(fileNameWithoutExtension, fileNameWithoutExtension + postfix), true);
			return;
		}
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x001B0A2B File Offset: 0x001AEC2B
	public override string ToString()
	{
		return "JsonFileSettingsProvider:" + this.String_0;
	}

	// Token: 0x04004AB7 RID: 19127
	[NonSerialized]
	public string String_0;
}
