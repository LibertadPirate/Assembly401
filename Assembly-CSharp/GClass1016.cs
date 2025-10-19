using System;
using System.Collections.Generic;
using System.Reflection;
using RuntimeInspector;
using UnityEngine;

// Token: 0x0200098D RID: 2445
public class GClass1016 : GClass1013
{
	// Token: 0x06005017 RID: 20503 RVA: 0x003C7150 File Offset: 0x003C5350
	public GClass1016(MemberInfo info, object parent)
	{
		this.parent = parent;
		base.Init(info);
		this.Object_0 = base.GetValue();
		this.tex = Debugger.fieldTex;
		this.fieldName = info.Name + ":";
		this.Type_0 = this.Type.GetGenericArguments()[0];
		this.typeName = " LinkedList<" + this.Type_0.Name + ">";
		if (this.Object_0 != null)
		{
			this.Action_0 = this.method_2(this.Type_0);
			this.Func_0 = GClass1018.GetFunc(this.Type_0);
			return;
		}
		this.Action_0 = new Action<object>(this.method_1);
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x003C7210 File Offset: 0x003C5410
	public void method_0<T>(object obj)
	{
		LinkedList<T> linkedList = obj as LinkedList<T>;
		GUILayout.Label("Count " + linkedList.Count, new GUILayoutOption[0]);
		for (LinkedListNode<T> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			linkedListNode.Value = (T)((object)this.Func_0(linkedListNode.Value));
		}
	}

	// Token: 0x06005019 RID: 20505 RVA: 0x003C7278 File Offset: 0x003C5478
	public void method_1(object obj)
	{
		GUILayout.Label("Null", new GUILayoutOption[0]);
		if (GUILayout.Button("Create", new GUILayoutOption[0]))
		{
			object value = this.Type.GetConstructor(new Type[0]).Invoke(new object[0]);
			base.SetValue(value);
			this.method_3();
		}
	}

	// Token: 0x0600501A RID: 20506 RVA: 0x003C72D4 File Offset: 0x003C54D4
	public Action<object> method_2(Type type)
	{
		if (type == typeof(string))
		{
			return new Action<object>(this.method_0<string>);
		}
		if (type == typeof(int))
		{
			return new Action<object>(this.method_0<int>);
		}
		if (type == typeof(float))
		{
			return new Action<object>(this.method_0<float>);
		}
		if (type == typeof(bool))
		{
			return new Action<object>(this.method_0<bool>);
		}
		if (type == typeof(Vector2))
		{
			return new Action<object>(this.method_0<Vector2>);
		}
		if (type == typeof(Vector3))
		{
			return new Action<object>(this.method_0<Vector3>);
		}
		if (type == typeof(Vector4))
		{
			return new Action<object>(this.method_0<Vector4>);
		}
		if (type == typeof(Rect))
		{
			return new Action<object>(this.method_0<Rect>);
		}
		if (type == typeof(Bounds))
		{
			return new Action<object>(this.method_0<Bounds>);
		}
		if (type == typeof(AnimationCurve))
		{
			return new Action<object>(this.method_0<AnimationCurve>);
		}
		if (!(type != typeof(Color)))
		{
			return new Action<object>(this.method_0<Color>);
		}
		if (this.Object_0 is UnityEngine.Object)
		{
			return new Action<object>(this.method_0<UnityEngine.Object>);
		}
		return new Action<object>(this.method_0<object>);
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x001AD4DA File Offset: 0x001AB6DA
	public override void Info()
	{
		this.Action_0(this.Object_0);
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x003C745C File Offset: 0x003C565C
	public void method_3()
	{
		this.Object_0 = base.GetValue(this.parent);
		if (this.Object_0 != null)
		{
			this.Action_0 = this.method_2(this.Type_0);
			this.Func_0 = GClass1018.GetFunc(this.Type_0);
			return;
		}
		this.Action_0 = new Action<object>(this.method_1);
	}

	// Token: 0x040046DD RID: 18141
	[NonSerialized]
	public Func<object, object> Func_0;

	// Token: 0x040046DE RID: 18142
	[NonSerialized]
	public Type Type_0;

	// Token: 0x040046DF RID: 18143
	[NonSerialized]
	public object Object_0;

	// Token: 0x040046E0 RID: 18144
	[NonSerialized]
	public Action<object> Action_0;
}
