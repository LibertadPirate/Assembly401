using System;
using System.Threading.Tasks;

// Token: 0x02001ED4 RID: 7892
public abstract class GClass3799 : GInterface486
{
	// Token: 0x0600F2DF RID: 62175
	public abstract void Show();

	// Token: 0x0600F2E0 RID: 62176 RVA: 0x0021B42C File Offset: 0x0021962C
	public Task<bool> TryHide()
	{
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0600F2E1 RID: 62177 RVA: 0x0021B434 File Offset: 0x00219634
	public GClass3799()
	{
	}
}
