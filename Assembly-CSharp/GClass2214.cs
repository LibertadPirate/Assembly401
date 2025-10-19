using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x0200119D RID: 4509
[GAttribute29]
public class GClass2214
{
	// Token: 0x06008E1D RID: 36381 RVA: 0x001D7578 File Offset: 0x001D5778
	public GClass2214()
	{
	}

	// Token: 0x06008E1E RID: 36382 RVA: 0x004A3E48 File Offset: 0x004A2048
	public GClass2214(LastPlayerStateClass playerVisual)
	{
		this.Info = GClass3694.ClonePolymorph<GClass1410>(playerVisual.Info);
		GClass2197 customization = playerVisual.Customization;
		Dictionary<EBodyModelPart, MongoID> customization2;
		if (customization == null)
		{
			customization2 = null;
		}
		else
		{
			customization2 = customization.ToDictionary(new Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart>(GClass2214.Class1415.class1415_0.method_0), new Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID>(GClass2214.Class1415.class1415_0.method_1));
		}
		this.Customization = customization2;
		if (playerVisual.Equipment != null)
		{
			this.Equipment = new GClass2211(playerVisual.Equipment);
		}
	}

	// Token: 0x040075D0 RID: 30160
	[JsonProperty("Info")]
	public GClass1410 Info;

	// Token: 0x040075D1 RID: 30161
	[JsonProperty("Customization")]
	[CanBeNull]
	[GAttribute30]
	public Dictionary<EBodyModelPart, MongoID> Customization;

	// Token: 0x040075D2 RID: 30162
	[JsonProperty("Equipment")]
	[CanBeNull]
	[GAttribute30]
	public GClass2211 Equipment;

	// Token: 0x02002A3E RID: 10814
	[CompilerGenerated]
	[Serializable]
	public class Class1415
	{
		// Token: 0x06012952 RID: 76114 RVA: 0x00242328 File Offset: 0x00240528
		public EBodyModelPart method_0(KeyValuePair<EBodyModelPart, MongoID> bodyPert)
		{
			return bodyPert.Key;
		}

		// Token: 0x06012953 RID: 76115 RVA: 0x00242331 File Offset: 0x00240531
		public MongoID method_1(KeyValuePair<EBodyModelPart, MongoID> bodyPart)
		{
			return bodyPart.Value;
		}

		// Token: 0x0400F04B RID: 61515
		public static readonly GClass2214.Class1415 class1415_0 = new GClass2214.Class1415();

		// Token: 0x0400F04C RID: 61516
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, EBodyModelPart> func_0;

		// Token: 0x0400F04D RID: 61517
		public static Func<KeyValuePair<EBodyModelPart, MongoID>, MongoID> func_1;
	}
}
