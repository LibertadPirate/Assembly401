using System;

// Token: 0x0200176E RID: 5998
public class GClass2161 : GClass2146
{
	// Token: 0x0600BC96 RID: 48278 RVA: 0x001F4E99 File Offset: 0x001F3099
	public GClass2161(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC97 RID: 48279 RVA: 0x001F4EA2 File Offset: 0x001F30A2
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.ProneIdle)
		{
			if (command != EPlayerState.Roll)
			{
				if (command == EPlayerState.Prone2Stand || (command != EPlayerState.ProneMove && command != EPlayerState.Transit2Prone))
				{
					model.EnableProne(false);
					goto IL_2B;
				}
				goto IL_2B;
			}
		}
		model.EnableInert(false);
		IL_2B:
		if (command == EPlayerState.ProneIdle)
		{
			this.Ginterface319_0.ObservedSetAnimatorLeftStanceToCacheValue();
		}
		return model;
	}
}
