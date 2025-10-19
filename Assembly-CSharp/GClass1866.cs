using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000FDE RID: 4062
public class GClass1866<T> : JsonConverter where T : struct, Enum
{
	// Token: 0x06007DBF RID: 32191 RVA: 0x001CBEEF File Offset: 0x001CA0EF
	public GClass1866() : this(true)
	{
	}

	// Token: 0x06007DC0 RID: 32192 RVA: 0x0046DDF4 File Offset: 0x0046BFF4
	public GClass1866(bool caseSensitive = true)
	{
		this.Bool_0 = caseSensitive;
		int count = GClass866<T>.Count;
		this.Dictionary_0 = new Dictionary<string, T>(count);
		this.Dictionary_1 = new Dictionary<T, string>(count);
		int i = 0;
		while (i < count)
		{
			T t = GClass866<T>.Values[i];
			string text = GClass866<T>.Names[i];
			GAttribute24 gattribute = GClass1866<T>.Type_0.GetMember(text).First<MemberInfo>().GetCustomAttributes(typeof(GAttribute24), false).FirstOrDefault<object>() as GAttribute24;
			if (gattribute == null)
			{
				goto IL_83;
			}
			string text2;
			if ((text2 = gattribute.Name) == null)
			{
				goto IL_83;
			}
			IL_85:
			text = text2;
			this.Dictionary_1.Add(t, text);
			if (!this.Bool_0)
			{
				text = text.ToLower();
			}
			this.Dictionary_0.Add(text, t);
			i++;
			continue;
			IL_83:
			text2 = text;
			goto IL_85;
		}
	}

	// Token: 0x06007DC1 RID: 32193 RVA: 0x001CBEF8 File Offset: 0x001CA0F8
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		writer.WriteValue(this.Dictionary_1[(T)((object)value)]);
	}

	// Token: 0x06007DC2 RID: 32194 RVA: 0x0046DEBC File Offset: 0x0046C0BC
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		string text = serializer.Deserialize<string>(reader);
		if (!this.Bool_0)
		{
			text = text.ToLower();
		}
		T t;
		bool flag = GClass866<T>.TryGetValueByName(text, out t);
		if (text == null)
		{
			Debug.LogError(string.Format("Null Enum value at {0}, fallback to {1}.{2}", reader.Path, typeof(T).Name, t));
			return t;
		}
		T t2;
		if (this.Dictionary_0.TryGetValue(text, out t2))
		{
			return t2;
		}
		if (!flag)
		{
			Debug.LogError(string.Format("Incorrect Enum value {0} at {1}, fallback to {2}.{3}", new object[]
			{
				text,
				reader.Path,
				typeof(T).Name,
				t
			}));
		}
		return t;
	}

	// Token: 0x06007DC3 RID: 32195 RVA: 0x001CBF11 File Offset: 0x001CA111
	public override bool CanConvert(Type objectType)
	{
		return objectType == GClass1866<T>.Type_0;
	}

	// Token: 0x04006AB3 RID: 27315
	[NonSerialized]
	public static Type Type_0 = typeof(T);

	// Token: 0x04006AB4 RID: 27316
	[NonSerialized]
	public Dictionary<string, T> Dictionary_0;

	// Token: 0x04006AB5 RID: 27317
	[NonSerialized]
	public Dictionary<T, string> Dictionary_1;

	// Token: 0x04006AB6 RID: 27318
	[NonSerialized]
	public bool Bool_0;
}
