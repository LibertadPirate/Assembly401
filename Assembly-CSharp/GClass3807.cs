using System;
using System.Threading.Tasks;

// Token: 0x02001ED7 RID: 7895
public class GClass3807<T> : GInterface486 where T : GInterface488
{
	// Token: 0x0600F2E8 RID: 62184 RVA: 0x0021B492 File Offset: 0x00219692
	public GClass3807(T screen, Action<T> showAction, Action<T> hideAction = null)
	{
		this.Gparam_0 = screen;
		this.Action_0 = showAction;
		this.Action_1 = hideAction;
	}

	// Token: 0x0600F2E9 RID: 62185 RVA: 0x0021B4AF File Offset: 0x002196AF
	public void Show()
	{
		Action<T> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(this.Gparam_0);
	}

	// Token: 0x0600F2EA RID: 62186 RVA: 0x005DD9D0 File Offset: 0x005DBBD0
	public Task<bool> TryHide()
	{
		if (this.Action_1 == null)
		{
			T gparam_ = this.Gparam_0;
			gparam_.Close();
		}
		else
		{
			this.Action_1(this.Gparam_0);
		}
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0400B9C3 RID: 47555
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400B9C4 RID: 47556
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x0400B9C5 RID: 47557
	[NonSerialized]
	public Action<T> Action_1;
}
