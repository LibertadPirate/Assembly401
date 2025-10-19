using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

// Token: 0x02000FDD RID: 4061
public class GClass1865<T> : JsonConverter
{
	// Token: 0x06007DBB RID: 32187 RVA: 0x0046DD20 File Offset: 0x0046BF20
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		IEnumerable<string> values = value.ToString().Replace(" ", string.Empty).Split(new string[]
		{
			","
		}, StringSplitOptions.RemoveEmptyEntries).Select(new Func<string, string>(GClass1865<T>.Class1150.class1150_0.method_0));
		writer.WriteRawValue("[" + string.Join(",", values) + "]");
	}

	// Token: 0x06007DBC RID: 32188 RVA: 0x0046DD9C File Offset: 0x0046BF9C
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		int num = 0;
		if (reader.TokenType != JsonToken.StartArray)
		{
			return num;
		}
		reader.Read();
		while (reader.TokenType != JsonToken.EndArray)
		{
			num += (int)Enum.Parse(objectType, reader.Value.ToString());
			reader.Read();
		}
		return num;
	}

	// Token: 0x06007DBD RID: 32189 RVA: 0x001CBED5 File Offset: 0x001CA0D5
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(T);
	}

	// Token: 0x0200292F RID: 10543
	[CompilerGenerated]
	[Serializable]
	public class Class1150
	{
		// Token: 0x0601222C RID: 74284 RVA: 0x0023D3C1 File Offset: 0x0023B5C1
		public string method_0(string f)
		{
			return "\"" + f + "\"";
		}

		// Token: 0x0400EC41 RID: 60481
		public static readonly GClass1865<T>.Class1150 class1150_0 = new GClass1865<T>.Class1150();

		// Token: 0x0400EC42 RID: 60482
		public static Func<string, string> func_0;
	}
}
