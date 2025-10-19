using System;
using System.Collections.Generic;
using System.Reflection;
using RuntimeInspector;
using UnityEngine;

// Token: 0x02000988 RID: 2440
public class GClass1011
{
	// Token: 0x06004FF0 RID: 20464 RVA: 0x001AD340 File Offset: 0x001AB540
	public GClass1011(object obj)
	{
		this.LinkedList_0 = new LinkedList<GClass1011.GStruct72>();
		this.method_1(new GClass1011.GStruct72(obj, "Script"));
	}

	// Token: 0x06004FF1 RID: 20465 RVA: 0x003C6028 File Offset: 0x003C4228
	public void method_0(GClass1011.GStruct72 obj)
	{
		if (this.LinkedList_0.Count != 0)
		{
			bool flag = false;
			for (LinkedListNode<GClass1011.GStruct72> linkedListNode = this.LinkedList_0.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				if (flag)
				{
					this.LinkedList_0.Remove(linkedListNode);
				}
				else if (linkedListNode.Value == obj)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				this.LinkedList_0.AddLast(obj);
				return;
			}
		}
		else
		{
			this.LinkedList_0.AddLast(obj);
		}
	}

	// Token: 0x06004FF2 RID: 20466 RVA: 0x003C609C File Offset: 0x003C429C
	public void DrawFields()
	{
		GUILayout.BeginHorizontal(new GUILayoutOption[]
		{
			GUILayout.Height(16f)
		});
		GUILayout.Label(Debugger.classTex, GUIStyle.none, new GUILayoutOption[]
		{
			GUILayout.Width(16f),
			GUILayout.Height(16f)
		});
		GUILayout.Label(this.Type_0.Name, Debugger.normal, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		for (int i = 0; i < this.Refs.Length; i++)
		{
			if (this.selected == i)
			{
				if (!this.Refs[i].Draw(true))
				{
					this.Int_0 = -1;
				}
			}
			else if (this.Refs[i].Draw(false))
			{
				this.Int_0 = i;
			}
		}
	}

	// Token: 0x06004FF3 RID: 20467 RVA: 0x003C615C File Offset: 0x003C435C
	public void DrawHistory()
	{
		if (Event.current.type == EventType.Layout)
		{
			if (this.newObject != this.Gstruct72_0)
			{
				this.method_1(this.newObject);
			}
			if (this.Int_0 != this.selected)
			{
				this.selected = this.Int_0;
			}
		}
		if (this.LinkedList_0.Count != 0)
		{
			GUILayout.BeginHorizontal(new GUILayoutOption[]
			{
				GUILayout.Height(16f)
			});
			for (LinkedListNode<GClass1011.GStruct72> linkedListNode = this.LinkedList_0.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				object obj = linkedListNode.Value.Obj;
				if (linkedListNode.Next == null)
				{
					GUILayout.Label(linkedListNode.Value.Name + ": " + obj.GetType().Name, Debugger.normal, Array.Empty<GUILayoutOption>());
				}
				else
				{
					GUILayout.Label(linkedListNode.Value.Name + ": " + obj.GetType().Name, Debugger.ClassTypeStyle2, Array.Empty<GUILayoutOption>());
					if (Debugger.LastRectClick())
					{
						Debugger.Explorer.newObject = linkedListNode.Value;
					}
					GUILayout.Label(" >\u00a0", Debugger.normal, Array.Empty<GUILayoutOption>());
				}
			}
			GUILayout.EndHorizontal();
		}
	}

	// Token: 0x06004FF4 RID: 20468 RVA: 0x003C629C File Offset: 0x003C449C
	public static HashSet<MemberInfo> smethod_0(Type type)
	{
		HashSet<MemberInfo> hashSet = new HashSet<MemberInfo>();
		FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			Debug.Log(fieldInfo.Name);
			if (fieldInfo.GetCustomAttributes(typeof(ObsoleteAttribute), true).Length == 0)
			{
				hashSet.Add(fieldInfo);
			}
		}
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetCustomAttributes(typeof(ObsoleteAttribute), true).Length == 0)
			{
				MethodInfo methodInfo = propertyInfo.GetGetMethod();
				if (!(methodInfo != null) || methodInfo.GetParameters().Length == 0)
				{
					methodInfo = propertyInfo.GetSetMethod();
					if (!(methodInfo != null) || methodInfo.GetParameters().Length <= 1)
					{
						hashSet.Add(propertyInfo);
					}
				}
			}
		}
		return hashSet;
	}

	// Token: 0x06004FF5 RID: 20469 RVA: 0x003C6374 File Offset: 0x003C4574
	public void method_1(GClass1011.GStruct72 node)
	{
		if (node.Obj != null)
		{
			this.method_0(node);
			this.Gstruct72_0 = node;
			this.Type_0 = node.Obj.GetType();
			this.selected = -1;
			HashSet<MemberInfo> hashSet = GClass1011.smethod_0(this.Type_0);
			this.Refs = new GClass1013[hashSet.Count];
			int num = 0;
			foreach (MemberInfo memberInfo in hashSet)
			{
				Type type = (memberInfo is FieldInfo) ? ((FieldInfo)memberInfo).FieldType : ((PropertyInfo)memberInfo).PropertyType;
				if (type.IsArray)
				{
					this.Refs[num] = new GClass1014(memberInfo, this.Gstruct72_0.Obj);
				}
				else if (!type.IsClass)
				{
					if (type.IsValueType)
					{
						this.Refs[num] = new GClass1017(memberInfo, this.Gstruct72_0.Obj);
					}
				}
				else if (type.IsGenericType && !(type.GetGenericTypeDefinition() != typeof(LinkedList<>)))
				{
					this.Refs[num] = new GClass1016(memberInfo, this.Gstruct72_0.Obj);
				}
				else if (type == typeof(string))
				{
					this.Refs[num] = new GClass1017(memberInfo, this.Gstruct72_0.Obj);
				}
				if (this.Refs[num] == null)
				{
					this.Refs[num] = new GClass1015(memberInfo, this.Gstruct72_0.Obj, node.Obj);
				}
				num++;
			}
		}
	}

	// Token: 0x06004FF6 RID: 20470 RVA: 0x001AD364 File Offset: 0x001AB564
	public void ReInit()
	{
		this.method_1(this.Gstruct72_0);
	}

	// Token: 0x040046CA RID: 18122
	[NonSerialized]
	public LinkedList<GClass1011.GStruct72> LinkedList_0;

	// Token: 0x040046CB RID: 18123
	[NonSerialized]
	public Type Type_0;

	// Token: 0x040046CC RID: 18124
	[NonSerialized]
	public GClass1011.GStruct72 Gstruct72_0;

	// Token: 0x040046CD RID: 18125
	public GClass1013[] Refs;

	// Token: 0x040046CE RID: 18126
	public int selected;

	// Token: 0x040046CF RID: 18127
	[NonSerialized]
	public int Int_0;

	// Token: 0x040046D0 RID: 18128
	public GClass1011.GStruct72 newObject;

	// Token: 0x020025FD RID: 9725
	public struct GStruct72
	{
		// Token: 0x06011866 RID: 71782 RVA: 0x0023654B File Offset: 0x0023474B
		public GStruct72(object obj, string name)
		{
			this.Obj = obj;
			this.Name = name;
		}

		// Token: 0x06011867 RID: 71783 RVA: 0x0023655B File Offset: 0x0023475B
		public static bool operator ==(GClass1011.GStruct72 a, GClass1011.GStruct72 b)
		{
			return a.Obj == b.Obj;
		}

		// Token: 0x06011868 RID: 71784 RVA: 0x0023656B File Offset: 0x0023476B
		public static bool operator !=(GClass1011.GStruct72 a, GClass1011.GStruct72 b)
		{
			return a.Obj != b.Obj;
		}

		// Token: 0x06011869 RID: 71785 RVA: 0x0023657E File Offset: 0x0023477E
		public bool Equals(GClass1011.GStruct72 other)
		{
			return object.Equals(this.Obj, other.Obj) && string.Equals(this.Name, other.Name);
		}

		// Token: 0x0601186A RID: 71786 RVA: 0x002365A6 File Offset: 0x002347A6
		public override bool Equals(object obj)
		{
			return obj != null && obj is GClass1011.GStruct72 && this.Equals((GClass1011.GStruct72)obj);
		}

		// Token: 0x0601186B RID: 71787 RVA: 0x002365C3 File Offset: 0x002347C3
		public override int GetHashCode()
		{
			return ((this.Obj != null) ? this.Obj.GetHashCode() : 0) << 2 ^ ((this.Name != null) ? this.Name.GetHashCode() : 0);
		}

		// Token: 0x0400DED2 RID: 57042
		public object Obj;

		// Token: 0x0400DED3 RID: 57043
		public string Name;
	}
}
