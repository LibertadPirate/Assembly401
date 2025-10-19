using System;
using System.Reflection;
using RuntimeInspector;
using UnityEngine;

// Token: 0x0200098B RID: 2443
public class GClass1014 : GClass1013
{
	// Token: 0x0600500E RID: 20494 RVA: 0x003C6CDC File Offset: 0x003C4EDC
	public GClass1014(MemberInfo info, object parent)
	{
		this.parent = parent;
		base.Init(info);
		this.Object_0 = base.GetValue();
		this.tex = Debugger.fieldTex;
		this.typeName = " " + this.Type.Name;
		this.fieldName = info.Name + ":";
		if (this.Object_0 != null)
		{
			this.Action_0 = this.method_2(this.Type.GetElementType());
			this.Func_0 = GClass1018.GetFunc(this.Type.GetElementType());
			return;
		}
		this.Action_0 = new Action<object>(this.method_1);
	}

	// Token: 0x0600500F RID: 20495 RVA: 0x003C6D90 File Offset: 0x003C4F90
	public void method_0<T>(object obj)
	{
		T[] array = obj as T[];
		if (array == null)
		{
			return;
		}
		GUILayout.Label("Length " + array.Length, new GUILayoutOption[0]);
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (T)((object)this.Func_0(array[i]));
		}
	}

	// Token: 0x06005010 RID: 20496 RVA: 0x003C6DF8 File Offset: 0x003C4FF8
	public void method_1(object obj)
	{
		GUILayout.Label("Null", new GUILayoutOption[0]);
		if (GUILayout.Button("Create", new GUILayoutOption[0]))
		{
			ConstructorInfo constructor = this.Type.GetConstructor(new Type[]
			{
				typeof(int)
			});
			object[] parameters = new object[]
			{
				0
			};
			object value = constructor.Invoke(parameters);
			base.SetValue(value);
			this.method_3();
		}
	}

	// Token: 0x06005011 RID: 20497 RVA: 0x003C6E6C File Offset: 0x003C506C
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
		if (type == typeof(Color))
		{
			return new Action<object>(this.method_0<Color>);
		}
		if (this.Object_0 is UnityEngine.Object)
		{
			return new Action<object>(this.method_0<UnityEngine.Object>);
		}
		return new Action<object>(this.method_0<object>);
	}

	// Token: 0x06005012 RID: 20498 RVA: 0x001AD48A File Offset: 0x001AB68A
	public override void Info()
	{
		this.Action_0(this.Object_0);
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x003C6FF4 File Offset: 0x003C51F4
	public void method_3()
	{
		this.Object_0 = this.FieldInfo.GetValue(this.parent);
		if (this.Object_0 != null)
		{
			this.Action_0 = this.method_2(this.FieldInfo.FieldType.GetElementType());
			this.Func_0 = GClass1018.GetFunc(this.FieldInfo.FieldType.GetElementType());
			return;
		}
		this.Action_0 = new Action<object>(this.method_1);
	}

	// Token: 0x040046D9 RID: 18137
	[NonSerialized]
	public Func<object, object> Func_0;

	// Token: 0x040046DA RID: 18138
	[NonSerialized]
	public object Object_0;

	// Token: 0x040046DB RID: 18139
	[NonSerialized]
	public Action<object> Action_0;
}
