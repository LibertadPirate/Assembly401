using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x0200133C RID: 4924
public abstract class GClass2397
{
	// Token: 0x17001761 RID: 5985
	// (get) Token: 0x06009E03 RID: 40451 RVA: 0x001E0FD8 File Offset: 0x001DF1D8
	public static GClass1087.GInterface66 Serializer { get; } = new GClass1094(JsonSerializerSettingsClass.SerializerSettings, new GClass1094.GInterface67[]
	{
		new GClass2397.Class1842()
	});

	// Token: 0x04008078 RID: 32888
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1087.GInterface66 Ginterface66_0;

	// Token: 0x02002CE9 RID: 11497
	public class Class1842 : GClass1094.GInterface67
	{
		// Token: 0x06013223 RID: 78371 RVA: 0x006B546C File Offset: 0x006B366C
		public void Upgrade(JObject data)
		{
			GClass1092.RenameProperty(data, "RagfairLinesCountIndex", "RagfairLinesCount");
			GClass1092.ConvertIndexToValue<int>(data, "RagfairLinesCount", new int[]
			{
				15,
				30,
				50,
				100
			});
			GClass1092.RenameProperty(data, "Fov", "FieldOfView");
			GClass1092.ConvertIndexToValue<int>(data, "FieldOfView", Enumerable.Range(50, 75).ToArray<int>());
			GClass1092.RenameProperty(data, "Headbobbing", "HeadBobbing");
			GClass1092.ConvertIndexToValue<double>(data, "HeadBobbing", new double[]
			{
				0.2,
				0.3,
				0.4,
				0.5,
				0.6,
				0.7,
				0.8,
				0.9,
				1.0
			});
			GClass1092.RenameProperty(data, "ClearRAM", "AutoEmptyWorkingSet");
			if (!GClass2397.Class1842.Boolean_0)
			{
				GClass1092.SetPropertyValue<EEnvironmentUIType>(data, "EnvironmentUiType", EEnvironmentUIType.LaboratoryEnvironmentUiType);
			}
		}

		// Token: 0x17003087 RID: 12423
		// (get) Token: 0x06013224 RID: 78372 RVA: 0x00247DB8 File Offset: 0x00245FB8
		public static bool Boolean_0
		{
			get
			{
				return PlayerPrefHelperClass.GetBool(string.Format("{0}forceLabBackground1", Application.dataPath.GetHashCode()), false);
			}
		}
	}
}
