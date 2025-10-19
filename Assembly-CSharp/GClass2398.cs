using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using Newtonsoft.Json.Linq;

// Token: 0x0200133F RID: 4927
public abstract class GClass2398
{
	// Token: 0x17001764 RID: 5988
	// (get) Token: 0x06009E20 RID: 40480 RVA: 0x001E10B9 File Offset: 0x001DF2B9
	public static GClass1087.GInterface66 Serializer { get; } = new GClass1094(JsonSerializerSettingsClass.SerializerSettings, new GClass1094.GInterface67[]
	{
		new GClass2398.Class1844(),
		new GClass2398.Class1846(),
		new GClass2398.Class1848(),
		new GClass2398.Class1849()
	});

	// Token: 0x0400808A RID: 32906
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1087.GInterface66 Ginterface66_0;

	// Token: 0x02002CEB RID: 11499
	public class Class1844 : GClass1094.GInterface67
	{
		// Token: 0x0601322E RID: 78382 RVA: 0x00247E50 File Offset: 0x00246050
		public void Upgrade(JObject data)
		{
			GClass2398.Class1844.smethod_0(data);
		}

		// Token: 0x0601322F RID: 78383 RVA: 0x006B5520 File Offset: 0x006B3720
		public static void smethod_0(JObject data)
		{
			JProperty jproperty = data.Property("keyBindings");
			if (jproperty == null)
			{
				return;
			}
			HashSet<EGameKey> hashSet = new HashSet<EGameKey>(ControlSettingsClass.ReservedKeys.Select(new Func<KeyGroup, EGameKey>(GClass2398.Class1844.Class1845.class1845_0.method_0)))
			{
				EGameKey.HighThrow,
				EGameKey.LowThrow
			};
			JArray jarray = (JArray)jproperty.Value;
			for (int i = jarray.Count - 1; i >= 0; i--)
			{
				EGameKey item;
				if (Enum.TryParse<EGameKey>(jarray[i].Value<string>("keyName"), out item) && hashSet.Contains(item))
				{
					jarray[i].Remove();
				}
			}
		}

		// Token: 0x02003A83 RID: 14979
		[CompilerGenerated]
		[Serializable]
		public class Class1845
		{
			// Token: 0x060160E7 RID: 90343 RVA: 0x00269261 File Offset: 0x00267461
			public EGameKey method_0(KeyGroup x)
			{
				return x.keyName;
			}

			// Token: 0x04012B59 RID: 76633
			public static readonly GClass2398.Class1844.Class1845 class1845_0 = new GClass2398.Class1844.Class1845();

			// Token: 0x04012B5A RID: 76634
			public static Func<KeyGroup, EGameKey> func_0;
		}
	}

	// Token: 0x02002CEC RID: 11500
	public class Class1846 : GClass1094.GInterface67
	{
		// Token: 0x06013231 RID: 78385 RVA: 0x00247E60 File Offset: 0x00246060
		public void Upgrade(JObject data)
		{
			GClass2398.Class1846.smethod_0(data);
		}

		// Token: 0x06013232 RID: 78386 RVA: 0x006B55D0 File Offset: 0x006B37D0
		public static void smethod_0(JObject data)
		{
			JProperty jproperty = data.Property("keyBindings");
			if (jproperty == null)
			{
				return;
			}
			HashSet<EGameKey> hashSet = new HashSet<EGameKey>(ControlSettingsClass.ReservedKeys.Select(new Func<KeyGroup, EGameKey>(GClass2398.Class1846.Class1847.class1847_0.method_0)))
			{
				EGameKey.HighThrow,
				EGameKey.LowThrow
			};
			JArray jarray = (JArray)jproperty.Value;
			for (int i = jarray.Count - 1; i >= 0; i--)
			{
				string text = jarray[i].Value<string>("keyName");
				if (text == "Compass")
				{
					jarray[i].Remove();
				}
				EGameKey item;
				if (Enum.TryParse<EGameKey>(text, out item) && hashSet.Contains(item))
				{
					jarray[i].Remove();
				}
			}
		}

		// Token: 0x02003A84 RID: 14980
		[CompilerGenerated]
		[Serializable]
		public class Class1847
		{
			// Token: 0x060160EA RID: 90346 RVA: 0x0026927D File Offset: 0x0026747D
			public EGameKey method_0(KeyGroup x)
			{
				return x.keyName;
			}

			// Token: 0x04012B5B RID: 76635
			public static readonly GClass2398.Class1846.Class1847 class1847_0 = new GClass2398.Class1846.Class1847();

			// Token: 0x04012B5C RID: 76636
			public static Func<KeyGroup, EGameKey> func_0;
		}
	}

	// Token: 0x02002CED RID: 11501
	public class Class1848 : GClass1094.GInterface67
	{
		// Token: 0x06013234 RID: 78388 RVA: 0x00247E70 File Offset: 0x00246070
		public void Upgrade(JObject data)
		{
			GClass2398.Class1848.smethod_0(data);
		}

		// Token: 0x06013235 RID: 78389 RVA: 0x006B5698 File Offset: 0x006B3898
		public static void smethod_0(JObject data)
		{
			foreach (JProperty jproperty in data.Properties().ToList<JProperty>())
			{
				if (jproperty.Name != "Version")
				{
					data.Remove(jproperty.Name);
				}
			}
			data["SystemMessage"] = "Settings/Control/ResetWarning";
		}
	}

	// Token: 0x02002CEE RID: 11502
	public class Class1849 : GClass1094.GInterface67
	{
		// Token: 0x06013237 RID: 78391 RVA: 0x00247E80 File Offset: 0x00246080
		public void Upgrade(JObject data)
		{
			GClass2398.Class1849.smethod_0(data);
		}

		// Token: 0x06013238 RID: 78392 RVA: 0x006B5720 File Offset: 0x006B3920
		public static void smethod_0(JObject data)
		{
			foreach (JProperty jproperty in data.Properties().ToList<JProperty>())
			{
				if (jproperty.Name != "Version")
				{
					data.Remove(jproperty.Name);
				}
			}
			data["SystemMessage"] = "Settings/Control/ResetWarning";
		}
	}
}
