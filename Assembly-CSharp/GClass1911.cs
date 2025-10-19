using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001028 RID: 4136
public abstract class GClass1911
{
	// Token: 0x06008015 RID: 32789 RVA: 0x00476D70 File Offset: 0x00474F70
	public static GClass1911.Class1188 smethod_0(Type type)
	{
		Dictionary<Type, GClass1911.Class1188> dictionary_ = GClass1911.Dictionary_0;
		GClass1911.Class1188 @class;
		lock (dictionary_)
		{
			if (!GClass1911.Dictionary_0.TryGetValue(type, out @class))
			{
				@class = new GClass1911.Class1188(type);
				GClass1911.Dictionary_0.Add(type, @class);
			}
		}
		return @class;
	}

	// Token: 0x06008016 RID: 32790 RVA: 0x00476DCC File Offset: 0x00474FCC
	static GClass1911()
	{
		foreach (Type type in Assembly.GetAssembly(typeof(Item)).GetTypes().Where(new Func<Type, bool>(GClass1911.Class1190.class1190_0.method_0)))
		{
			GClass1911.smethod_0(type);
		}
	}

	// Token: 0x06008017 RID: 32791 RVA: 0x00476E48 File Offset: 0x00475048
	public static Item CreateItem(Item item, GClass846 properties)
	{
		Item result;
		try
		{
			foreach (KeyValuePair<string, GClass846> keyValuePair in properties.JToken.ToObject<Dictionary<string, GClass846>>())
			{
				string text;
				GClass846 gclass;
				keyValuePair.Deconstruct(out text, out gclass);
				string text2 = text;
				GClass846 gclass2 = gclass;
				GClass1911.Class1188 @class = GClass1911.smethod_0(item.GetType());
				GClass1911.Class1184 member = @class.GetMember(text2);
				if (member == null)
				{
					Debug.LogWarning("No such field or property " + text2 + " in " + @class.Name);
				}
				else if (member.ComponentAtrributes.Length != 0)
				{
					object value = member.GetValue(item);
					if (value == null)
					{
						Debug.LogWarning(string.Format("Component {0} has probably been removed from {1} ({2}), but still exists in item {3}", new object[]
						{
							text2,
							item.TemplateId,
							@class.Name,
							item.Id
						}));
					}
					else
					{
						gclass2.ParseJsonTo(member.MemberType, value, Array.Empty<JsonConverter>());
					}
				}
				else
				{
					member.SetValue(item, gclass2.JToken.ToObject(member.MemberType));
				}
			}
			result = item;
		}
		catch (Exception ex)
		{
			string str = "Error while parsing item upd for ";
			string str2 = (item != null) ? item.ToString() : null;
			string str3 = ":\n";
			Exception ex2 = ex;
			Debug.LogError(str + str2 + str3 + ((ex2 != null) ? ex2.ToString() : null));
			result = item;
		}
		return result;
	}

