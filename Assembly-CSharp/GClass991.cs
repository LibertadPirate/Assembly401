using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// Token: 0x02000940 RID: 2368
public abstract class GClass991
{
	// Token: 0x06004CAF RID: 19631 RVA: 0x001AB0C1 File Offset: 0x001A92C1
	public static void CopyTo(GameObject obj, Component component)
	{
		if (component == null)
		{
			return;
		}
		GClass991.Copy(component, obj.AddComponent(component.GetType()));
		UnityEngine.Object.Destroy(component);
	}

	// Token: 0x06004CB0 RID: 19632 RVA: 0x003B2554 File Offset: 0x003B0754
	public static void CopyFromTo(GameObject from, GameObject to, Type[] types)
	{
		HashSet<Type> hashSet = new HashSet<Type>(types);
		foreach (Component component in from.GetComponents<Component>())
		{
			if (!(component == null) && hashSet.Contains(component.GetType()))
			{
				GClass991.CopyTo(to, component);
			}
		}
	}

	// Token: 0x06004CB1 RID: 19633 RVA: 0x003B25A0 File Offset: 0x003B07A0
	public static void Copy(Component fromComponent, Component toComponent)
	{
		if (fromComponent.GetType() != toComponent.GetType())
		{
			return;
		}
		LinkedList<PropertyInfo> linkedList = GClass991.smethod_0(fromComponent);
		LinkedList<FieldInfo> linkedList2 = GClass991.smethod_1(fromComponent);
		Dictionary<PropertyInfo, object> dictionary = new Dictionary<PropertyInfo, object>();
		Dictionary<FieldInfo, object> dictionary2 = new Dictionary<FieldInfo, object>();
		foreach (PropertyInfo propertyInfo in linkedList)
		{
			dictionary[propertyInfo] = propertyInfo.GetValue(fromComponent, null);
		}
		foreach (FieldInfo fieldInfo in linkedList2)
		{
			dictionary2[fieldInfo] = fieldInfo.GetValue(fromComponent);
		}
		LinkedList<PropertyInfo> linkedList3 = GClass991.smethod_0(toComponent);
		linkedList2 = GClass991.smethod_1(toComponent);
		foreach (PropertyInfo propertyInfo2 in linkedList3)
		{
			propertyInfo2.SetValue(toComponent, dictionary[propertyInfo2], null);
		}
		foreach (FieldInfo fieldInfo2 in linkedList2)
		{
			fieldInfo2.SetValue(toComponent, dictionary2[fieldInfo2]);
		}
	}

	// Token: 0x06004CB2 RID: 19634 RVA: 0x003B2710 File Offset: 0x003B0910
	public static LinkedList<PropertyInfo> smethod_0(Component component)
	{
		if (GClass991.HashSet_0 == null)
		{
			GClass991.HashSet_0 = new HashSet<string>();
			foreach (PropertyInfo propertyInfo in typeof(Component).GetProperties())
			{
				GClass991.HashSet_0.Add(propertyInfo.Name);
			}
		}
		LinkedList<PropertyInfo> linkedList = new LinkedList<PropertyInfo>();
		foreach (PropertyInfo propertyInfo2 in component.GetType().GetProperties())
		{
			if (propertyInfo2.CanWrite && propertyInfo2.CanRead && !propertyInfo2.GetGetMethod().IsStatic && !GClass991.HashSet_0.Contains(propertyInfo2.Name))
			{
				linkedList.AddLast(propertyInfo2);
			}
		}
		return linkedList;
	}

	// Token: 0x06004CB3 RID: 19635 RVA: 0x003B27C4 File Offset: 0x003B09C4
	public static LinkedList<FieldInfo> smethod_1(Component component)
	{
		LinkedList<FieldInfo> linkedList = new LinkedList<FieldInfo>();
		foreach (FieldInfo fieldInfo in component.GetType().GetFields())
		{
			if (fieldInfo.IsPublic && !fieldInfo.IsStatic)
			{
				linkedList.AddLast(fieldInfo);
			}
		}
		return linkedList;
	}

	// Token: 0x040043F3 RID: 17395
	[NonSerialized]
	public static HashSet<string> HashSet_0;
}
