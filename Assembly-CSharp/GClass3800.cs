using System;
using System.Threading.Tasks;
using EFT.UI;

// Token: 0x02001ED5 RID: 7893
public abstract class GClass3800<T> : GInterface486 where T : UIElement
{
	// Token: 0x0600F2E2 RID: 62178 RVA: 0x0021B43C File Offset: 0x0021963C
	public GClass3800(T content)
	{
		this.Gparam_0 = content;
	}

	// Token: 0x0600F2E3 RID: 62179
	public abstract void Show();

	// Token: 0x0600F2E4 RID: 62180 RVA: 0x0021B44B File Offset: 0x0021964B
	public virtual Task<bool> TryHide()
	{
		this.Gparam_0.Close();
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0400B9C1 RID: 47553
	[NonSerialized]
	public T Gparam_0;
}
