using System;
using System.Reflection;
using EFT.Weather;
using UnityEngine;

namespace RuntimeInspector
{
	// Token: 0x02000987 RID: 2439
	public class Debugger : MonoBehaviour
	{
		// Token: 0x06004FE4 RID: 20452 RVA: 0x003C59C0 File Offset: 0x003C3BC0
		public void Awake()
		{
			Debugger.bool_0 = false;
			this.method_2();
			Debugger.Info = new GClass1019();
			this.rect_0 = new Rect((float)(Screen.width - 600), 0f, 600f, (float)Screen.height);
			float num = this.rect_0.width - 300f;
			this.rect_2 = new Rect(num, 24f, 300f, this.rect_0.height);
			this.rect_1 = new Rect(0f, 17f, num, this.rect_0.height);
		}

		// Token: 0x06004FE5 RID: 20453 RVA: 0x003C5A60 File Offset: 0x003C3C60
		public object method_0(string parameters)
		{
			parameters = parameters.Trim();
			if (parameters == "")
			{
				return null;
			}
			string[] array = parameters.Split('.', StringSplitOptions.None);
			if (array.Length == 0)
			{
				return null;
			}
			Debug.Log(parameters);
			foreach (Type type in typeof(WeatherController).Assembly.GetTypes())
			{
				if (type.IsClass && !(type.Name != array[0]))
				{
					object obj = null;
					int j = 1;
					while (j < array.Length)
					{
						if (!(obj is Component) || !(array[j].Substring(0, "GetComponent".Length) == "GetComponent"))
						{
							goto IL_100;
						}
						string type2 = array[j].Substring("GetComponent<".Length, array[j].Length - "GetComponent<>()".Length);
						obj = ((Component)obj).GetComponent(type2);
						if (obj == null)
						{
							Debug.Log(array[j] + " hasn't found");
							goto IL_100;
						}
						type = obj.GetType();
						IL_155:
						j++;
						continue;
						IL_100:
						FieldInfo field = type.GetField(array[j]);
						if (field != null)
						{
							type = field.FieldType;
							obj = field.GetValue(obj);
							goto IL_155;
						}
						PropertyInfo property = type.GetProperty(array[j]);
						if (property != null)
						{
							type = property.PropertyType;
							obj = property.GetValue(obj, null);
							goto IL_155;
						}
						return null;
					}
					return obj;
				}
			}
			return null;
		}

		// Token: 0x06004FE6 RID: 20454 RVA: 0x001AD2F9 File Offset: 0x001AB4F9
		public void method_1()
		{
			Debugger.bool_1 = true;
		}

		// Token: 0x06004FE7 RID: 20455 RVA: 0x003C5BD8 File Offset: 0x003C3DD8
		public void method_2()
		{
			Debugger.classTex = this.ClassTex;
			Debugger.fieldTex = this.FieldTex;
			Debugger.methodTex = this.MethodTex;
			Debugger.normal = new GUIStyle();
			Debugger.normal.stretchWidth = false;
			Debugger.normal.normal.textColor = this.TextColor;
			Debugger.ClassTypeStyle = new GUIStyle();
			Debugger.ClassTypeStyle.normal.textColor = this.TypeTextColor;
			Debugger.ClassTypeStyle2 = new GUIStyle(Debugger.ClassTypeStyle);
			Debugger.ClassTypeStyle2.stretchWidth = false;
			Debugger.selected = new GUIStyle(Debugger.normal);
			Debugger.selected.normal.textColor = this.SelectedTextColor;
			Debugger.selected.normal.background = Debugger.smethod_0(this.SelectedBackGroundColor, 4, 4);
			Debugger.ClassTypeStyleSelected = new GUIStyle(Debugger.selected);
			Debugger.ClassTypeStyleSelected.stretchWidth = true;
			Debugger.guistyle_0 = new GUIStyle();
			Debugger.guistyle_0.normal.background = Debugger.smethod_0(this.BackGroundColor, 4, 4);
			Debugger.ColorField = new GUIStyle();
			Debugger.ColorField.normal.background = Debugger.smethod_0(Color.white, 4, 4);
		}

		// Token: 0x06004FE8 RID: 20456 RVA: 0x001AD301 File Offset: 0x001AB501
		public void OnValidate()
		{
			this.method_2();
		}

		// Token: 0x06004FE9 RID: 20457 RVA: 0x003C5D10 File Offset: 0x003C3F10
		public static bool LastRectClick()
		{
			return Debugger.bool_0 && GUILayoutUtility.GetLastRect().Contains(Event.current.mousePosition);
		}

		// Token: 0x06004FEA RID: 20458 RVA: 0x003C5D44 File Offset: 0x003C3F44
		public void Update()
		{
			if (!Debugger.bool_1)
			{
				return;
			}
			Camera camera = CameraClass.Instance.Camera;
			if (camera == null)
			{
				return;
			}
			RaycastHit raycastHit;
			if (Input.GetKey(KeyCode.F5) && Physics.Raycast(camera.ScreenPointToRay(Input.mousePosition), out raycastHit))
			{
				Debugger.component_0 = raycastHit.collider.gameObject.GetComponents<Component>();
			}
		}

