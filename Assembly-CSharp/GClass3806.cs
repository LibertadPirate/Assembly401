using System;
using System.Threading.Tasks;
using EFT.UI;

// Token: 0x02001ED6 RID: 7894
public class GClass3806 : GInterface486
{
	// Token: 0x0600F2E5 RID: 62181 RVA: 0x0021B463 File Offset: 0x00219663
	public GClass3806(UIElement content)
	{
		this.Uielement_0 = content;
	}

	// Token: 0x0600F2E6 RID: 62182 RVA: 0x0021B472 File Offset: 0x00219672
	public void Show()
	{
		this.Uielement_0.Display();
	}

	// Token: 0x0600F2E7 RID: 62183 RVA: 0x0021B47F File Offset: 0x0021967F
	public Task<bool> TryHide()
	{
		this.Uielement_0.HideGameObject();
		return Task.FromResult<bool>(true);
	}

	// Token: 0x0400B9C2 RID: 47554
	[NonSerialized]
	public UIElement Uielement_0;
}
