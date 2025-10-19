using System;
using RuntimeInspector;
using UnityEngine;

// Token: 0x0200098F RID: 2447
public abstract class GClass1018
{
	// Token: 0x0600501F RID: 20511 RVA: 0x001AD4ED File Offset: 0x001AB6ED
	public static object smethod_0(object obj)
	{
		return GUILayout.Toggle((bool)obj, "", Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x001AD509 File Offset: 0x001AB709
	public static object smethod_1(object obj)
	{
		return GClass1012.BoundsField((Bounds)obj, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x003C7558 File Offset: 0x003C5758
	public static object smethod_2(object obj)
	{
		char c = (char)obj;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		c = GUILayout.TextField(c.ToString(), new GUILayoutOption[]
		{
			GUILayout.Width(32f),
			GUILayout.ExpandWidth(false)
		})[0];
		c = (char)GClass1012.IntField("char:", (int)c, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false)
		}, new GUILayoutOption[]
		{
			GUILayout.Width(64f),
			GUILayout.ExpandWidth(false)
		});
		GUILayout.EndHorizontal();
		return c;
	}

	// Token: 0x06005022 RID: 20514 RVA: 0x001AD520 File Offset: 0x001AB720
	public static object smethod_3(object obj)
	{
		return GClass1012.ColorField((Color)obj, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x001AD537 File Offset: 0x001AB737
	public static object smethod_4(object obj)
	{
		return GClass1012.CurveField((AnimationCurve)obj, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x003C75E8 File Offset: 0x003C57E8
	public static object smethod_5(object obj)
	{
		float value = (float)obj;
		return GClass1012.FloatField("float:", value);
	}

	// Token: 0x06005025 RID: 20517 RVA: 0x003C760C File Offset: 0x003C580C
	public static Func<object, object> GetFunc(Type type)
	{
		if (type == typeof(string))
		{
			return new Func<object, object>(GClass1018.smethod_12);
		}
		if (type == typeof(char))
		{
			return new Func<object, object>(GClass1018.smethod_2);
		}
		if (type == typeof(int))
		{
			return new Func<object, object>(GClass1018.smethod_6);
		}
		if (type == typeof(short))
		{
			return new Func<object, object>(GClass1018.smethod_10);
		}
		if (type == typeof(long))
		{
			return new Func<object, object>(GClass1018.smethod_7);
		}
		if (type == typeof(float))
		{
			return new Func<object, object>(GClass1018.smethod_5);
		}
		if (type == typeof(bool))
		{
			return new Func<object, object>(GClass1018.smethod_0);
		}
		if (type == typeof(Vector2))
		{
			return new Func<object, object>(GClass1018.smethod_14);
		}
		if (type == typeof(Vector3))
		{
			return new Func<object, object>(GClass1018.smethod_15);
		}
		if (type == typeof(Vector4))
		{
			return new Func<object, object>(GClass1018.smethod_16);
		}
		if (type == typeof(Rect))
		{
			return new Func<object, object>(GClass1018.smethod_9);
		}
		if (type == typeof(Bounds))
		{
			return new Func<object, object>(GClass1018.smethod_1);
		}
		if (!(type != typeof(AnimationCurve)))
		{
			return new Func<object, object>(GClass1018.smethod_4);
		}
		if (!(type != typeof(Color)))
		{
			return new Func<object, object>(GClass1018.smethod_3);
		}
		return new Func<object, object>(GClass1018.smethod_11);
	}

	// Token: 0x06005026 RID: 20518 RVA: 0x003C77D8 File Offset: 0x003C59D8
	public static object smethod_6(object obj)
	{
		int value = (int)obj;
		return GClass1012.IntField("int:", value);
	}

	// Token: 0x06005027 RID: 20519 RVA: 0x003C77FC File Offset: 0x003C59FC
	public static object smethod_7(object obj)
	{
		int value = Convert.ToInt32(obj);
		return (long)GClass1012.IntField("long:", value);
	}

	// Token: 0x06005028 RID: 20520 RVA: 0x001AD549 File Offset: 0x001AB749
	public static object smethod_8(object obj)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(obj.ToString(), Array.Empty<GUILayoutOption>());
		GUI.enabled = false;
		GUILayout.Button("Null", Array.Empty<GUILayoutOption>());
		GUI.enabled = true;
		GUILayout.EndHorizontal();
		return obj;
	}

	// Token: 0x06005029 RID: 20521 RVA: 0x001AD587 File Offset: 0x001AB787
	public static object smethod_9(object obj)
	{
		return GClass1012.RectField((Rect)obj);
	}

	// Token: 0x0600502A RID: 20522 RVA: 0x003C7824 File Offset: 0x003C5A24
	public static object smethod_10(object obj)
	{
		int value = (int)((short)obj);
		return Convert.ToInt16(GClass1012.IntField("short", value));
	}

	// Token: 0x0600502B RID: 20523 RVA: 0x003C7850 File Offset: 0x003C5A50
	public static object smethod_11(object obj)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label(obj.ToString(), Array.Empty<GUILayoutOption>());
		if (GUILayout.Button("Open", Array.Empty<GUILayoutOption>()))
		{
			Debugger.Explorer.newObject = new GClass1011.GStruct72(obj, obj.ToString());
		}
		GUILayout.EndHorizontal();
		return obj;
	}

	// Token: 0x0600502C RID: 20524 RVA: 0x001AD599 File Offset: 0x001AB799
	public static object smethod_12(object obj)
	{
		return GUILayout.TextField((string)obj, Array.Empty<GUILayoutOption>());
	}

	// Token: 0x0600502D RID: 20525 RVA: 0x001AD5AB File Offset: 0x001AB7AB
	public static object smethod_13(object obj)
	{
		return GClass1012.ObjectField(obj as UnityEngine.Object, obj.GetType(), Array.Empty<GUILayoutOption>());
	}

	// Token: 0x0600502E RID: 20526 RVA: 0x001AD5C3 File Offset: 0x001AB7C3
	public static object smethod_14(object obj)
	{
		return GClass1012.Vector2Field((Vector2)obj);
	}

	// Token: 0x0600502F RID: 20527 RVA: 0x001AD5D5 File Offset: 0x001AB7D5
	public static object smethod_15(object obj)
	{
		return GClass1012.Vector3Field((Vector3)obj);
	}

	// Token: 0x06005030 RID: 20528 RVA: 0x001AD5E7 File Offset: 0x001AB7E7
	public static object smethod_16(object obj)
	{
		return GClass1012.Vector4Field((Vector4)obj, Array.Empty<GUILayoutOption>());
	}
}
