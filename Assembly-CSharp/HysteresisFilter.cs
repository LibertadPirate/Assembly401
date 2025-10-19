using System;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x02000785 RID: 1925
public class HysteresisFilter : MonoBehaviour
{
	// Token: 0x140000CA RID: 202
	// (add) Token: 0x06003FE1 RID: 16353 RVA: 0x0036B8C0 File Offset: 0x00369AC0
	// (remove) Token: 0x06003FE2 RID: 16354 RVA: 0x0036B8F8 File Offset: 0x00369AF8
	public event Action<bool, bool> OnEnd
	{
		[CompilerGenerated]
		add
		{
			Action<bool, bool> action = this.action_0;
			Action<bool, bool> action2;
			do
			{
				action2 = action;
				Action<bool, bool> value2 = (Action<bool, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool, bool> action = this.action_0;
			Action<bool, bool> action2;
			do
			{
				action2 = action;
				Action<bool, bool> value2 = (Action<bool, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170009F8 RID: 2552
	// (get) Token: 0x06003FE3 RID: 16355 RVA: 0x001A227C File Offset: 0x001A047C
	public bool Direction
	{
		get
		{
			return this.bool_0;
		}
	}

	// Token: 0x140000CB RID: 203
	// (add) Token: 0x06003FE4 RID: 16356 RVA: 0x0036B930 File Offset: 0x00369B30
	// (remove) Token: 0x06003FE5 RID: 16357 RVA: 0x0036B968 File Offset: 0x00369B68
	public event Action<float> OnValueChanged
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_2;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_2;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06003FE6 RID: 16358 RVA: 0x001A2284 File Offset: 0x001A0484
	public void Init(Action<float> action)
	{
		this.action_1 = action;
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x001A228D File Offset: 0x001A048D
	public void OnEnable()
	{
		Action<bool, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(true, this.bool_0);
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x001A22A6 File Offset: 0x001A04A6
	public void OnDisable()
	{
		Action<bool, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(false, this.bool_0);
	}

	// Token: 0x06003FE9 RID: 16361 RVA: 0x001A22BF File Offset: 0x001A04BF
	public void Deinit()
	{
		if (this == null)
		{
			return;
		}
		this.action_1 = null;
		base.enabled = false;
	}

	// Token: 0x06003FEA RID: 16362 RVA: 0x0036B9A0 File Offset: 0x00369BA0
	public void Set(bool isOn, bool initial)
	{
		this.bool_0 = isOn;
		if (initial)
		{
			this.float_0 = (isOn ? this.Forward.GetDuration() : 0f);
			this.float_2 = (isOn ? this.Forward.Evaluate(this.float_0) : this.Backward.Evaluate(this.float_0));
			this.action_1(this.float_2);
			Action<float> action = this.action_2;
			if (action != null)
			{
				action(this.float_2);
			}
			base.enabled = false;
			return;
		}
		this.float_1 = (isOn ? this.Forward.GetDuration() : 0f);
		if (!base.enabled && this.method_0())
		{
			base.enabled = true;
		}
	}

	// Token: 0x06003FEB RID: 16363 RVA: 0x001A22D9 File Offset: 0x001A04D9
	public bool method_0()
	{
		return !Mathf.Approximately(this.float_0, this.float_1);
	}

	// Token: 0x06003FEC RID: 16364 RVA: 0x0036BA64 File Offset: 0x00369C64
	public void Update()
	{
		if (this.method_0())
		{
			this.float_0 = Mathf.MoveTowards(this.float_0, this.float_1, Time.deltaTime);
			float num = this.bool_0 ? this.Forward.Evaluate(this.float_0) : this.Backward.Evaluate(this.float_0);
			if ((this.bool_0 && this.float_2 < num) || (!this.bool_0 && this.float_2 > num))
			{
				this.float_2 = num;
				this.action_1(num);
				Action<float> action = this.action_2;
				if (action == null)
				{
					return;
				}
				action(num);
				return;
			}
		}
		else
		{
			base.enabled = false;
		}
	}

	// Token: 0x0400340D RID: 13325
	public AnimationCurve Forward;

	// Token: 0x0400340E RID: 13326
	public AnimationCurve Backward;

	// Token: 0x0400340F RID: 13327
	[CompilerGenerated]
	private Action<bool, bool> action_0;

	// Token: 0x04003410 RID: 13328
	private Action<float> action_1;

	// Token: 0x04003411 RID: 13329
	private bool bool_0;

	// Token: 0x04003412 RID: 13330
	private float float_0;

	// Token: 0x04003413 RID: 13331
	private float float_1;

	// Token: 0x04003414 RID: 13332
	private float float_2;

	// Token: 0x04003415 RID: 13333
	[CompilerGenerated]
	private Action<float> action_2;
}
