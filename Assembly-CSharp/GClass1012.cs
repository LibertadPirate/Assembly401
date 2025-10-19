using System;
using RuntimeInspector;
using UnityEngine;

// Token: 0x02000989 RID: 2441
public abstract class GClass1012
{
	// Token: 0x06004FF7 RID: 20471 RVA: 0x001AD372 File Offset: 0x001AB572
	public static int IntField(string name, int value)
	{
		return GClass1012.IntField(name, value, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false)
		}, null);
	}

	// Token: 0x06004FF8 RID: 20472 RVA: 0x001AD38B File Offset: 0x001AB58B
	public static int IntField(string name, int value, GUILayoutOption[] lable, GUILayoutOption[] field)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value = (int)GClass1012.smethod_0(name, (float)value, lable);
		string s = GUILayout.TextField(value.ToString(), field);
		GUILayout.EndHorizontal();
		return int.Parse(s);
	}

	// Token: 0x06004FF9 RID: 20473 RVA: 0x001AD3BC File Offset: 0x001AB5BC
	public static float FloatField(string name, float value)
	{
		return GClass1012.FloatField(name, value, new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false)
		}, null);
	}

	// Token: 0x06004FFA RID: 20474 RVA: 0x001AD3D5 File Offset: 0x001AB5D5
	public static float FloatField(string name, float value, GUILayoutOption[] lable, GUILayoutOption[] field)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value = GClass1012.smethod_0(name, value, lable);
		string s = GUILayout.TextField(value.ToString(), field);
		GUILayout.EndHorizontal();
		return float.Parse(s);
	}

	// Token: 0x06004FFB RID: 20475 RVA: 0x003C6530 File Offset: 0x003C4730
	public static Rect RectField(Rect value)
	{
		GUILayoutOption[] lable = new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		};
		GUILayoutOption[] field = new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(130f)
		};
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value.x = GClass1012.FloatField("X", value.x, lable, field);
		value.y = GClass1012.FloatField("Y", value.y, lable, field);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value.width = GClass1012.FloatField("W", value.width, lable, field);
		value.height = GClass1012.FloatField("H", value.height, lable, field);
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06004FFC RID: 20476 RVA: 0x003C6600 File Offset: 0x003C4800
	public static Bounds BoundsField(Bounds value, params GUILayoutOption[] options)
	{
		GUILayout.Label("Center", Array.Empty<GUILayoutOption>());
		value.center = GClass1012.Vector3Field(value.center);
		GUILayout.Label("Extents", Array.Empty<GUILayoutOption>());
		value.extents = GClass1012.Vector3Field(value.extents);
		return value;
	}

	// Token: 0x06004FFD RID: 20477 RVA: 0x003C6654 File Offset: 0x003C4854
	public static Color ColorField(Color value, params GUILayoutOption[] options)
	{
		Color backgroundColor = GUI.backgroundColor;
		Color contentColor = GUI.contentColor;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = new Color(value.r, value.g, value.b, 1f);
		GUILayout.Label("   ", Debugger.ColorField, Array.Empty<GUILayoutOption>());
		GUI.backgroundColor = backgroundColor;
		GUILayout.EndHorizontal();
		GUI.contentColor = Color.red;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("R", new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		});
		value.r = GUILayout.HorizontalSlider(value.r, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUI.contentColor = Color.green;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("G", new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		});
		value.g = GUILayout.HorizontalSlider(value.g, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUI.contentColor = Color.blue;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("B", new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		});
		value.b = GUILayout.HorizontalSlider(value.b, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUI.contentColor = contentColor;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("A", new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		});
		value.a = GUILayout.HorizontalSlider(value.a, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06004FFE RID: 20478 RVA: 0x001AD404 File Offset: 0x001AB604
	public static AnimationCurve CurveField(AnimationCurve value, params GUILayoutOption[] options)
	{
		GUILayout.Label("CurveField", Array.Empty<GUILayoutOption>());
		return value;
	}

	// Token: 0x06004FFF RID: 20479 RVA: 0x001AD416 File Offset: 0x001AB616
	public static UnityEngine.Object ObjectField(UnityEngine.Object value, Type type, params GUILayoutOption[] options)
	{
		GUILayout.Label("ObjectField", Array.Empty<GUILayoutOption>());
		return value;
	}

	// Token: 0x06005000 RID: 20480 RVA: 0x003C6834 File Offset: 0x003C4A34
	public static Vector2 Vector2Field(Vector2 value)
	{
		GUILayoutOption[] lable = new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		};
		GUILayoutOption[] field = null;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value.x = GClass1012.FloatField("X", value.x, lable, field);
		value.y = GClass1012.FloatField("Y", value.y, lable, field);
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06005001 RID: 20481 RVA: 0x003C68A4 File Offset: 0x003C4AA4
	public static Vector3 Vector3Field(Vector3 value)
	{
		GUILayoutOption[] lable = new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		};
		GUILayoutOption[] field = null;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value.x = GClass1012.FloatField("X", value.x, lable, field);
		value.y = GClass1012.FloatField("Y", value.y, lable, field);
		value.z = GClass1012.FloatField("Z", value.z, lable, field);
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06005002 RID: 20482 RVA: 0x003C692C File Offset: 0x003C4B2C
	public static Vector4 Vector4Field(Vector4 value, params GUILayoutOption[] options)
	{
		GUILayoutOption[] lable = new GUILayoutOption[]
		{
			GUILayout.ExpandWidth(false),
			GUILayout.Width(12f)
		};
		GUILayoutOption[] field = null;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		value.x = GClass1012.FloatField("X", value.x, lable, field);
		value.y = GClass1012.FloatField("Y", value.y, lable, field);
		value.z = GClass1012.FloatField("Z", value.z, lable, field);
		value.w = GClass1012.FloatField("W", value.w, lable, field);
		GUILayout.EndHorizontal();
		return value;
	}

	// Token: 0x06005003 RID: 20483 RVA: 0x003C69CC File Offset: 0x003C4BCC
	public static float smethod_0(string name, float value, params GUILayoutOption[] options)
	{
		GUILayout.Label(name, options);
		Rect lastRect = GUILayoutUtility.GetLastRect();
		return GClass1012.smethod_1(value, lastRect);
	}

	// Token: 0x06005004 RID: 20484 RVA: 0x003C69F0 File Offset: 0x003C4BF0
	public static float smethod_1(float value, Rect rect)
	{
		Event current = Event.current;
		int controlID = GUIUtility.GetControlID(345632043, FocusType.Passive, rect);
		GClass1012.Class709 @class = (GClass1012.Class709)GUIUtility.GetStateObject(typeof(GClass1012.Class709), controlID);
		switch (current.GetTypeForControl(controlID))
		{
		case EventType.MouseDown:
			if (rect.Contains(current.mousePosition))
			{
				@class.dragStartPos = current.mousePosition.x - rect.x;
				@class.dragStartValue = value;
				@class.isDragging = true;
				GUIUtility.hotControl = controlID;
				current.Use();
				GUI.changed = true;
			}
			return value;
		case EventType.MouseUp:
			if (GUIUtility.hotControl == controlID)
			{
				@class.isDragging = false;
				current.Use();
				GUIUtility.hotControl = 0;
			}
			return value;
		case EventType.MouseMove:
		case EventType.KeyDown:
		case EventType.KeyUp:
		case EventType.ScrollWheel:
			return value;
		case EventType.MouseDrag:
			if (GUIUtility.hotControl == controlID && @class.isDragging)
			{
				float num = current.mousePosition.x - rect.x - @class.dragStartPos;
				if (@class.dragStartValue == 0f)
				{
					value = num * 0.05f;
				}
				else
				{
					value = @class.dragStartValue * (1f + num * 0.05f);
				}
				GUI.changed = true;
				current.Use();
			}
			return value;
		}
		return value;
	}

	// Token: 0x020025FE RID: 9726
	public class Class709
	{
		// Token: 0x0400DED4 RID: 57044
		public float dragStartPos;

		// Token: 0x0400DED5 RID: 57045
		public float dragStartValue;

		// Token: 0x0400DED6 RID: 57046
		public bool isDragging;
	}
}
