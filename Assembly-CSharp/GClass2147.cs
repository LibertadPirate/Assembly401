using System;

// Token: 0x020016EB RID: 5867
public class GClass2147 : GClass2146
{
	// Token: 0x0600B912 RID: 47378 RVA: 0x001F1ACA File Offset: 0x001EFCCA
	public GClass2147(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600B913 RID: 47379 RVA: 0x001F1AD3 File Offset: 0x001EFCD3
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		this.Ginterface319_0.PlayerAnimator.SetIsGrounded(this.Ginterface319_0.IsGrounded);
		return model;
	}
}
