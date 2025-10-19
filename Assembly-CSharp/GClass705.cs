using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x020005C4 RID: 1476
public class GClass705
{
	// Token: 0x14000097 RID: 151
	// (add) Token: 0x06003051 RID: 12369 RVA: 0x00333210 File Offset: 0x00331410
	// (remove) Token: 0x06003052 RID: 12370 RVA: 0x00333248 File Offset: 0x00331448
	public event Action<MineDirectional> OnExplosion
	{
		[CompilerGenerated]
		add
		{
			Action<MineDirectional> action = this.action_0;
			Action<MineDirectional> action2;
			do
			{
				action2 = action;
				Action<MineDirectional> value2 = (Action<MineDirectional>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<MineDirectional>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MineDirectional> action = this.action_0;
			Action<MineDirectional> action2;
			do
			{
				action2 = action;
				Action<MineDirectional> value2 = (Action<MineDirectional>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<MineDirectional>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700081B RID: 2075
	// (get) Token: 0x06003053 RID: 12371 RVA: 0x00196AC6 File Offset: 0x00194CC6
	public List<MineDirectional> Mines
	{
		get
		{
			return MineDirectional.Mines;
		}
	}

	// Token: 0x06003054 RID: 12372 RVA: 0x00196ACD File Offset: 0x00194CCD
	public GClass705()
	{
		MineDirectional.Mines.Clear();
	}

	// Token: 0x06003055 RID: 12373 RVA: 0x00196ADF File Offset: 0x00194CDF
	public void OnMineExplosion(MineDirectional mineDirectional)
	{
		Action<MineDirectional> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(mineDirectional);
	}

	// Token: 0x06003056 RID: 12374 RVA: 0x00196AF2 File Offset: 0x00194CF2
	public IEnumerable<MineDirectional> method_0(string tag)
	{
		GClass705.Class368 @class = new GClass705.Class368(-2);
		@class.gclass705_0 = this;
		@class.string_1 = tag;
		return @class;
	}

	// Token: 0x06003057 RID: 12375 RVA: 0x00333280 File Offset: 0x00331480
	public void SetArmedState(string tag, bool state)
	{
		foreach (MineDirectional mineDirectional in this.method_0(tag))
		{
			mineDirectional.SetArmed(state);
		}
	}

	// Token: 0x04002626 RID: 9766
	[CompilerGenerated]
	private Action<MineDirectional> action_0;
}
