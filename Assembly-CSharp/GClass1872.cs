using System;
using System.Collections.Generic;
using Newtonsoft.Json;

// Token: 0x02000FE0 RID: 4064
public class GClass1872<T, U, V> : JsonConverter where T : GClass1867<U, V>, new()
{
	// Token: 0x06007DCA RID: 32202 RVA: 0x001CBF7F File Offset: 0x001CA17F
	public void method_0()
	{
		if (GClass1872<T, U, V>.List_0 == null)
		{
			GClass1872<T, U, V>.List_0 = new List<GClass1872<T, U, V>>();
		}
		GClass1872<T, U, V>.List_0.Add(this);
	}

	// Token: 0x06007DCB RID: 32203 RVA: 0x001CBF9D File Offset: 0x001CA19D
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		this.method_0();
		return ((T)((object)serializer.Deserialize(reader, typeof(T)))).Deserialize(reader, objectType, serializer);
	}

	// Token: 0x06007DCC RID: 32204 RVA: 0x0046DF7C File Offset: 0x0046C17C
	public override bool CanConvert(Type objectType)
	{
		Type typeFromHandle = typeof(U);
		if (!typeFromHandle.IsInterface)
		{
			return typeFromHandle == objectType || objectType.IsSubclassOf(typeFromHandle);
		}
		return typeFromHandle.IsAssignableFrom(objectType);
	}

	// Token: 0x06007DCD RID: 32205 RVA: 0x001CBFCF File Offset: 0x001CA1CF
	public bool method_1()
	{
		int result;
		if (GClass1872<T, U, V>.List_0 != null)
		{
			if ((result = (GClass1872<T, U, V>.List_0.Contains(this) ? 1 : 0)) != 0)
			{
				GClass1872<T, U, V>.List_0.Remove(this);
			}
		}
		else
		{
			result = 0;
		}
		return result != 0;
	}

	// Token: 0x1700129E RID: 4766
	// (get) Token: 0x06007DCE RID: 32206 RVA: 0x001CBFF5 File Offset: 0x001CA1F5
	[JsonIgnore]
	public override bool CanWrite
	{
		get
		{
			return !this.method_1();
		}
	}

	// Token: 0x1700129F RID: 4767
	// (get) Token: 0x06007DCF RID: 32207 RVA: 0x001CC000 File Offset: 0x001CA200
	[JsonIgnore]
	public override bool CanRead
	{
		get
		{
			return !this.method_1();
		}
	}

	// Token: 0x06007DD0 RID: 32208 RVA: 0x001CC00B File Offset: 0x001CA20B
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		serializer.ReferenceLoopHandling = ReferenceLoopHandling.Serialize;
		this.method_0();
		Activator.CreateInstance<T>().Serialize(writer, value, serializer);
	}

	// Token: 0x04006AB9 RID: 27321
	[ThreadStatic]
	[NonSerialized]
	public static List<GClass1872<T, U, V>> List_0;
}
