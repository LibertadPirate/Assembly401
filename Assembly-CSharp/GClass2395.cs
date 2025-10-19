using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Settings.Graphics;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02001337 RID: 4919
public abstract class GClass2395
{
	// Token: 0x1700175F RID: 5983
	// (get) Token: 0x06009DEB RID: 40427 RVA: 0x001E0EE2 File Offset: 0x001DF0E2
	public static GClass1087.GInterface66 Serializer { get; }

	// Token: 0x06009DEC RID: 40428 RVA: 0x004DB3F4 File Offset: 0x004D95F4
	static GClass2395()
	{
		GClass1094.GInterface67[] versions = new GClass1094.GInterface67[]
		{
			new GClass2395.Class1838(),
			new GClass2395.Class1839(),
			new GClass2395.Class1840(),
			new GClass2395.Class1836(),
			new GClass2395.Class1837()
		};
		GClass2395.Serializer = new GClass1094(JsonSerializerSettingsClass.SerializerSettings, versions);
	}

	// Token: 0x0400803B RID: 32827
	[CompilerGenerated]
	[NonSerialized]
	public static GClass1087.GInterface66 Ginterface66_0;

	// Token: 0x0400803C RID: 32828
	[NonSerialized]
	public const string String_0 = "Stored";

	// Token: 0x02002CDB RID: 11483
	public class Class1836 : GClass1094.GInterface67
	{
		// Token: 0x0601320E RID: 78350 RVA: 0x00247CF4 File Offset: 0x00245EF4
		public void Upgrade(JObject data)
		{
			Debug.Log(data.ToPrettyJson(Array.Empty<JsonConverter>()));
			GClass2395.Class1836.smethod_0(data);
		}

		// Token: 0x0601320F RID: 78351 RVA: 0x006B5128 File Offset: 0x006B3328
		public static void smethod_0(JObject data)
		{
			foreach (JProperty jproperty in data.Properties().ToList<JProperty>())
			{
				if (jproperty.Name != "Version")
				{
					data.Remove(jproperty.Name);
				}
			}
			data["SystemMessage"] = "Settings/Graphics/ResetWarning";
		}
	}

	// Token: 0x02002CDC RID: 11484
	public class Class1837 : GClass1094.GInterface67
	{
		// Token: 0x06013211 RID: 78353 RVA: 0x00247D14 File Offset: 0x00245F14
		public void Upgrade(JObject data)
		{
			data.ToPrettyJson(Array.Empty<JsonConverter>());
			GClass2395.Class1837.smethod_0(data);
		}

		// Token: 0x06013212 RID: 78354 RVA: 0x006B51B0 File Offset: 0x006B33B0
		public static void smethod_0(JObject data)
		{
			JProperty jproperty = data.Property("SSR");
			if (jproperty == null)
			{
				return;
			}
			if (jproperty.Value.Value<string>() == "Off")
			{
				return;
			}
			jproperty.Value = "Low";
		}
	}

	// Token: 0x02002CDD RID: 11485
	public class Class1838 : GClass1094.GInterface67
	{
		// Token: 0x06013214 RID: 78356 RVA: 0x006B51F8 File Offset: 0x006B33F8
		public void Upgrade(JObject data)
		{
			GClass2395.Class1838.smethod_0(data);
			GClass2395.Class1838.smethod_1(data);
			GClass1092.ConvertIndexToObject<AspectRatio>(data, "AspectRatio", Class1824.AspectRatio_0);
			GClass1092.ConvertIndexToValue<float>(data, "OverallVisibility", this.Float_0);
			GClass1092.ConvertIndexToValue<float>(data, "ShadowVisibility", this.Float_1);
			GClass1092.ConvertIndexToValue<float>(data, "Sharpen", this.Float_3);
			GClass1092.ConvertIndexToValue<float>(data, "ObjectLodQuality", this.Float_2);
			GClass1092.RenameProperty(data, "ObjectLodQuality", "LodBias");
		}

		// Token: 0x06013215 RID: 78357 RVA: 0x006B5278 File Offset: 0x006B3478
		public static void smethod_0(JObject data)
		{
			JProperty jproperty = data.Property("TextureQuality");
			if (jproperty == null || jproperty.Value.Value<int>() <= 2)
			{
				return;
			}
			jproperty.Value = new JValue(2L);
			JProperty jproperty2 = new JProperty("MipStreaming", true);
			JProperty jproperty3 = data.Property("MipStreaming");
			if (jproperty3 != null)
			{
				jproperty3.Replace(jproperty2);
				return;
			}
			data.Add(jproperty2);
		}

