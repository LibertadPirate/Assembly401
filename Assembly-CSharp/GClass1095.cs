using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;

// Token: 0x02000A39 RID: 2617
public class GClass1095<T> : GInterface63<T> where T : GClass1081<T>, new()
{
	// Token: 0x17000C45 RID: 3141
	// (get) Token: 0x060054B8 RID: 21688 RVA: 0x001B0A6C File Offset: 0x001AEC6C
	public IReadOnlyList<GClass1080<T>> Presets
	{
		get
		{
			return this.List_0;
		}
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x001B0A74 File Offset: 0x001AEC74
	public GClass1095(string folderPath, [NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders)
	{
		this.String_1 = folderPath;
		this.Ginterface66_0 = serializer;
		this.Gclass1087_0 = fallbackProviders;
	}

	// Token: 0x060054BA RID: 21690 RVA: 0x003DB2EC File Offset: 0x003D94EC
	public Task RefreshPresetList()
	{
		if (!Directory.Exists(this.String_1))
		{
			Directory.CreateDirectory(this.String_1);
			this.List_0 = new List<GClass1080<T>>();
			return Task.CompletedTask;
		}
		this.List_0 = Directory.GetFiles(this.String_1, "*.ini").Select(new Func<string, GClass1080<T>>(this.method_0)).ToList<GClass1080<T>>();
		return Task.CompletedTask;
	}

	// Token: 0x060054BB RID: 21691 RVA: 0x003DB354 File Offset: 0x003D9554
	public Task<GClass1080<T>> CreateNewPreset(string name, T settingsGroup)
	{
		GClass1095<T>.Struct201 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass1080<T>>.Create();
		@struct.gclass1095_0 = this;
		@struct.name = name;
		@struct.settingsGroup = settingsGroup;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1095<T>.Struct201>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060054BC RID: 21692 RVA: 0x001B0A91 File Offset: 0x001AEC91
	public Task RemovePreset(GClass1080<T> preset)
	{
		if (this.List_0.Remove(preset))
		{
			File.Delete(this.method_3(preset.Name));
		}
		return Task.CompletedTask;
	}

	// Token: 0x060054BD RID: 21693 RVA: 0x001B0AB7 File Offset: 0x001AECB7
	public GClass1080<T> method_0(string path)
	{
		return this.method_1(path, this.method_2(path));
	}

	// Token: 0x060054BE RID: 21694 RVA: 0x003DB3A8 File Offset: 0x003D95A8
	public GClass1080<T> method_1(string path, string name)
	{
		GClass1089 provider = new GClass1089(path, this.Ginterface66_0, this.Gclass1087_0);
		return new GClass1080<T>(name, provider);
	}

	// Token: 0x060054BF RID: 21695 RVA: 0x001B0AC7 File Offset: 0x001AECC7
	public string method_2(string path)
	{
		return path.Replace(this.String_1, string.Empty).Replace(".ini", string.Empty);
	}

	// Token: 0x060054C0 RID: 21696 RVA: 0x001B0AE9 File Offset: 0x001AECE9
	public string method_3(string name)
	{
		return Path.Combine(this.String_1, name + ".ini");
	}

	// Token: 0x04004ABA RID: 19130
	[NonSerialized]
	public const string String_0 = ".ini";

	// Token: 0x04004ABB RID: 19131
	[NonSerialized]
	public List<GClass1080<T>> List_0;

	// Token: 0x04004ABC RID: 19132
	[NonSerialized]
	public string String_1;

	// Token: 0x04004ABD RID: 19133
	[NonSerialized]
	public GClass1087[] Gclass1087_0;

	// Token: 0x04004ABE RID: 19134
	[NonSerialized]
	public GClass1087.GInterface66 Ginterface66_0;
}
