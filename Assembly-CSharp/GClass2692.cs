using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Vaulting.Models;

// Token: 0x02001624 RID: 5668
public class GClass2692
{
	// Token: 0x140002D6 RID: 726
	// (add) Token: 0x0600B3AF RID: 45999 RVA: 0x0051CCEC File Offset: 0x0051AEEC
	// (remove) Token: 0x0600B3B0 RID: 46000 RVA: 0x0051CD24 File Offset: 0x0051AF24
	public event Action OnClickBackButtonEvent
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

	// Token: 0x0600B3B1 RID: 46001 RVA: 0x001EEE7B File Offset: 0x001ED07B
	public GClass2692(GInterface284 view, ISurfaceApproximatorModelDebug model)
	{
		this.Ginterface284_0 = view;
		this.IsurfaceApproximatorModelDebug_0 = model;
		this.method_0();
		this.method_2();
	}

	// Token: 0x0600B3B2 RID: 46002 RVA: 0x0051CD5C File Offset: 0x0051AF5C
	public ~GClass2692()
	{
		this.method_1();
	}

	// Token: 0x0600B3B3 RID: 46003 RVA: 0x001EEE9D File Offset: 0x001ED09D
	public void method_0()
	{
		this.Ginterface284_0.OnClickBackButtonEvent += this.method_4;
		this.Ginterface284_0.OnClickSubmitButtonEvent += this.method_3;
	}

	// Token: 0x0600B3B4 RID: 46004 RVA: 0x001EEECD File Offset: 0x001ED0CD
	public void method_1()
	{
		this.Ginterface284_0.OnClickBackButtonEvent -= this.method_4;
		this.Ginterface284_0.OnClickSubmitButtonEvent -= this.method_3;
	}

	// Token: 0x0600B3B5 RID: 46005 RVA: 0x001EEEFD File Offset: 0x001ED0FD
	public void SetAsCurrent()
	{
		this.Ginterface284_0.SetAsCurrent();
	}

	// Token: 0x0600B3B6 RID: 46006 RVA: 0x0051CD88 File Offset: 0x0051AF88
	public void method_2()
	{
		GStruct311 parameters = new GStruct311
		{
			Tolerance = this.IsurfaceApproximatorModelDebug_0.Tolerance
		};
		this.Ginterface284_0.SetParameters(parameters);
	}

	// Token: 0x0600B3B7 RID: 46007 RVA: 0x0051CDC0 File Offset: 0x0051AFC0
	public void method_3()
	{
		GStruct311 gstruct;
		if (!this.Ginterface284_0.TryToApplyParameters(out gstruct))
		{
			return;
		}
		this.IsurfaceApproximatorModelDebug_0.Tolerance = gstruct.Tolerance;
	}

	// Token: 0x0600B3B8 RID: 46008 RVA: 0x001EEF0A File Offset: 0x001ED10A
	public void method_4()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x040090A7 RID: 37031
	[NonSerialized]
	public GInterface284 Ginterface284_0;

	// Token: 0x040090A8 RID: 37032
	[NonSerialized]
	public ISurfaceApproximatorModelDebug IsurfaceApproximatorModelDebug_0;

	// Token: 0x040090A9 RID: 37033
	[CompilerGenerated]
	private Action action_0;
}
