using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Debug.View;
using UnityEngine;

// Token: 0x0200161A RID: 5658
public class GClass2690 : GInterface287
{
	// Token: 0x140002D0 RID: 720
	// (add) Token: 0x0600B345 RID: 45893 RVA: 0x0051C884 File Offset: 0x0051AA84
	// (remove) Token: 0x0600B346 RID: 45894 RVA: 0x0051C8BC File Offset: 0x0051AABC
	public event Action OnClickShowGridOptionsButton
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

	// Token: 0x140002D1 RID: 721
	// (add) Token: 0x0600B347 RID: 45895 RVA: 0x0051C8F4 File Offset: 0x0051AAF4
	// (remove) Token: 0x0600B348 RID: 45896 RVA: 0x0051C92C File Offset: 0x0051AB2C
	public event Action OnClickShowVaultingOptionsButton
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

	// Token: 0x140002D2 RID: 722
	// (add) Token: 0x0600B349 RID: 45897 RVA: 0x0051C964 File Offset: 0x0051AB64
	// (remove) Token: 0x0600B34A RID: 45898 RVA: 0x0051C99C File Offset: 0x0051AB9C
	public event Action OnClickShowMainInfoButton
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

	// Token: 0x140002D3 RID: 723
	// (add) Token: 0x0600B34B RID: 45899 RVA: 0x0051C9D4 File Offset: 0x0051ABD4
	// (remove) Token: 0x0600B34C RID: 45900 RVA: 0x0051CA0C File Offset: 0x0051AC0C
	public event Action OnClickDiscreteSurfaceOptionsButton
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

	// Token: 0x140002D4 RID: 724
	// (add) Token: 0x0600B34D RID: 45901 RVA: 0x0051CA44 File Offset: 0x0051AC44
	// (remove) Token: 0x0600B34E RID: 45902 RVA: 0x0051CA7C File Offset: 0x0051AC7C
	public event Action OnClickAutomaticVaultingOptionsButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140002D5 RID: 725
	// (add) Token: 0x0600B34F RID: 45903 RVA: 0x0051CAB4 File Offset: 0x0051ACB4
	// (remove) Token: 0x0600B350 RID: 45904 RVA: 0x0051CAEC File Offset: 0x0051ACEC
	public event Action OnClickApproximationVaultingOptionsButton
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B351 RID: 45905 RVA: 0x001EEB6A File Offset: 0x001ECD6A
	public GClass2690(PageViewer mainView)
	{
		this.PageViewer_0 = mainView;
	}

	// Token: 0x0600B352 RID: 45906 RVA: 0x0051CB24 File Offset: 0x0051AD24
	public void Show()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("GRID OPTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("RESTRICTIONS OPTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		this.Bool_2 = GUILayout.Button("DEBUG DATA", this.method_0(), Array.Empty<GUILayoutOption>());
		this.Bool_3 = GUILayout.Button("DISCRETE SURFACE OPTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		this.Bool_4 = GUILayout.Button("AUTO VAULTING OPTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		this.Bool_5 = GUILayout.Button("APPROXIMATION OPTIONS", this.method_0(), Array.Empty<GUILayoutOption>());
		GUILayout.EndVertical();
		this.method_1();
	}

	// Token: 0x0600B353 RID: 45907 RVA: 0x0051CBF4 File Offset: 0x0051ADF4
	public GUIStyle method_0()
	{
		return new GUIStyle(GUI.skin.button)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.white
			},
			fontSize = 12,
			normal = 
			{
				background = Texture2D.grayTexture
			},
			fixedHeight = 40f
		};
	}

	// Token: 0x0600B354 RID: 45908 RVA: 0x0051CC54 File Offset: 0x0051AE54
	public void method_1()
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
			if (action2 != null)
			{
				action2();
			}
		}
		if (this.Bool_2)
		{
			Action action3 = this.action_2;
			if (action3 != null)
			{
				action3();
			}
		}
		if (this.Bool_3)
		{
			Action action4 = this.action_3;
			if (action4 != null)
			{
				action4();
			}
		}
		if (this.Bool_4)
		{
			this.action_4();
		}
		if (this.Bool_5)
		{
			this.action_5();
		}
	}

	// Token: 0x0600B355 RID: 45909 RVA: 0x001EEB79 File Offset: 0x001ECD79
	public void SetAsCurrent()
	{
		this.PageViewer_0.SetCurrentPage(this);
	}

	// Token: 0x0400906E RID: 36974
	[NonSerialized]
	public PageViewer PageViewer_0;

	// Token: 0x0400906F RID: 36975
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04009070 RID: 36976
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04009071 RID: 36977
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009072 RID: 36978
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04009073 RID: 36979
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04009074 RID: 36980
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04009075 RID: 36981
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04009076 RID: 36982
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04009077 RID: 36983
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04009078 RID: 36984
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x04009079 RID: 36985
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x0400907A RID: 36986
	[CompilerGenerated]
	private Action action_5;
}
