using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using EFT;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// Token: 0x0200159B RID: 5531
[JsonObject]
[JsonConverter(typeof(GClass2637))]
public class GClass2638<T> : Dictionary<string, T> where T : IConvertible
{
	// Token: 0x0600AEF0 RID: 44784 RVA: 0x0050DC48 File Offset: 0x0050BE48
	[OnDeserialized]
	public void method_0(StreamingContext context)
	{
		if (this.Dictionary_0 == null)
		{
			return;
		}
		foreach (KeyValuePair<string, JToken> keyValuePair in this.Dictionary_0)
		{
			string text;
			JToken jtoken;
			keyValuePair.Deconstruct(out text, out jtoken);
			string key = text;
			JToken jtoken2 = jtoken;
			JObject jobject = jtoken2 as JObject;
			if (jobject == null)
			{
				JValue jvalue = jtoken2 as JValue;
				if (jvalue != null)
				{
					base.Add(key, (T)((object)Convert.ChangeType(jvalue.Value, typeof(T))));
				}
			}
			else
			{
				T value = jobject.Properties().First<JProperty>().Value.ToObject<T>();
				base.Add(key, value);
			}
		}
	}

	// Token: 0x0600AEF1 RID: 44785 RVA: 0x001EC6AF File Offset: 0x001EA8AF
	[JsonConstructor]
	public GClass2638()
	{
	}

	// Token: 0x0600AEF2 RID: 44786 RVA: 0x0050DD0C File Offset: 0x0050BF0C
	public static implicit operator GClass2638<T>(Dictionary<MongoID, T> dict)
	{
		GClass2638<T> gclass = new GClass2638<T>();
		foreach (KeyValuePair<MongoID, T> keyValuePair in dict)
		{
			MongoID mongoID;
			T t;
			keyValuePair.Deconstruct(out mongoID, out t);
			MongoID mongoId = mongoID;
			T value = t;
			gclass.Add(mongoId, value);
		}
		return gclass;
	}

	// Token: 0x0600AEF3 RID: 44787 RVA: 0x0050DD7C File Offset: 0x0050BF7C
	public static implicit operator Dictionary<MongoID, T>(GClass2638<T> dict)
	{
		Dictionary<MongoID, T> dictionary = new Dictionary<MongoID, T>();
		foreach (KeyValuePair<string, T> keyValuePair in dict)
		{
			string text;
			T t;
			keyValuePair.Deconstruct(out text, out t);
			string id = text;
			T value = t;
			dictionary[id] = value;
		}
		return dictionary;
	}

	// Token: 0x04008D9C RID: 36252
	[JsonExtensionData]
	[NonSerialized]
	public Dictionary<string, JToken> Dictionary_0;
}
