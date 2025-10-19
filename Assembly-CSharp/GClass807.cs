using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000682 RID: 1666
public class GClass807
{
	// Token: 0x06003756 RID: 14166 RVA: 0x003486DC File Offset: 0x003468DC
	public void StoreState(object host, Type[] excludedBaseClasses = null)
	{
		Type type = host.GetType();
		List<FieldInfo> list = new List<FieldInfo>();
		Type type2 = type;
		while (!this.method_0(excludedBaseClasses, type2))
		{
			FieldInfo[] fields = type2.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			list.AddRange(fields);
			if (!((type2 = type2.BaseType) != null))
			{
				break;
			}
		}
		this.List_0.Clear();
		foreach (FieldInfo fieldInfo in list)
		{
			object value = fieldInfo.GetValue(host);
			if (fieldInfo.GetCustomAttribute<GAttribute9>() == null)
			{
				if (!fieldInfo.FieldType.IsValueType && value != null)
				{
					UnityEngine.Object @object = value as UnityEngine.Object;
					if ((@object == null || !(@object == null)) && !(fieldInfo.FieldType == typeof(string)))
					{
						continue;
					}
				}
				this.List_0.Add(new GClass807.Struct83
				{
					fieldInfo = fieldInfo,
					defaultValue = value
				});
			}
		}
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x003487EC File Offset: 0x003469EC
	public void RestoreState(object host)
	{
		foreach (GClass807.Struct83 @struct in this.List_0)
		{
			@struct.fieldInfo.SetValue(host, @struct.defaultValue);
		}
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x0034884C File Offset: 0x00346A4C
	public bool method_0(Type[] types, Type type)
	{
		if (types != null)
		{
			for (int i = 0; i < types.Length; i++)
			{
				if (types[i] == type)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04002BE4 RID: 11236
	[NonSerialized]
	public List<GClass807.Struct83> List_0 = new List<GClass807.Struct83>();

	// Token: 0x02002407 RID: 9223
	public struct Struct83
	{
		// Token: 0x0400D63E RID: 54846
		public FieldInfo fieldInfo;

		// Token: 0x0400D63F RID: 54847
		public object defaultValue;
	}
}