		// Token: 0x06004FEB RID: 20459 RVA: 0x003C5DA4 File Offset: 0x003C3FA4
		public void OnGUI()
		{
			if (CameraClass.Instance.Camera != null && Debugger.component_0 != null && Debugger.component_0.Length != 0)
			{
				Vector2 vector = CameraClass.Instance.Camera.WorldToScreenPoint(Debugger.component_0[0].transform.position);
				vector.x = Mathf.Clamp(vector.x, 0f, (float)(Screen.width - 200));
				vector.y = Mathf.Clamp(vector.y, 0f, (float)(Screen.height - 200));
				GUILayout.BeginArea(new Rect(vector.x, vector.y, 800f, 2000f));
				GUILayout.Label(Debugger.component_0[0].gameObject.name, Array.Empty<GUILayoutOption>());
				foreach (Component component in Debugger.component_0)
				{
					if (!(component == null) && GUILayout.Button(component.GetType().Name, Array.Empty<GUILayoutOption>()))
					{
						Debugger.Open(component);
						Debugger.component_0 = null;
						Debugger.bool_1 = false;
					}
				}
				GUILayout.EndArea();
			}
			if (Debugger.Explorer == null)
			{
				return;
			}
			GUI.Box(this.rect_0, "", Debugger.guistyle_0);
			GUILayout.BeginArea(this.rect_0);
			Debugger.bool_0 = (Event.current.type == EventType.MouseDown);
			Debugger.vector2_0 = GUILayout.BeginScrollView(Debugger.vector2_0, new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(false)
			});
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			Debugger.Explorer.DrawHistory();
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("X", new GUILayoutOption[]
			{
				GUILayout.ExpandWidth(false),
				GUILayout.Width(24f),
				GUILayout.Height(16f)
			}))
			{
				Debugger.Close();
			}
			GUILayout.EndHorizontal();
			GUI.BeginClip(this.rect_1);
			GUILayout.BeginArea(this.rect_1);
			Debugger.Explorer.DrawFields();
			GUILayout.EndArea();
			GUI.EndClip();
			GUILayout.EndScrollView();
			GUILayout.BeginArea(this.rect_2);
			if (Debugger.Info != null)
			{
				Debugger.Info.Draw();
			}
			GUILayout.EndArea();
			GUILayout.EndArea();
		}

		// Token: 0x06004FEC RID: 20460 RVA: 0x001AD309 File Offset: 0x001AB509
		public static void Open(object obj)
		{
			if (obj == null)
			{
				Debug.Log("Can't open inspector, object is null");
				return;
			}
			Debugger.Explorer = new GClass1011(obj);
		}

		// Token: 0x06004FED RID: 20461 RVA: 0x001AD324 File Offset: 0x001AB524
		public static void Close()
		{
			Debugger.Explorer = null;
			Debugger.bool_1 = false;
			Debugger.component_0 = null;
		}

		// Token: 0x06004FEE RID: 20462 RVA: 0x003C5FD8 File Offset: 0x003C41D8
		public static Texture2D smethod_0(Color color, int width, int height)
		{
			Texture2D texture2D = new Texture2D(width, height);
			texture2D.name = "Debugger";
			int num = width * height;
			Color[] array = new Color[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = color;
			}
			texture2D.SetPixels(array);
			texture2D.Apply();
			return texture2D;
		}

		// Token: 0x040046AF RID: 18095
		public Color BackGroundColor;

		// Token: 0x040046B0 RID: 18096
		public Color TextColor;

		// Token: 0x040046B1 RID: 18097
		public Color TypeTextColor;

		// Token: 0x040046B2 RID: 18098
		public Color SelectedTextColor;

		// Token: 0x040046B3 RID: 18099
		public Color SelectedBackGroundColor;

		// Token: 0x040046B4 RID: 18100
		public Texture2D ClassTex;

		// Token: 0x040046B5 RID: 18101
		public Texture2D FieldTex;

		// Token: 0x040046B6 RID: 18102
		public Texture2D MethodTex;

		// Token: 0x040046B7 RID: 18103
		private Rect rect_0;

		// Token: 0x040046B8 RID: 18104
		private Rect rect_1;

		// Token: 0x040046B9 RID: 18105
		private Rect rect_2;

		// Token: 0x040046BA RID: 18106
		private static Vector2 vector2_0;

		// Token: 0x040046BB RID: 18107
		public static Texture2D classTex;

		// Token: 0x040046BC RID: 18108
		public static Texture2D fieldTex;

		// Token: 0x040046BD RID: 18109
		public static Texture2D methodTex;

		// Token: 0x040046BE RID: 18110
		public static GUIStyle normal;

		// Token: 0x040046BF RID: 18111
		public static GUIStyle selected;

		// Token: 0x040046C0 RID: 18112
		public static GUIStyle ClassTypeStyle;

		// Token: 0x040046C1 RID: 18113
		public static GUIStyle ClassTypeStyle2;

		// Token: 0x040046C2 RID: 18114
		public static GUIStyle ClassTypeStyleSelected;

		// Token: 0x040046C3 RID: 18115
		public static GUIStyle ColorField;

		// Token: 0x040046C4 RID: 18116
		private static GUIStyle guistyle_0;

		// Token: 0x040046C5 RID: 18117
		private static bool bool_0;

		// Token: 0x040046C6 RID: 18118
		public static GClass1019 Info;

		// Token: 0x040046C7 RID: 18119
		public static GClass1011 Explorer;

		// Token: 0x040046C8 RID: 18120
		private static bool bool_1;

		// Token: 0x040046C9 RID: 18121
		private static Component[] component_0;
	}
}