		// Token: 0x06013216 RID: 78358 RVA: 0x006B52E8 File Offset: 0x006B34E8
		public static void smethod_1(JObject data)
		{
			JProperty jproperty = data.Property("GraphicsQuality");
			if (jproperty == null)
			{
				return;
			}
			JProperty jproperty2 = data.Property("CustomGraphicsQuality");
			if (jproperty2 != null && jproperty2.Value.Value<bool>())
			{
				jproperty.Value.Replace(JValue.CreateNull());
				return;
			}
			GClass1092.MakeIntOffset(data, "GraphicsQuality", -1);
		}

		// Token: 0x0400FBF2 RID: 64498
		[NonSerialized]
		public float[] Float_0 = new float[]
		{
			400f,
			1000f,
			1500f,
			2000f,
			2500f,
			3000f
		};

		// Token: 0x0400FBF3 RID: 64499
		[NonSerialized]
		public float[] Float_1 = new float[]
		{
			40f,
			45f,
			50f,
			55f,
			60f,
			65f,
			70f,
			75f,
			80f,
			85f,
			90f,
			95f,
			100f,
			105f,
			110f,
			115f,
			120f,
			125f,
			130f,
			135f,
			140f,
			145f,
			150f,
			155f,
			160f,
			165f,
			170f,
			175f,
			180f,
			185f,
			190f,
			195f,
			200f
		};

		// Token: 0x0400FBF4 RID: 64500
		[NonSerialized]
		public float[] Float_2 = new float[]
		{
			2f,
			2.5f,
			3f,
			3.5f,
			4f
		};

		// Token: 0x0400FBF5 RID: 64501
		[NonSerialized]
		public float[] Float_3 = new float[]
		{
			0f,
			0.1f,
			0.2f,
			0.3f,
			0.4f,
			0.5f,
			0.6f,
			0.7f,
			0.8f,
			0.9f,
			1f,
			1.1f,
			1.2f,
			1.3f,
			1.4f,
			1.5f,
			1.6f,
			1.7f,
			1.8f,
			1.9f,
			2f,
			2.1f,
			2.2f,
			2.3f,
			2.4f,
			2.5f,
			2.6f,
			2.7f,
			2.8f,
			2.9f,
			3f
		};
	}

	// Token: 0x02002CDE RID: 11486
	public class Class1839 : GClass1094.GInterface67
	{
		// Token: 0x06013218 RID: 78360 RVA: 0x00247D30 File Offset: 0x00245F30
		public void Upgrade(JObject data)
		{
			GClass2395.Class1839.smethod_0(data);
		}

		// Token: 0x06013219 RID: 78361 RVA: 0x006B53B4 File Offset: 0x006B35B4
		public static void smethod_0(JObject data)
		{
			if (data.Property("DisplaySettings") != null)
			{
				return;
			}
			GStruct293 gstruct = Class1826.smethod_17();
			JToken value;
			if (data.TryGetValue("Display", out value))
			{
				gstruct.Display = value.Value<byte>();
			}
			JToken value2;
			if (data.TryGetValue("FullscreenMode", out value2))
			{
				gstruct.FullScreenMode = value2.Value<int>().ToFullScreenMode();
			}
			JToken jtoken;
			if (data.TryGetValue("Resolution", out jtoken))
			{
				gstruct.Resolution = JsonConvert.DeserializeObject<EftResolution>(jtoken.ToString());
			}
			JToken jtoken2;
			if (data.TryGetValue("AspectRatio", out jtoken2))
			{
				gstruct.AspectRatio = JsonConvert.DeserializeObject<AspectRatio>(jtoken2.ToString());
			}
			data.Add("DisplaySettings", JObject.FromObject(gstruct));
		}
	}

	// Token: 0x02002CDF RID: 11487
	public class Class1840 : GClass1094.GInterface67
	{
		// Token: 0x0601321B RID: 78363 RVA: 0x00247D40 File Offset: 0x00245F40
		public void Upgrade(JObject data)
		{
			Debug.Log(data.ToPrettyJson(Array.Empty<JsonConverter>()));
			GClass2395.Class1840.smethod_0(data);
		}

		// Token: 0x0601321C RID: 78364 RVA: 0x00247D58 File Offset: 0x00245F58
		public static void smethod_0(JObject data)
		{
			if (data.Property("Stored") != null)
			{
				data.Remove("Stored");
			}
		}
	}
}
