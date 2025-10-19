using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x020012DA RID: 4826
public abstract class GClass2361
{
	// Token: 0x06009BE7 RID: 39911 RVA: 0x004D3690 File Offset: 0x004D1890
	public static void MergeObjectWithToken(object objectToMerge, JToken token)
	{
		try
		{
			GClass2361.MergeObjectWithToken(token, ref objectToMerge);
		}
		catch (Exception ex)
		{
			Debug.LogWarning(ex.Message);
		}
	}

	// Token: 0x06009BE8 RID: 39912 RVA: 0x004D36C4 File Offset: 0x004D18C4
	public static bool MergeObjectWithToken(JToken token, ref object objectToMerge)
	{
		FieldInfo[] source = objectToMerge.GetType().GetFields().Where(new Func<FieldInfo, bool>(GClass2361.Class1803.class1803_0.method_0)).ToArray<FieldInfo>();
		bool flag = true;
		using (IEnumerator<JProperty> enumerator = token.OfType<JProperty>().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass2361.Class1804 @class = new GClass2361.Class1804();
				@class.jValue = enumerator.Current;
				FieldInfo fieldInfo = source.FirstOrDefault(new Func<FieldInfo, bool>(@class.method_0));
				if (!(fieldInfo == null))
				{
					if (@class.jValue.Value.Type == JTokenType.Object)
					{
						object obj = fieldInfo.GetValue(objectToMerge);
						if (obj == null)
						{
							obj = Activator.CreateInstance(fieldInfo.FieldType);
						}
						flag &= GClass2361.MergeObjectWithToken(@class.jValue.Value, ref obj);
						fieldInfo.SetValue(objectToMerge, obj);
					}
					else if (@class.jValue.Value.Type == JTokenType.Array)
					{
						flag &= GClass2361.smethod_0(objectToMerge, @class.jValue.Value as JArray, fieldInfo);
					}
					else
					{
						flag &= GClass2361.smethod_1(ref objectToMerge, @class.jValue, fieldInfo);
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06009BE9 RID: 39913 RVA: 0x004D380C File Offset: 0x004D1A0C
	public static bool smethod_0(object objectToMerge, JArray jArray, FieldInfo fieldInfo)
	{
		bool flag = true;
		if (fieldInfo.FieldType.IsArray)
		{
			Array array = Array.CreateInstance(fieldInfo.FieldType, jArray.Count);
			int i = 0;
			while (i < jArray.Count)
			{
				bool flag2 = true;
				Type elementType = fieldInfo.FieldType.GetElementType();
				object value = Activator.CreateInstance(elementType);
				if (jArray[i].Type == JTokenType.Object)
				{
					flag2 = GClass2361.MergeObjectWithToken(jArray[i], ref value);
					goto IL_A3;
				}
				try
				{
					value = jArray[i].ToObject(elementType);
					goto IL_A3;
				}
				catch
				{
					flag2 = false;
					Debug.LogErrorFormat("Can't convert array element to type {0}", new object[]
					{
						elementType
					});
					goto IL_A3;
				}
				goto IL_94;
				IL_9D:
				i++;
				continue;
				IL_94:
				array.SetValue(value, i);
				goto IL_9D;
				IL_A3:
				if (flag2)
				{
					goto IL_94;
				}
				goto IL_9D;
			}
			fieldInfo.SetValue(objectToMerge, array);
		}
		else if (fieldInfo.FieldType.IsGenericType)
		{
			IList list = Activator.CreateInstance(fieldInfo.FieldType) as IList;
			if (list == null)
			{
				return flag;
			}
			Type[] genericArguments = fieldInfo.FieldType.GetGenericArguments();
			if (genericArguments.Length != 1)
			{
				return flag;
			}
			int j = 0;
			while (j < jArray.Count)
			{
				object value2 = Activator.CreateInstance(genericArguments[0]);
				if (jArray[j].Type == JTokenType.Object)
				{
					flag &= GClass2361.MergeObjectWithToken(jArray[j], ref value2);
					goto IL_173;
				}
				try
				{
					value2 = jArray[j].ToObject(genericArguments[0]);
					goto IL_173;
				}
				catch
				{
					flag = false;
					Debug.LogErrorFormat("Can't convert array element to type {0}", new object[]
					{
						genericArguments[0]
					});
					goto IL_173;
				}
				goto IL_161;
				IL_16B:
				j++;
				continue;
				IL_161:
				list.Add(value2);
				goto IL_16B;
				IL_173:
				if (flag)
				{
					goto IL_161;
				}
				goto IL_16B;
			}
			fieldInfo.SetValue(objectToMerge, list);
		}
		else
		{
			flag = false;
		}
		return flag;
	}

	// Token: 0x06009BEA RID: 39914 RVA: 0x004D39BC File Offset: 0x004D1BBC
	public static bool smethod_1(ref object objectToMerge, JProperty jValue, FieldInfo fieldInfo)
	{
		try
		{
			object value;
			if (fieldInfo.FieldType.IsEnum)
			{
				value = Enum.Parse(fieldInfo.FieldType, (string)jValue.ToObject(typeof(string)));
			}
			else if (fieldInfo.FieldType.IsGenericType && fieldInfo.FieldType.GetGenericTypeDefinition() == typeof(Nullable<>) && fieldInfo.FieldType.GetGenericArguments()[0].IsEnum)
			{
				value = Enum.Parse(fieldInfo.FieldType.GetGenericArguments()[0], (string)jValue.ToObject(typeof(string)));
			}
			else
			{
				value = jValue.ToObject(fieldInfo.FieldType);
			}
			fieldInfo.SetValue(objectToMerge, value);
			return true;
		}
		catch (Exception ex)
		{
			Debug.LogWarning(ex.Message);
			Debug.LogWarningFormat("Can't set {0}, type {1}", new object[]
			{
				jValue.Name,
				fieldInfo.FieldType
			});
		}
		return false;
	}

	// Token: 0x02002CA0 RID: 11424
	[CompilerGenerated]
	[Serializable]
	public class Class1803
	{
		// Token: 0x0601316F RID: 78191 RVA: 0x002476D8 File Offset: 0x002458D8
		public bool method_0(FieldInfo field)
		{
			return !Attribute.IsDefined(field, typeof(JsonIgnoreAttribute));
		}

		// Token: 0x0400FB01 RID: 64257
		public static readonly GClass2361.Class1803 class1803_0 = new GClass2361.Class1803();

		// Token: 0x0400FB02 RID: 64258
		public static Func<FieldInfo, bool> func_0;
	}

	// Token: 0x02002CA1 RID: 11425
	[CompilerGenerated]
	public class Class1804
	{
		// Token: 0x06013171 RID: 78193 RVA: 0x002476F5 File Offset: 0x002458F5
		public bool method_0(FieldInfo f)
		{
			return f.Name == this.jValue.Name;
		}

		// Token: 0x0400FB03 RID: 64259
		public JProperty jValue;
	}
}
