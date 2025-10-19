using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x0200162D RID: 5677
public class GClass2699 : GInterface289
{
	// Token: 0x140002DF RID: 735
	// (add) Token: 0x0600B3FA RID: 46074 RVA: 0x0051DB94 File Offset: 0x0051BD94
	// (remove) Token: 0x0600B3FB RID: 46075 RVA: 0x0051DBCC File Offset: 0x0051BDCC
	public event Action OnClickGridOptionsButton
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

	// Token: 0x140002E0 RID: 736
	// (add) Token: 0x0600B3FC RID: 46076 RVA: 0x0051DC04 File Offset: 0x0051BE04
	// (remove) Token: 0x0600B3FD RID: 46077 RVA: 0x0051DC3C File Offset: 0x0051BE3C
	public event Action OnClickVaultingOptionsButton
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

	// Token: 0x140002E1 RID: 737
	// (add) Token: 0x0600B3FE RID: 46078 RVA: 0x0051DC74 File Offset: 0x0051BE74
	// (remove) Token: 0x0600B3FF RID: 46079 RVA: 0x0051DCAC File Offset: 0x0051BEAC
	public event Action OnClickMainInfoButton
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

	// Token: 0x140002E2 RID: 738
	// (add) Token: 0x0600B400 RID: 46080 RVA: 0x0051DCE4 File Offset: 0x0051BEE4
	// (remove) Token: 0x0600B401 RID: 46081 RVA: 0x0051DD1C File Offset: 0x0051BF1C
	public event Action OnClickDiscreteSurfaceButton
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

	// Token: 0x140002E3 RID: 739
	// (add) Token: 0x0600B402 RID: 46082 RVA: 0x0051DD54 File Offset: 0x0051BF54
	// (remove) Token: 0x0600B403 RID: 46083 RVA: 0x0051DD8C File Offset: 0x0051BF8C
	public event Action OnClickAutoVaultingButton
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

	// Token: 0x140002E4 RID: 740
	// (add) Token: 0x0600B404 RID: 46084 RVA: 0x0051DDC4 File Offset: 0x0051BFC4
	// (remove) Token: 0x0600B405 RID: 46085 RVA: 0x0051DDFC File Offset: 0x0051BFFC
	public event Action OnClickApproximationVaultingButton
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

	// Token: 0x0600B406 RID: 46086 RVA: 0x001EF1C0 File Offset: 0x001ED3C0
	public GClass2699(GClass2690 startPageView)
	{
		this.Gclass2690_0 = startPageView;
		this.method_0();
	}

	// Token: 0x0600B407 RID: 46087 RVA: 0x0051DE34 File Offset: 0x0051C034
	public ~GClass2699()
	{
		this.method_1();
	}

	// Token: 0x0600B408 RID: 46088 RVA: 0x0051DE60 File Offset: 0x0051C060
	public void method_0()
	{
		this.Gclass2690_0.OnClickShowGridOptionsButton += this.method_2;
		this.Gclass2690_0.OnClickShowVaultingOptionsButton += this.method_3;
		this.Gclass2690_0.OnClickShowMainInfoButton += this.method_4;
		this.Gclass2690_0.OnClickDiscreteSurfaceOptionsButton += this.method_5;
		this.Gclass2690_0.OnClickAutomaticVaultingOptionsButton += this.method_6;
		this.Gclass2690_0.OnClickApproximationVaultingOptionsButton += this.method_7;
	}

	// Token: 0x0600B409 RID: 46089 RVA: 0x0051DEF8 File Offset: 0x0051C0F8
	public void method_1()
	{
		this.Gclass2690_0.OnClickShowGridOptionsButton -= this.method_2;
		this.Gclass2690_0.OnClickShowVaultingOptionsButton -= this.method_3;
		this.Gclass2690_0.OnClickShowMainInfoButton -= this.method_4;
		this.Gclass2690_0.OnClickDiscreteSurfaceOptionsButton -= this.method_5;
		this.Gclass2690_0.OnClickAutomaticVaultingOptionsButton -= this.method_6;
		this.Gclass2690_0.OnClickApproximationVaultingOptionsButton -= this.method_7;
	}

	// Token: 0x0600B40A RID: 46090 RVA: 0x001EF1D5 File Offset: 0x001ED3D5
	public void method_2()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B40B RID: 46091 RVA: 0x001EF1E7 File Offset: 0x001ED3E7
	public void method_3()
	{
		Action action = this.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B40C RID: 46092 RVA: 0x001EF1F9 File Offset: 0x001ED3F9
	public void method_4()
	{
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B40D RID: 46093 RVA: 0x001EF20B File Offset: 0x001ED40B
	public void method_5()
	{
		Action action = this.action_3;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B40E RID: 46094 RVA: 0x001EF21D File Offset: 0x001ED41D
	public void method_6()
	{
		Action action = this.action_4;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B40F RID: 46095 RVA: 0x001EF22F File Offset: 0x001ED42F
	public void method_7()
	{
		Action action = this.action_5;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600B410 RID: 46096 RVA: 0x001EF241 File Offset: 0x001ED441
	public void SetAsCurrent()
	{
		this.Gclass2690_0.SetAsCurrent();
	}

	// Token: 0x040090C7 RID: 37063
	[NonSerialized]
	public GClass2690 Gclass2690_0;

	// Token: 0x040090C8 RID: 37064
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040090C9 RID: 37065
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x040090CA RID: 37066
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x040090CB RID: 37067
	[CompilerGenerated]
	private Action action_3;

	// Token: 0x040090CC RID: 37068
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x040090CD RID: 37069
	[CompilerGenerated]
	private Action action_5;
}
