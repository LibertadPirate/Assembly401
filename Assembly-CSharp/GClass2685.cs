using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x02001610 RID: 5648
public class GClass2685 : GInterface285, GInterface287
{
	// Token: 0x140002BC RID: 700
	// (add) Token: 0x0600B2C1 RID: 45761 RVA: 0x0051A048 File Offset: 0x00518248
	// (remove) Token: 0x0600B2C2 RID: 45762 RVA: 0x0051A080 File Offset: 0x00518280
	public event Action<bool> OnClickAutomaticVaultToggle
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002BD RID: 701
	// (add) Token: 0x0600B2C3 RID: 45763 RVA: 0x0051A0B8 File Offset: 0x005182B8
	// (remove) Token: 0x0600B2C4 RID: 45764 RVA: 0x0051A0F0 File Offset: 0x005182F0
	public event Action<bool> OnClickAutomaticClimbToggle
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002BE RID: 702
	// (add) Token: 0x0600B2C5 RID: 45765 RVA: 0x0051A128 File Offset: 0x00518328
	// (remove) Token: 0x0600B2C6 RID: 45766 RVA: 0x0051A160 File Offset: 0x00518360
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

	// Token: 0x140002BF RID: 703
	// (add) Token: 0x0600B2C7 RID: 45767 RVA: 0x0051A198 File Offset: 0x00518398
	// (remove) Token: 0x0600B2C8 RID: 45768 RVA: 0x0051A1D0 File Offset: 0x005183D0
	public event Action OnClickSublitButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B2C9 RID: 45769 RVA: 0x001EE84F File Offset: 0x001ECA4F
	public GClass2685(PageViewer pageViewer)
	{
		this.PageViewer_0 = pageViewer;
	}

	// Token: 0x0600B2CA RID: 45770 RVA: 0x001EE85E File Offset: 0x001ECA5E
	public void SetAsCurrent()
	{
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B2CB RID: 45771 RVA: 0x0051A208 File Offset: 0x00518408
	public void Show()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.method_6();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_7 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_10();
	}

	// Token: 0x0600B2CC RID: 45772 RVA: 0x0051A260 File Offset: 0x00518460
	public void SetParameters(GStruct312 model)
	{
		this.String_0 = model.MinVaultHeight.ToString();
		this.String_1 = model.MaxVaultHeight.ToString();
		this.String_2 = model.MinVaultLength.ToString();
		this.String_3 = model.MaxVaultLength.ToString();
		this.String_4 = model.MinClimbHeight.ToString();
		this.String_5 = model.MaxClimbHeight.ToString();
		this.String_6 = model.MinClimbLength.ToString();
		this.String_7 = model.MaxClimbLength.ToString();
		this.Bool_0 = model.IsEnableAutoVault;
		this.Bool_1 = model.IsEnableAutoClimb;
	}

	// Token: 0x0600B2CD RID: 45773 RVA: 0x0051A330 File Offset: 0x00518530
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

	// Token: 0x0600B2CE RID: 45774 RVA: 0x0051A3B0 File Offset: 0x005185B0
	public GUIStyle method_1()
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

	// Token: 0x0600B2CF RID: 45775 RVA: 0x001EE86C File Offset: 0x001ECA6C
	public GUIStyle method_2()
	{
		return new GUIStyle(GUI.skin.toggle);
	}

	// Token: 0x0600B2D0 RID: 45776 RVA: 0x001EE87D File Offset: 0x001ECA7D
	public GUIStyle method_3()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B2D1 RID: 45777 RVA: 0x0051A410 File Offset: 0x00518610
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

	// Token: 0x0600B2D2 RID: 45778 RVA: 0x0051A464 File Offset: 0x00518664
	public GUIStyle method_5()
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

	// Token: 0x0600B2D3 RID: 45779 RVA: 0x0051A4B8 File Offset: 0x005186B8
	public void method_6()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("AUTOMATIC VAULTING PARAMETERS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_4)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("BAD DATA", this.method_4(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		if (this.Bool_5)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("SUCCSESS UPDATE DATA", this.method_5(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		this.method_7();
		this.method_8();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_6 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		this.method_9();
	}

