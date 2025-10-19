using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

// Token: 0x02000A33 RID: 2611
public abstract class GClass1092
{
	// Token: 0x0600549D RID: 21661 RVA: 0x003DAF64 File Offset: 0x003D9164
	public static void ConvertIndexToObject<T>(JObject data, string name, IReadOnlyList<T> variants)
	{
		JProperty jproperty = data.Property(name);
		if (jproperty == null)
		{
			return;
		}
		int index = GClass1092.smethod_0(jproperty.Value.Value<int>(), 0, variants.Count - 1);
		jproperty.Value.Replace(JObject.FromObject(variants[index]));
	}

	// Token: 0x0600549E RID: 21662 RVA: 0x003DAFB4 File Offset: 0x003D91B4
	public static void ConvertIndexToValue<T>(JObject data, string name, IReadOnlyList<T> variants) where T : struct
	{
		JProperty jproperty = data.Property(name);
		if (jproperty == null)
		{
			return;
		}
		int index = GClass1092.smethod_0(jproperty.Value.Value<int>(), 0, variants.Count - 1);
		jproperty.Value.Replace(new JValue(variants[index]));
	}

	// Token: 0x0600549F RID: 21663 RVA: 0x001B0927 File Offset: 0x001AEB27
	public static void SetPropertyValue<T>(JObject data, string name, T newValue) where T : struct
	{
		JProperty jproperty = data.Property(name);
		if (jproperty == null)
		{
			return;
		}
		jproperty.Value.Replace(new JValue(newValue));
	}

	// Token: 0x060054A0 RID: 21664 RVA: 0x003DB004 File Offset: 0x003D9204
	public static void RenameProperty(JObject data, string oldName, string newName)
	{
		JProperty jproperty = data.Property(oldName);
		if (jproperty == null)
		{
			return;
		}
		JToken value = jproperty.Value;
		jproperty.Replace(new JProperty(newName, value));
	}

	// Token: 0x060054A1 RID: 21665 RVA: 0x003DB034 File Offset: 0x003D9234
	public static void MakeIntOffset(JObject data, string name, int offset)
	{
		JProperty jproperty = data.Property(name);
		if (jproperty == null)
		{
			return;
		}
		int num = jproperty.Value.Value<int>();
		jproperty.Value.Replace(new JValue((long)(num + offset)));
	}

	// Token: 0x060054A2 RID: 21666 RVA: 0x001B094A File Offset: 0x001AEB4A
	public static int smethod_0(int value, int min, int max)
	{
		if (value < min)
		{
			value = min;
		}
		else if (value > max)
		{
			value = max;
		}
		return value;
	}
}
