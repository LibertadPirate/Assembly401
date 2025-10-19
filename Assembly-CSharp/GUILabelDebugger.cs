using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000566 RID: 1382
public class GUILabelDebugger : MonoBehaviour
{
	// Token: 0x1700079C RID: 1948
	// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x00327C80 File Offset: 0x00325E80
	public static GUILabelDebugger GUILabelDebugger_0
	{
		get
		{
			if (GUILabelDebugger.guilabelDebugger_0 == null)
			{
				GUILabelDebugger.guilabelDebugger_0 = GClass870.FindUnityObjectOfType<GUILabelDebugger>();
				if (GUILabelDebugger.guilabelDebugger_0 == null)
				{
					GUILabelDebugger.guilabelDebugger_0 = new GameObject(typeof(GUILabelDebugger).ToString()).AddComponent<GUILabelDebugger>();
					UnityEngine.Object.DontDestroyOnLoad(GUILabelDebugger.guilabelDebugger_0);
				}
			}
			return GUILabelDebugger.guilabelDebugger_0;
		}
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x001946F7 File Offset: 0x001928F7
	[Conditional("DEBUG")]
	public static void ShowLabel(string labelName, object msg)
	{
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x001946F9 File Offset: 0x001928F9
	[Conditional("DEBUG")]
	public static void ShowLabelContrasted(string labelName, object msg)
	{
	}

	// Token: 0x06002CB7 RID: 11447 RVA: 0x00327CE0 File Offset: 0x00325EE0
	[Conditional("DEBUG")]
	public static void ShowLabel(string labelName, object msg, Color color, bool withWhiteBack = false)
	{
		Dictionary<string, GUILabelDebugger.Class330> dictionary = GUILabelDebugger.GUILabelDebugger_0.dictionary_0;
		List<GUILabelDebugger.Class330> list = GUILabelDebugger.GUILabelDebugger_0.list_0;
		GUILabelDebugger.Class330 @class;
		if (dictionary.TryGetValue(labelName, out @class))
		{
			if (msg != null)
			{
				@class.Set(msg, color);
				return;
			}
			list.Remove(@class);
			dictionary.Remove(labelName);
			return;
		}
		else
		{
			if (msg == null)
			{
				return;
			}
			GUILabelDebugger.Class330 class2 = new GUILabelDebugger.Class330(labelName, msg.ToString(), color, withWhiteBack);
			dictionary[labelName] = class2;
			list.Add(class2);
			return;
		}
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x001946FB File Offset: 0x001928FB
	public void Start()
	{
		if (GUILabelDebugger.guilabelDebugger_0 == null)
		{
			GUILabelDebugger.guilabelDebugger_0 = this;
			UnityEngine.Object.DontDestroyOnLoad(this);
			return;
		}
		if (this != GUILabelDebugger.guilabelDebugger_0)
		{
			UnityEngine.Object.DestroyImmediate(this);
		}
	}

	// Token: 0x06002CB9 RID: 11449 RVA: 0x00327D50 File Offset: 0x00325F50
	public void OnGUI()
	{
		for (int i = 0; i < this.list_0.Count; i++)
		{
			this.list_0[i].Show();
		}
	}

	// Token: 0x040023C8 RID: 9160
	private static GUILabelDebugger guilabelDebugger_0;

	// Token: 0x040023C9 RID: 9161
	private readonly List<GUILabelDebugger.Class330> list_0 = new List<GUILabelDebugger.Class330>(30);

	// Token: 0x040023CA RID: 9162
	private readonly Dictionary<string, GUILabelDebugger.Class330> dictionary_0 = new Dictionary<string, GUILabelDebugger.Class330>();

	// Token: 0x02002346 RID: 9030
	public class Class330
	{
		// Token: 0x06011058 RID: 69720 RVA: 0x0064CF3C File Offset: 0x0064B13C
		public Class330(string name, string text, Color color, bool withWhiteBack)
		{
			this.String_1 = name;
			this.String_2 = text;
			this.Color_0 = color;
			if (withWhiteBack)
			{
				this.Guistyle_0 = new GUIStyle
				{
					normal = 
					{
						background = Texture2D.whiteTexture,
						textColor = this.Color_0
					},
					fixedHeight = 22f
				};
			}
			else
			{
				this.Guistyle_0 = GUIStyle.none;
			}
			this.String_0 = "{0} {1}";
		}

		// Token: 0x06011059 RID: 69721 RVA: 0x0064CFB8 File Offset: 0x0064B1B8
		public void Show()
		{
			GUI.color = this.Color_0;
			GUILayout.BeginHorizontal(this.Guistyle_0, Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(this.String_0, this.String_1, this.String_2), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}

		// Token: 0x0601105A RID: 69722 RVA: 0x002311D7 File Offset: 0x0022F3D7
		public void Set(object msg, Color color)
		{
			this.Color_0 = color;
			this.String_2 = msg.ToString();
		}

		// Token: 0x0400D39A RID: 54170
		[NonSerialized]
		public string String_0;

		// Token: 0x0400D39B RID: 54171
		[NonSerialized]
		public string String_1;

		// Token: 0x0400D39C RID: 54172
		[NonSerialized]
		public GUIStyle Guistyle_0;

		// Token: 0x0400D39D RID: 54173
		[NonSerialized]
		public Color Color_0;

		// Token: 0x0400D39E RID: 54174
		[NonSerialized]
		public string String_2;
	}
}
