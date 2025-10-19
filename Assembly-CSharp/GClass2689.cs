using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x02001619 RID: 5657
public class GClass2689 : GInterface287
{
	// Token: 0x140002CE RID: 718
	// (add) Token: 0x0600B335 RID: 45877 RVA: 0x0051C064 File Offset: 0x0051A264
	// (remove) Token: 0x0600B336 RID: 45878 RVA: 0x0051C09C File Offset: 0x0051A29C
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

	// Token: 0x140002CF RID: 719
	// (add) Token: 0x0600B337 RID: 45879 RVA: 0x0051C0D4 File Offset: 0x0051A2D4
	// (remove) Token: 0x0600B338 RID: 45880 RVA: 0x0051C10C File Offset: 0x0051A30C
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

	// Token: 0x0600B339 RID: 45881 RVA: 0x001EEAEB File Offset: 0x001ECCEB
	public GClass2689(PageViewer view)
	{
		this.PageViewer_0 = view;
	}

	// Token: 0x0600B33A RID: 45882 RVA: 0x001EEAFA File Offset: 0x001ECCFA
	public void SetAsCurrent()
	{
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0600B33B RID: 45883 RVA: 0x0051C144 File Offset: 0x0051A344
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
		GUILayout.EndVertical();
		this.method_6();
	}

	// Token: 0x0600B33C RID: 45884 RVA: 0x0051C1E8 File Offset: 0x0051A3E8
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

	// Token: 0x0600B33D RID: 45885 RVA: 0x001EEB08 File Offset: 0x001ECD08
	public GUIStyle method_1()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B33E RID: 45886 RVA: 0x0051C268 File Offset: 0x0051A468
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

	// Token: 0x0600B33F RID: 45887 RVA: 0x0051C2C8 File Offset: 0x0051A4C8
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

	// Token: 0x0600B340 RID: 45888 RVA: 0x0051C31C File Offset: 0x0051A51C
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

	// Token: 0x0600B341 RID: 45889 RVA: 0x0051C370 File Offset: 0x0051A570
	public void method_5()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("DISTANCE SETTINGS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min distance to vault: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_0 = GUILayout.TextField(this.String_0 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("VAULT RESTRICTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min vault height: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_1 = GUILayout.TextField(this.String_1 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max vault height: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_2 = GUILayout.TextField(this.String_2 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min vault length: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_3 = GUILayout.TextField(this.String_3 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max vault length: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_4 = GUILayout.TextField(this.String_4 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("CLIMB RESTRICTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min climb height: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_5 = GUILayout.TextField(this.String_5 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max climb height: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_6 = GUILayout.TextField(this.String_6 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Min climb length: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_7 = GUILayout.TextField(this.String_7 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Max climb length: ", this.method_2(), Array.Empty<GUILayoutOption>());
		this.String_8 = GUILayout.TextField(this.String_8 ?? "", this.method_1(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B342 RID: 45890 RVA: 0x001EEB37 File Offset: 0x001ECD37
	public void method_6()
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

	// Token: 0x0600B343 RID: 45891 RVA: 0x0051C6B4 File Offset: 0x0051A8B4
	public void SetInitialRestrictions(GStruct315 model)
	{
		this.String_0 = model.MinDisatantToVault.ToString();
		this.String_1 = model.MinVaultHeight.ToString();
		this.String_2 = model.MaxVaultHeight.ToString();
		this.String_3 = model.MinVaultLength.ToString();
		this.String_4 = model.MaxVaultLength.ToString();
		this.String_5 = model.MinClimbHeight.ToString();
		this.String_6 = model.MaxClimbHeight.ToString();
		this.String_7 = model.MinClimbLength.ToString();
		this.String_8 = model.MaxClimbLength.ToString();
	}

	// Token: 0x0600B344 RID: 45892 RVA: 0x0051C780 File Offset: 0x0051A980
	public bool TryUpdateVaultingRestrictions(out GStruct315 model)
	{
		model = default(GStruct315);
		bool result;
		try
		{
			float minDisatantToVault = Convert.ToSingle(this.String_0);
			float minVaultHeight = Convert.ToSingle(this.String_1);
			float maxVaultHeight = Convert.ToSingle(this.String_2);
			float minVaultLength = Convert.ToSingle(this.String_3);
			float maxVaultLength = Convert.ToSingle(this.String_4);
			float minClimbHeight = Convert.ToSingle(this.String_5);
			float maxClimbHeight = Convert.ToSingle(this.String_6);
			float minClimbLength = Convert.ToSingle(this.String_7);
			float maxClimbLength = Convert.ToSingle(this.String_8);
			model.MinDisatantToVault = minDisatantToVault;
			model.MinVaultHeight = minVaultHeight;
			model.MaxVaultHeight = maxVaultHeight;
			model.MinVaultLength = minVaultLength;
			model.MaxVaultLength = maxVaultLength;
			model.MinClimbHeight = minClimbHeight;
			model.MaxClimbHeight = maxClimbHeight;
			model.MinClimbLength = minClimbLength;
			model.MaxClimbLength = maxClimbLength;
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

	// Token: 0x0400905E RID: 36958
	[NonSerialized]
	public string String_0;

	// Token: 0x0400905F RID: 36959
	[NonSerialized]
	public string String_1;

	// Token: 0x04009060 RID: 36960
	[NonSerialized]
	public string String_2;

	// Token: 0x04009061 RID: 36961
	[NonSerialized]
	public string String_3;

	// Token: 0x04009062 RID: 36962
	[NonSerialized]
	public string String_4;

	// Token: 0x04009063 RID: 36963
	[NonSerialized]
	public string String_5;

	// Token: 0x04009064 RID: 36964
	[NonSerialized]
	public string String_6;

	// Token: 0x04009065 RID: 36965
	[NonSerialized]
	public string String_7;

	// Token: 0x04009066 RID: 36966
	[NonSerialized]
	public string String_8;

	// Token: 0x04009067 RID: 36967
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009068 RID: 36968
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009069 RID: 36969
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400906A RID: 36970
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400906B RID: 36971
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x0400906C RID: 36972
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400906D RID: 36973
	[CompilerGenerated]
	private Action action_1;
}
