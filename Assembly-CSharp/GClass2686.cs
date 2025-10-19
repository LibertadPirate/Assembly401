using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x02001612 RID: 5650
public class GClass2686 : GInterface286, GInterface287
{
	// Token: 0x140002C4 RID: 708
	// (add) Token: 0x0600B2E3 RID: 45795 RVA: 0x0051AA70 File Offset: 0x00518C70
	// (remove) Token: 0x0600B2E4 RID: 45796 RVA: 0x0051AAA8 File Offset: 0x00518CA8
	public event Action OnNeedUpdateData
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002C5 RID: 709
	// (add) Token: 0x0600B2E5 RID: 45797 RVA: 0x0051AAE0 File Offset: 0x00518CE0
	// (remove) Token: 0x0600B2E6 RID: 45798 RVA: 0x0051AB18 File Offset: 0x00518D18
	public event Action OnClickSubmitButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002C6 RID: 710
	// (add) Token: 0x0600B2E7 RID: 45799 RVA: 0x0051AB50 File Offset: 0x00518D50
	// (remove) Token: 0x0600B2E8 RID: 45800 RVA: 0x0051AB88 File Offset: 0x00518D88
	public event Action OnClickBackButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B2E9 RID: 45801 RVA: 0x001EE8AC File Offset: 0x001ECAAC
	public GClass2686(PageViewer mainView)
	{
		this.PageViewer_0 = mainView;
	}

	// Token: 0x0600B2EA RID: 45802 RVA: 0x001EE8BB File Offset: 0x001ECABB
	public void SetAsCurrent()
	{
		this.Bool_3 = false;
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B2EB RID: 45803 RVA: 0x0051ABC0 File Offset: 0x00518DC0
	public void Show()
	{
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_2)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("BAD DATA", this.method_4(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		if (this.Bool_3)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("SUCCSESS UPDATE DATA", this.method_3(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.method_5();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_7();
	}

	// Token: 0x0600B2EC RID: 45804 RVA: 0x0051ACB0 File Offset: 0x00518EB0
	public GUIStyle method_0()
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.normal.textColor = Color.blue;
		guistyle.fontSize = 14;
		guistyle.fontStyle = FontStyle.Bold;
		guistyle.alignment = TextAnchor.MiddleCenter;
		guistyle.padding = new RectOffset(5, 5, 5, 5);
		guistyle.margin = new RectOffset(0, 0, 5, 5);
		guistyle.normal.background = Texture2D.whiteTexture;
		guistyle.normal.background.Apply();
		return guistyle;
	}

	// Token: 0x0600B2ED RID: 45805 RVA: 0x001EE8D0 File Offset: 0x001ECAD0
	public GUIStyle method_1()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B2EE RID: 45806 RVA: 0x0051AD30 File Offset: 0x00518F30
	public GUIStyle method_2()
	{
		return new GUIStyle(GUI.skin.label)
		{
			normal = 
			{
				textColor = Color.white
			},
			fontSize = 10,
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.UpperLeft,
			padding = new RectOffset(5, 5, 5, 5),
			margin = new RectOffset(0, 0, 5, 5)
		};
	}

	// Token: 0x0600B2EF RID: 45807 RVA: 0x0051AD90 File Offset: 0x00518F90
	public GUIStyle method_3()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.green
			},
			fontSize = 12,
			normal = 
			{
				background = Texture2D.grayTexture
			}
		};
	}

	// Token: 0x0600B2F0 RID: 45808 RVA: 0x0051ADE4 File Offset: 0x00518FE4
	public GUIStyle method_4()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.red,
				background = Texture2D.grayTexture
			},
			fontSize = 12
		};
	}

	// Token: 0x0600B2F1 RID: 45809 RVA: 0x0051AE38 File Offset: 0x00519038
	public void method_5()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("DISCRETE SURFACE PARAMETERS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max height offset: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Slope threshold: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_1 = GUILayout.TextField(this.String_1 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Rectangle threshold: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_2 = GUILayout.TextField(this.String_2 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2F2 RID: 45810 RVA: 0x0051AF44 File Offset: 0x00519144
	public void method_6(float distance, float height, float length, string type)
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("DISCRETE SURFACE ELEMENT", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Distance: ", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("{0}", distance), this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Height: ", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("{0}", height), this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Length: ", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.Label(string.Format("{0}", length), this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Type: ", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.Label(type ?? "", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2F3 RID: 45811 RVA: 0x001EE8FF File Offset: 0x001ECAFF
	public void method_7()
	{
		if (this.Bool_0)
		{
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
		}
		if (this.Bool_1)
		{
			Action action2 = this.action_2;
			if (action2 == null)
			{
				return;
			}
			action2();
		}
	}

	// Token: 0x0600B2F4 RID: 45812 RVA: 0x0051B080 File Offset: 0x00519280
	public void SetParameters(GStruct313 model)
	{
		this.String_0 = model.MaxHeightOffset.ToString();
		this.String_1 = model.SlopedThreshold.ToString();
		this.String_2 = model.RectangleThreshold.ToString();
	}

	// Token: 0x0600B2F5 RID: 45813 RVA: 0x0051B0CC File Offset: 0x005192CC
	public bool TryUpdateGridOptions(out GStruct313 model)
	{
		model = default(GStruct313);
		bool result;
		try
		{
			float maxHeightOffset = Convert.ToSingle(this.String_0);
			float slopedThreshold = Convert.ToSingle(this.String_1);
			float rectangleThreshold = Convert.ToSingle(this.String_2);
			model.MaxHeightOffset = maxHeightOffset;
			model.SlopedThreshold = slopedThreshold;
			model.RectangleThreshold = rectangleThreshold;
			this.Bool_2 = false;
			this.Bool_3 = true;
			result = true;
		}
		catch
		{
			this.Bool_2 = true;
			this.Bool_3 = false;
			result = false;
		}
		return result;
	}

	// Token: 0x0400902F RID: 36911
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x04009030 RID: 36912
	[NonSerialized]
	public string String_0;

	// Token: 0x04009031 RID: 36913
	[NonSerialized]
	public string String_1;

	// Token: 0x04009032 RID: 36914
	[NonSerialized]
	public string String_2;

	// Token: 0x04009033 RID: 36915
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009034 RID: 36916
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009035 RID: 36917
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009036 RID: 36918
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009037 RID: 36919
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04009038 RID: 36920
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04009039 RID: 36921
	[CompilerGenerated]
	private Action action_2;
}
