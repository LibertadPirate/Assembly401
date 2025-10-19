using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Newtonsoft.Json.Linq;

// Token: 0x02000A31 RID: 2609
public abstract class GClass1087 : GInterface64
{
	// Token: 0x06005494 RID: 21652 RVA: 0x001B08E3 File Offset: 0x001AEAE3
	public GClass1087([NotNull] GClass1087.GInterface66 serializer, params GClass1087[] fallbackProviders)
	{
		this.Ginterface66_0 = serializer;
		this.Gclass1087_0 = fallbackProviders;
	}

	// Token: 0x06005495 RID: 21653 RVA: 0x003DAE4C File Offset: 0x003D904C
	public Task<T> Load<T>(T settingsGroup) where T : GClass1081<T>
	{
		GClass1087.Struct196<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.gclass1087_0 = this;
		@struct.settingsGroup = settingsGroup;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1087.Struct196<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005496 RID: 21654 RVA: 0x003DAE98 File Offset: 0x003D9098
	public Task Save<T>(T settingsGroup) where T : GClass1081<T>
	{
		GClass1087.Struct197<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass1087_0 = this;
		@struct.settingsGroup = settingsGroup;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1087.Struct197<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06005497 RID: 21655
	public abstract Task<JObject> LoadJson();

	// Token: 0x06005498 RID: 21656
	public abstract Task SaveJson([NotNull] JObject json);

	// Token: 0x06005499 RID: 21657 RVA: 0x003DAEE4 File Offset: 0x003D90E4
	public Task<JObject> method_0()
	{
		GClass1087.Struct195 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<JObject>.Create();
		@struct.gclass1087_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1087.Struct195>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04004AAE RID: 19118
	[NonSerialized]
	public GClass1087.GInterface66 Ginterface66_0;

	// Token: 0x04004AAF RID: 19119
	[NonSerialized]
	public GClass1087[] Gclass1087_0;

	// Token: 0x02002677 RID: 9847
	public interface GInterface66
	{
		// Token: 0x060119B4 RID: 72116
		[NotNull]
		T Populate<T>([CanBeNull] JObject json, [NotNull] T item, out bool needReSave);

		// Token: 0x060119B5 RID: 72117
		[NotNull]
		JObject PrepareToSave<T>([NotNull] T item);
	}
}
