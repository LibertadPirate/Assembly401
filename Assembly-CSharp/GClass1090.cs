using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000A38 RID: 2616
public class GClass1090 : GClass1087
{
	// Token: 0x060054B4 RID: 21684 RVA: 0x001B0A3D File Offset: 0x001AEC3D
	public GClass1090(string textAssetName, [NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders) : base(serializer, fallbackProviders)
	{
		this.String_0 = textAssetName;
	}

	// Token: 0x060054B5 RID: 21685 RVA: 0x003DB2A8 File Offset: 0x003D94A8
	public override Task<JObject> LoadJson()
	{
		GClass1090.Struct200 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<JObject>.Create();
		@struct.gclass1090_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1090.Struct200>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x001B0A4E File Offset: 0x001AEC4E
	public override Task SaveJson(JObject json)
	{
		throw new Exception("JsonResourceSettingsProvider does not support saving");
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x001B0A5A File Offset: 0x001AEC5A
	public override string ToString()
	{
		return "JsonResourceSettingsProvider:" + this.String_0;
	}

	// Token: 0x04004AB8 RID: 19128
	[NonSerialized]
	public string String_0;

	// Token: 0x04004AB9 RID: 19129
	[NonSerialized]
	public TextAsset TextAsset_0;
}