	// Token: 0x06008018 RID: 32792 RVA: 0x00476FD4 File Offset: 0x004751D4
	public static Dictionary<string, object> GetItemProperties(Item item)
	{
		Dictionary<string, object> dictionary = GClass1911.smethod_1<Item>(item);
		using (List<IItemComponent>.Enumerator enumerator = item.Components.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1911.Class1192 @class = new GClass1911.Class1192();
				@class.component = enumerator.Current;
				if (@class.component.Serialized)
				{
					Dictionary<string, object> dictionary2 = GClass1911.smethod_1<IItemComponent>(@class.component);
					GClass1911.Class1188 class2 = GClass1911.smethod_0(item.GetType());
					GClass1911.Class1187 class3 = class2.Properties.FirstOrDefault(new Func<GClass1911.Class1187, bool>(@class.method_0));
					GClass1911.Class1186 class4 = null;
					if (class3 == null)
					{
						class4 = class2.Fields.FirstOrDefault(new Func<GClass1911.Class1186, bool>(@class.method_1));
					}
					if (class3 != null || class4 != null)
					{
						string key;
						if (class3 != null)
						{
							JsonPropertyAttribute jsonPropertyAttribute = class3.JsonPropertyAttribute;
							if (jsonPropertyAttribute == null)
							{
								goto IL_B2;
							}
							string text;
							if ((text = jsonPropertyAttribute.PropertyName) == null)
							{
								goto IL_B2;
							}
							IL_BA:
							key = text;
							goto IL_DE;
							IL_B2:
							text = class3.Name;
							goto IL_BA;
						}
						JsonPropertyAttribute jsonPropertyAttribute2 = class4.JsonPropertyAttribute;
						if (jsonPropertyAttribute2 == null)
						{
							goto IL_D4;
						}
						string text2;
						if ((text2 = jsonPropertyAttribute2.PropertyName) == null)
						{
							goto IL_D4;
						}
						IL_DC:
						key = text2;
						goto IL_DE;
						IL_D4:
						text2 = class4.Name;
						goto IL_DC;
						IL_DE:
						if (dictionary2.Count > 0)
						{
							dictionary[key] = dictionary2;
						}
					}
				}
			}
		}
		return dictionary;
	}

	// Token: 0x06008019 RID: 32793 RVA: 0x00477100 File Offset: 0x00475300
	public static Dictionary<string, object> smethod_1<T>(T obj)
	{
		Dictionary<string, object> result = new Dictionary<string, object>();
		GClass1911.Class1188 @class = GClass1911.smethod_0(obj.GetType());
		GClass1911.Class1186[] fields = @class.Fields;
		GClass1911.Class1187[] properties = @class.Properties;
		GClass1911.smethod_2<GClass1911.Class1186, FieldInfo, T>(obj, fields, result, new Func<T, GClass1911.Class1186, object>(GClass1911.Class1191<T>.class1191_0.method_0));
		GClass1911.smethod_2<GClass1911.Class1187, PropertyInfo, T>(obj, properties, result, new Func<T, GClass1911.Class1187, object>(GClass1911.Class1191<T>.class1191_0.method_1));
		return result;
	}

	// Token: 0x0600801A RID: 32794 RVA: 0x00477184 File Offset: 0x00475384
	public static void smethod_2<T, U, V>(V item, T[] members, IDictionary<string, object> result, Func<V, T, object> getValue) where T : GClass1911.Class1185<U> where U : MemberInfo
	{
		foreach (T t in members)
		{
			if (t.DiffableAttribute != null)
			{
				DefaultValueAttribute defaultValueAttribute = t.DefaultValueAttribute;
				object obj = getValue(item, t);
				if (defaultValueAttribute == null || !obj.Equals(defaultValueAttribute.Value))
				{
					result[t.Name] = obj;
				}
			}
		}
	}

	// Token: 0x0600801B RID: 32795 RVA: 0x004771F4 File Offset: 0x004753F4
	[CanBeNull]
	public static T CreateItemLocation<T>([CanBeNull] GClass846 locationData)
	{
		if (locationData != null)
		{
			return locationData.ParseJsonTo(Array.Empty<JsonConverter>());
		}
		return default(T);
	}

	// Token: 0x0600801C RID: 32796 RVA: 0x001CD496 File Offset: 0x001CB696
	public static GClass846 SaveItemLocation(LocationInGrid itemLocation)
	{
		return itemLocation.ToUnparsedData(Array.Empty<JsonConverter>());
	}

	// Token: 0x0600801D RID: 32797 RVA: 0x001CD4A3 File Offset: 0x001CB6A3
	public static GClass846 SaveItemLocation(int stackSlotPosition)
	{
		return stackSlotPosition.ToUnparsedData(Array.Empty<JsonConverter>());
	}

	// Token: 0x04006C42 RID: 27714
	[NonSerialized]
	public static Dictionary<Type, GClass1911.Class1188> Dictionary_0 = new Dictionary<Type, GClass1911.Class1188>();

	// Token: 0x02002969 RID: 10601
	public abstract class Class1184
	{
		// Token: 0x17002F44 RID: 12100
		// (get) Token: 0x060122AF RID: 74415
		public abstract Type MemberType { get; }

		// Token: 0x060122B0 RID: 74416 RVA: 0x0067EE68 File Offset: 0x0067D068
		public Class1184(MemberInfo memberInfo)
		{
			this.MemberInfo = memberInfo;
			this.Name = memberInfo.Name;
			this.JsonPropertyAttribute = (memberInfo.GetCustomAttributes(typeof(JsonPropertyAttribute), true).FirstOrDefault<object>() as JsonPropertyAttribute);
			this.DiffableAttribute = (memberInfo.GetCustomAttributes(typeof(GAttribute25), true).FirstOrDefault<object>() as GAttribute25);
			this.DefaultValueAttribute = (memberInfo.GetCustomAttributes(typeof(DefaultValueAttribute), true).FirstOrDefault<object>() as DefaultValueAttribute);
			this.ComponentAtrributes = (GAttribute26[])memberInfo.GetCustomAttributes(typeof(GAttribute26), true);
		}

		// Token: 0x060122B1 RID: 74417
		public abstract object GetValue(object obj);

		// Token: 0x060122B2 RID: 74418
		public abstract void SetValue(object obj, object value);

		// Token: 0x0400ED0D RID: 60685
		public readonly string Name;

		// Token: 0x0400ED0E RID: 60686
		public readonly MemberInfo MemberInfo;

		// Token: 0x0400ED0F RID: 60687
		public readonly JsonPropertyAttribute JsonPropertyAttribute;

		// Token: 0x0400ED10 RID: 60688
		public readonly GAttribute26[] ComponentAtrributes;

		// Token: 0x0400ED11 RID: 60689
		public readonly DefaultValueAttribute DefaultValueAttribute;

		// Token: 0x0400ED12 RID: 60690
		public readonly GAttribute25 DiffableAttribute;
	}

	// Token: 0x0200296A RID: 10602
	public abstract class Class1185<T> : GClass1911.Class1184 where T : MemberInfo
	{
		// Token: 0x060122B3 RID: 74419 RVA: 0x0023DA23 File Offset: 0x0023BC23
		public Class1185(T memberInfo) : base(memberInfo)
		{
			this.MemberInfo = memberInfo;
		}

		// Token: 0x0400ED13 RID: 60691
		public new readonly T MemberInfo;
	}

	// Token: 0x0200296B RID: 10603
	public class Class1186 : GClass1911.Class1185<FieldInfo>
	{
		// Token: 0x060122B4 RID: 74420 RVA: 0x0023DA38 File Offset: 0x0023BC38
		public Class1186(FieldInfo memberInfo) : base(memberInfo)
		{
		}

		// Token: 0x17002F45 RID: 12101
		// (get) Token: 0x060122B5 RID: 74421 RVA: 0x0023DA41 File Offset: 0x0023BC41
		public override Type MemberType
		{
			get
			{
				return this.MemberInfo.FieldType;
			}
		}

		// Token: 0x060122B6 RID: 74422 RVA: 0x0023DA4E File Offset: 0x0023BC4E
		public override object GetValue(object obj)
		{
			return this.MemberInfo.GetValue(obj);
		}

		// Token: 0x060122B7 RID: 74423 RVA: 0x0023DA5C File Offset: 0x0023BC5C
		public override void SetValue(object obj, object value)
		{
			this.MemberInfo.SetValue(obj, value);
		}
	}

	// Token: 0x0200296C RID: 10604
	public class Class1187 : GClass1911.Class1185<PropertyInfo>
	{
		// Token: 0x060122B8 RID: 74424 RVA: 0x0023DA6B File Offset: 0x0023BC6B
		public Class1187(PropertyInfo memberInfo) : base(memberInfo)
		{
		}

		// Token: 0x17002F46 RID: 12102
		// (get) Token: 0x060122B9 RID: 74425 RVA: 0x0023DA74 File Offset: 0x0023BC74
		public override Type MemberType
		{
			get
			{
				return this.MemberInfo.PropertyType;
			}
		}

		// Token: 0x060122BA RID: 74426 RVA: 0x0023DA81 File Offset: 0x0023BC81
		public override object GetValue(object it)
		{
			return this.MemberInfo.GetValue(it, null);
		}

		// Token: 0x060122BB RID: 74427 RVA: 0x0023DA90 File Offset: 0x0023BC90
		public override void SetValue(object obj, object value)
		{
			this.MemberInfo.SetValue(obj, value);
		}
	}

	// Token: 0x0200296D RID: 10605
	public class Class1188
	{
		// Token: 0x060122BC RID: 74428 RVA: 0x0067EF10 File Offset: 0x0067D110
		public Class1188(Type classType)
		{
			this.Type_0 = classType;
			this.Name = classType.Name;
			this.Fields = classType.GetFields().Select(new Func<FieldInfo, GClass1911.Class1186>(GClass1911.Class1188.Class1189.class1189_0.method_0)).ToArray<GClass1911.Class1186>();
			this.Properties = classType.GetProperties().Select(new Func<PropertyInfo, GClass1911.Class1187>(GClass1911.Class1188.Class1189.class1189_0.method_1)).ToArray<GClass1911.Class1187>();
			this.Dictionary_0 = new Dictionary<string, GClass1911.Class1186>(this.Fields.Length);
			this.Dictionary_1 = new Dictionary<string, GClass1911.Class1187>(this.Properties.Length);
			try
			{
				foreach (GClass1911.Class1186 @class in this.Fields)
				{
					this.Dictionary_0.Add(@class.Name, @class);
				}
				foreach (GClass1911.Class1187 class2 in this.Properties)
				{
					this.Dictionary_1[class2.Name] = class2;
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				foreach (GClass1911.Class1186 class3 in this.Fields)
				{
					string name = class3.Name;
					string str = " ";
					FieldInfo memberInfo = class3.MemberInfo;
					Debug.Log(name + str + ((memberInfo != null) ? memberInfo.ToString() : null));
				}
				foreach (GClass1911.Class1187 class4 in this.Properties)
				{
					string name2 = class4.Name;
					string str2 = " ";
					PropertyInfo memberInfo2 = class4.MemberInfo;
					Debug.Log(name2 + str2 + ((memberInfo2 != null) ? memberInfo2.ToString() : null));
				}
				throw;
			}
		}

		// Token: 0x060122BD RID: 74429 RVA: 0x0067F0C4 File Offset: 0x0067D2C4
		public GClass1911.Class1184 GetMember(string name)
		{
			GClass1911.Class1186 result;
			if (this.Dictionary_0.TryGetValue(name, out result))
			{
				return result;
			}
			GClass1911.Class1187 result2;
			if (this.Dictionary_1.TryGetValue(name, out result2))
			{
				return result2;
			}
			foreach (GClass1911.Class1184 @class in this.Dictionary_0.Values.Concat(this.Dictionary_1.Values))
			{
				JsonPropertyAttribute jsonPropertyAttribute = @class.JsonPropertyAttribute;
				if (jsonPropertyAttribute != null && jsonPropertyAttribute.PropertyName == name)
				{
					return @class;
				}
			}
			return null;
		}

		// Token: 0x0400ED14 RID: 60692
		[NonSerialized]
		public Type Type_0;

		// Token: 0x0400ED15 RID: 60693
		public readonly string Name;

		// Token: 0x0400ED16 RID: 60694
		public readonly GClass1911.Class1186[] Fields;

		// Token: 0x0400ED17 RID: 60695
		public readonly GClass1911.Class1187[] Properties;

		// Token: 0x0400ED18 RID: 60696
		[NonSerialized]
		public Dictionary<string, GClass1911.Class1186> Dictionary_0;

		// Token: 0x0400ED19 RID: 60697
		[NonSerialized]
		public Dictionary<string, GClass1911.Class1187> Dictionary_1;

		// Token: 0x0200399C RID: 14748
		[CompilerGenerated]
		[Serializable]
		public class Class1189
		{
			// Token: 0x06015AFF RID: 88831 RVA: 0x002641D2 File Offset: 0x002623D2
			public GClass1911.Class1186 method_0(FieldInfo m)
			{
				return new GClass1911.Class1186(m);
			}

			// Token: 0x06015B00 RID: 88832 RVA: 0x002641DA File Offset: 0x002623DA
			public GClass1911.Class1187 method_1(PropertyInfo m)
			{
				return new GClass1911.Class1187(m);
			}

			// Token: 0x04012823 RID: 75811
			public static readonly GClass1911.Class1188.Class1189 class1189_0 = new GClass1911.Class1188.Class1189();

			// Token: 0x04012824 RID: 75812
			public static Func<FieldInfo, GClass1911.Class1186> func_0;

			// Token: 0x04012825 RID: 75813
			public static Func<PropertyInfo, GClass1911.Class1187> func_1;
		}
	}

	// Token: 0x0200296E RID: 10606
	[CompilerGenerated]
	[Serializable]
	public class Class1190
	{
		// Token: 0x060122C0 RID: 74432 RVA: 0x0023DAB3 File Offset: 0x0023BCB3
		public bool method_0(Type t)
		{
			return t.IsSubclassOf(typeof(Item)) || t.IsSubclassOf(typeof(GClass3379));
		}

		// Token: 0x0400ED1A RID: 60698
		public static readonly GClass1911.Class1190 class1190_0 = new GClass1911.Class1190();
	}

	// Token: 0x0200296F RID: 10607
	[CompilerGenerated]
	[Serializable]
	public class Class1191<TObject>
	{
		// Token: 0x060122C3 RID: 74435 RVA: 0x0023DAED File Offset: 0x0023BCED
		public object method_0(TObject it, GClass1911.Class1186 member)
		{
			return member.GetValue(it);
		}

		// Token: 0x060122C4 RID: 74436 RVA: 0x0023DAFB File Offset: 0x0023BCFB
		public object method_1(TObject it, GClass1911.Class1187 member)
		{
			return member.GetValue(it);
		}

		// Token: 0x0400ED1B RID: 60699
		public static readonly GClass1911.Class1191<TObject> class1191_0 = new GClass1911.Class1191<TObject>();

		// Token: 0x0400ED1C RID: 60700
		public static Func<TObject, GClass1911.Class1186, object> func_0;

		// Token: 0x0400ED1D RID: 60701
		public static Func<TObject, GClass1911.Class1187, object> func_1;
	}

	// Token: 0x02002970 RID: 10608
	[CompilerGenerated]
	public class Class1192
	{
		// Token: 0x060122C6 RID: 74438 RVA: 0x0023DB11 File Offset: 0x0023BD11
		public bool method_0(GClass1911.Class1187 prop)
		{
			return prop.MemberInfo.PropertyType == this.component.GetType();
		}

		// Token: 0x060122C7 RID: 74439 RVA: 0x0023DB2E File Offset: 0x0023BD2E
		public bool method_1(GClass1911.Class1186 prop)
		{
			return prop.MemberType == this.component.GetType();
		}

		// Token: 0x0400ED1E RID: 60702
		public IItemComponent component;
	}
}