	// Token: 0x0600B2D4 RID: 45780 RVA: 0x0051A590 File Offset: 0x00518790
	public void method_7()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("AUTOMATIC VAULT RESTRICTIONS", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min vault height: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max vault height: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_1 = GUILayout.TextField(this.String_1, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min vault length: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_2 = GUILayout.TextField(this.String_2, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max vault length: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_3 = GUILayout.TextField(this.String_3, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2D5 RID: 45781 RVA: 0x0051A6C4 File Offset: 0x005188C4
	public void method_8()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("AUTOMATIC CLIMB RESTRICTIONS", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min climb height: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_4 = GUILayout.TextField(this.String_4, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max climb height: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_5 = GUILayout.TextField(this.String_5, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min climb length: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_6 = GUILayout.TextField(this.String_6, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max climb length: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.String_7 = GUILayout.TextField(this.String_7, this.method_3(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2D6 RID: 45782 RVA: 0x0051A7F8 File Offset: 0x005189F8
	public void method_9()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("AUTOMATIC VAULTING TOGGLES", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Enable automatic vault: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Toggle(this.Bool_0, string.Empty, this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Enable automatic climb: ", this.method_1(), Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Toggle(this.Bool_1, string.Empty, this.method_2(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B2D7 RID: 45783 RVA: 0x0051A8B4 File Offset: 0x00518AB4
	public bool TryUpdateGridOptions(out GStruct312 model)
	{
		model = default(GStruct312);
		bool result;
		try
		{
			float minVaultHeight = Convert.ToSingle(this.String_0);
			float maxVaultHeight = Convert.ToSingle(this.String_1);
			float minVaultLength = Convert.ToSingle(this.String_2);
			float maxVaultLength = Convert.ToSingle(this.String_3);
			float minClimbHeight = Convert.ToSingle(this.String_4);
			float maxClimbHeight = Convert.ToSingle(this.String_5);
			float minClimbLength = Convert.ToSingle(this.String_6);
			float maxClimbLength = Convert.ToSingle(this.String_7);
			model.MinVaultHeight = minVaultHeight;
			model.MaxVaultHeight = maxVaultHeight;
			model.MinVaultLength = minVaultLength;
			model.MaxVaultLength = maxVaultLength;
			model.MinClimbHeight = minClimbHeight;
			model.MaxClimbHeight = maxClimbHeight;
			model.MinClimbLength = minClimbLength;
			model.MaxClimbLength = maxClimbLength;
			model.IsEnableAutoVault = this.Bool_0;
			model.IsEnableAutoClimb = this.Bool_1;
			this.Bool_2 = this.Bool_0;
			this.Bool_3 = this.Bool_1;
			this.Bool_4 = false;
			this.Bool_5 = true;
			result = true;
		}
		catch
		{
			this.Bool_4 = true;
			this.Bool_5 = false;
			result = false;
		}
		return result;
	}

	// Token: 0x0600B2D8 RID: 45784 RVA: 0x0051A9D4 File Offset: 0x00518BD4
	public void method_10()
	{
		if (this.Bool_7)
		{
			Action action = this.action_2;
			if (action != null)
			{
				action();
			}
		}
		if (this.Bool_6)
		{
			this.action_3();
		}
		if (this.Bool_0 != this.Bool_2)
		{
			Action<bool> action2 = this.action_0;
			if (action2 != null)
			{
				action2(this.Bool_0);
			}
			this.Bool_2 = this.Bool_0;
		}
		if (this.Bool_1 != this.Bool_3)
		{
			Action<bool> action3 = this.action_1;
			if (action3 != null)
			{
				action3(this.Bool_1);
			}
			this.Bool_3 = this.Bool_1;
		}
	}

	// Token: 0x0400901A RID: 36890
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x0400901B RID: 36891
	[NonSerialized]
	public string String_0;

	// Token: 0x0400901C RID: 36892
	[NonSerialized]
	public string String_1;

	// Token: 0x0400901D RID: 36893
	[NonSerialized]
	public string String_2;

	// Token: 0x0400901E RID: 36894
	[NonSerialized]
	public string String_3;

	// Token: 0x0400901F RID: 36895
	[NonSerialized]
	public string String_4;

	// Token: 0x04009020 RID: 36896
	[NonSerialized]
	public string String_5;

	// Token: 0x04009021 RID: 36897
	[NonSerialized]
	public string String_6;

	// Token: 0x04009022 RID: 36898
	[NonSerialized]
	public string String_7;

	// Token: 0x04009023 RID: 36899
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009024 RID: 36900
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009025 RID: 36901
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009026 RID: 36902
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009027 RID: 36903
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04009028 RID: 36904
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04009029 RID: 36905
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x0400902A RID: 36906
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x0400902B RID: 36907
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x0400902C RID: 36908
	[CompilerGenerated]
	private Action<bool> action_1;

	// Token: 0x0400902D RID: 36909
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400902E RID: 36910
	[CompilerGenerated]
	private Action action_3;
}
