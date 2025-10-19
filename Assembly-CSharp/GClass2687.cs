using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x02001614 RID: 5652
public class GClass2687 : GInterface287
{
	// Token: 0x140002CA RID: 714
	// (add) Token: 0x0600B2FE RID: 45822 RVA: 0x0051B150 File Offset: 0x00519350
	// (remove) Token: 0x0600B2FF RID: 45823 RVA: 0x0051B188 File Offset: 0x00519388
	public event Action OnClickSubmitButton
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

	// Token: 0x140002CB RID: 715
	// (add) Token: 0x0600B300 RID: 45824 RVA: 0x0051B1C0 File Offset: 0x005193C0
	// (remove) Token: 0x0600B301 RID: 45825 RVA: 0x0051B1F8 File Offset: 0x005193F8
	public event Action OnClickBackButton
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

	// Token: 0x0600B302 RID: 45826 RVA: 0x001EE932 File Offset: 0x001ECB32
	public GClass2687(PageViewer view)
	{
		this.PageViewer_0 = view;
	}

	// Token: 0x0600B303 RID: 45827 RVA: 0x001EE941 File Offset: 0x001ECB41
	public void SetAsCurrent()
	{
		this.Bool_3 = false;
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B304 RID: 45828 RVA: 0x0051B230 File Offset: 0x00519430
	public void Show()
	{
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
		this.method_6();
		this.method_7();
		this.method_8();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_9();
	}

	// Token: 0x0600B305 RID: 45829 RVA: 0x0051B320 File Offset: 0x00519520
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

	// Token: 0x0600B306 RID: 45830 RVA: 0x001EE956 File Offset: 0x001ECB56
	public GUIStyle method_1()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B307 RID: 45831 RVA: 0x0051B3A0 File Offset: 0x005195A0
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

	// Token: 0x0600B308 RID: 45832 RVA: 0x0051B400 File Offset: 0x00519600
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

	// Token: 0x0600B309 RID: 45833 RVA: 0x0051B454 File Offset: 0x00519654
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

	// Token: 0x0600B30A RID: 45834 RVA: 0x0051B4A8 File Offset: 0x005196A8
	public void method_5()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GRID SIZE SETTINGS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GridSizeX: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GridSizeY: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_1 = GUILayout.TextField(this.String_1 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GridSizeZ: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_2 = GUILayout.TextField(this.String_2 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B30B RID: 45835 RVA: 0x0051B5B4 File Offset: 0x005197B4
	public void method_6()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GRID STEPPING SETTINGS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SteppingX: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_3 = GUILayout.TextField(this.String_3 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SteppingY: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_4 = GUILayout.TextField(this.String_4 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("SteppingZ: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_5 = GUILayout.TextField(this.String_5 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B30C RID: 45836 RVA: 0x0051B6C0 File Offset: 0x005198C0
	public void method_7()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("GRID OFFSET SETTINGS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("OffsetX: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_6 = GUILayout.TextField(this.String_6 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("OffsetY: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_7 = GUILayout.TextField(this.String_7 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("OffsetZ: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_8 = GUILayout.TextField(this.String_8 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B30D RID: 45837 RVA: 0x0051B7CC File Offset: 0x005199CC
	public void method_8()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("DYNAMIC GRID SETTINGS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Offset factor: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_9 = GUILayout.TextField(this.String_9 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B30E RID: 45838 RVA: 0x001EE985 File Offset: 0x001ECB85
	public void method_9()
	{
		if (this.Bool_0)
		{
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
		}
		if (this.Bool_1)
		{
			Action action2 = this.action_1;
			if (action2 == null)
			{
				return;
			}
			action2();
		}
	}

	// Token: 0x0600B30F RID: 45839 RVA: 0x0051B848 File Offset: 0x00519A48
	public void SetInitialParameters(GStruct314 model)
	{
		this.String_0 = model.GridSizeX.ToString();
		this.String_1 = model.GridSizeY.ToString();
		this.String_2 = model.GridSizeZ.ToString();
		this.String_3 = model.SteppingLengthX.ToString();
		this.String_4 = model.SteppingLengthY.ToString();
		this.String_5 = model.SteppingLengthZ.ToString();
		this.String_6 = model.GridOffsetX.ToString();
		this.String_7 = model.GridOffsetY.ToString();
		this.String_8 = model.GridOffsetZ.ToString();
		this.String_9 = model.OffsetFactor.ToString();
	}

	// Token: 0x0600B310 RID: 45840 RVA: 0x0051B928 File Offset: 0x00519B28
	public bool TryUpdateGridOptions(out GStruct314 model)
	{
		model = default(GStruct314);
		bool result;
		try
		{
			float gridSizeX = Convert.ToSingle(this.String_0);
			float gridSizeY = Convert.ToSingle(this.String_1);
			float gridSizeZ = Convert.ToSingle(this.String_2);
			float steppingLengthX = Convert.ToSingle(this.String_3);
			float steppingLengthY = Convert.ToSingle(this.String_4);
			float steppingLengthZ = Convert.ToSingle(this.String_5);
			float gridOffsetX = Convert.ToSingle(this.String_6);
			float gridOffsetY = Convert.ToSingle(this.String_7);
			float gridOffsetZ = Convert.ToSingle(this.String_8);
			float offsetFactor = Convert.ToSingle(this.String_9);
			model.GridSizeX = gridSizeX;
			model.GridSizeY = gridSizeY;
			model.GridSizeZ = gridSizeZ;
			model.SteppingLengthX = steppingLengthX;
			model.SteppingLengthY = steppingLengthY;
			model.SteppingLengthZ = steppingLengthZ;
			model.GridOffsetX = gridOffsetX;
			model.GridOffsetY = gridOffsetY;
			model.GridOffsetZ = gridOffsetZ;
			model.OffsetFactor = offsetFactor;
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

	// Token: 0x0400903A RID: 36922
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x0400903B RID: 36923
	[NonSerialized]
	public string String_0;

	// Token: 0x0400903C RID: 36924
	[NonSerialized]
	public string String_1;

	// Token: 0x0400903D RID: 36925
	[NonSerialized]
	public string String_2;

	// Token: 0x0400903E RID: 36926
	[NonSerialized]
	public string String_3;

	// Token: 0x0400903F RID: 36927
	[NonSerialized]
	public string String_4;

	// Token: 0x04009040 RID: 36928
	[NonSerialized]
	public string String_5;

	// Token: 0x04009041 RID: 36929
	[NonSerialized]
	public string String_6;

	// Token: 0x04009042 RID: 36930
	[NonSerialized]
	public string String_7;

	// Token: 0x04009043 RID: 36931
	[NonSerialized]
	public string String_8;

	// Token: 0x04009044 RID: 36932
	[NonSerialized]
	public string String_9;

	// Token: 0x04009045 RID: 36933
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009046 RID: 36934
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009047 RID: 36935
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009048 RID: 36936
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009049 RID: 36937
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400904A RID: 36938
	[CompilerGenerated]
	private Action action_1;
}
