using System;
using EFT;

// Token: 0x02000795 RID: 1941
public class LocalPlayerCullingHandlerClass : GClass917
{
	// Token: 0x060040BF RID: 16575 RVA: 0x001A2B86 File Offset: 0x001A0D86
	public void Initialize(LocalPlayer player, PlayerBones playerBones)
	{
		this.LocalPlayer_0 = player;
		base.method_0(playerBones);
	}

	// Token: 0x060040C0 RID: 16576 RVA: 0x0036DD68 File Offset: 0x0036BF68
	public override void ApplyVisibleState()
	{
		base.ApplyVisibleState();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].forceRenderingOff = false;
		}
		this.List_0.Clear();
		bool isVisible = base.IsVisible;
		this.LocalPlayer_0.PlayerBody.GetRenderersNonAlloc(this.List_0);
		for (int j = 0; j < this.List_0.Count; j++)
		{
			this.List_0[j].forceRenderingOff = !isVisible;
		}
	}

	// Token: 0x04003497 RID: 13463
	[NonSerialized]
	public LocalPlayer LocalPlayer_0;
}
