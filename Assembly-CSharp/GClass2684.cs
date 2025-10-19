using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x0200160E RID: 5646
public class GClass2684 : GInterface284, GInterface287
{
	// Token: 0x140002B8 RID: 696
	// (add) Token: 0x0600B2AA RID: 45738 RVA: 0x00519C0C File Offset: 0x00517E0C
	// (remove) Token: 0x0600B2AB RID: 45739 RVA: 0x00519C44 File Offset: 0x00517E44
	public event Action OnClickSubmitButtonEvent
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

	// Token: 0x140002B9 RID: 697
	// (add) Token: 0x0600B2AC RID: 45740 RVA: 0x00519C7C File Offset: 0x00517E7C
	// (remove) Token: 0x0600B2AD RID: 45741 RVA: 0x00519CB4 File Offset: 0x00517EB4
	public event Action OnClickBackButtonEvent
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

	// Token: 0x0600B2AE RID: 45742 RVA: 0x001EE7BF File Offset: 0x001EC9BF
	public GClass2684(PageViewer pageViewer)
	{
		this.PageViewer_0 = pageViewer;
	}

	// Token: 0x0600B2AF RID: 45743 RVA: 0x00519CEC File Offset: 0x00517EEC
	public void SetParameters(GStruct311 model)
	{
		this.String_0 = model.Tolerance.ToString();
	}

	// Token: 0x0600B2B0 RID: 45744 RVA: 0x00519D10 File Offset: 0x00517F10
	public bool TryToApplyParameters(out GStruct311 newModel)
	{
		newModel = default(GStruct311);
		bool result;
		try
		{
			float tolerance = Convert.ToSingle(this.String_0);
			newModel.Tolerance = tolerance;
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

	// Token: 0x0600B2B1 RID: 45745 RVA: 0x001EE7CE File Offset: 0x001EC9CE
	public void SetAsCurrent()
	{
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B2B2 RID: 45746 RVA: 0x00519D70 File Offset: 0x00517F70
	public void Show()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("APPROXIMATION PARAMETERS", this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_2)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("BAD DATA", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		if (this.Bool_3)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("SUCCSESS UPDATE DATA", this.method_7(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		this.method_0();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_1();
	}

	// Token: 0x0600B2B3 RID: 45747 RVA: 0x00519E70 File Offset: 0x00518070
	public void method_0()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Tolerance: ", this.method_3(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0, this.method_5(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2B4 RID: 45748 RVA: 0x001EE7DC File Offset: 0x001EC9DC
	public void method_1()
	{
		if (this.Bool_1)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
		}
		if (this.Bool_0)
		{
			Action action2 = this.action_1;
			if (action2 == null)
			{
				return;
			}
			action2();
		}
	}

	// Token: 0x0600B2B5 RID: 45749 RVA: 0x00519EC0 File Offset: 0x005180C0
	public GUIStyle method_2()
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

	// Token: 0x0600B2B6 RID: 45750 RVA: 0x00519F40 File Offset: 0x00518140
	public GUIStyle method_3()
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

	// Token: 0x0600B2B7 RID: 45751 RVA: 0x001EE80F File Offset: 0x001ECA0F
	public GUIStyle method_4()
	{
		return new GUIStyle(GUI.skin.toggle);
	}

	// Token: 0x0600B2B8 RID: 45752 RVA: 0x001EE820 File Offset: 0x001ECA20
	public GUIStyle method_5()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B2B9 RID: 45753 RVA: 0x00519FA0 File Offset: 0x005181A0
	public GUIStyle method_6()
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

	// Token: 0x0600B2BA RID: 45754 RVA: 0x00519FF4 File Offset: 0x005181F4
	public GUIStyle method_7()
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

	// Token: 0x04009012 RID: 36882
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x04009013 RID: 36883
	[NonSerialized]
	public string String_0;

	// Token: 0x04009014 RID: 36884
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009015 RID: 36885
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009016 RID: 36886
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009017 RID: 36887
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009018 RID: 36888
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04009019 RID: 36889
	[CompilerGenerated]
	private Action action_1;
}
