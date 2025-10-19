using System;
using System.Runtime.CompilerServices;

// Token: 0x02000243 RID: 579
public class GClass425
{
	// Token: 0x06000E48 RID: 3656 RVA: 0x002A0F2C File Offset: 0x0029F12C
	public static GClass425 Create(EInteraction gestureByRequester)
	{
		EPhraseTrigger ephraseTrigger = EPhraseTrigger.PhraseNone;
		EInteraction einteraction = EInteraction.None;
		switch (gestureByRequester)
		{
		case EInteraction.ThereGesture:
		case EInteraction.HoldGesture:
		case EInteraction.NoGesture:
			if (GClass856.IsTrue100(50f))
			{
				einteraction = EInteraction.HoldGesture;
			}
			else
			{
				ephraseTrigger = (GClass856.IsTrue100(50f) ? EPhraseTrigger.Look : EPhraseTrigger.Repeat);
			}
			break;
		case EInteraction.FriendlyGesture:
			einteraction = EInteraction.FriendlyGesture;
			break;
		case EInteraction.GetOffGesture:
			einteraction = EInteraction.GetOffGesture;
			break;
		case EInteraction.OkGesture:
			if (GClass856.IsTrue100(50f))
			{
				einteraction = (GClass856.IsTrue100(50f) ? EInteraction.OkGesture : EInteraction.NoGesture);
			}
			else
			{
				ephraseTrigger = (GClass856.IsTrue100(50f) ? EPhraseTrigger.Gogogo : EPhraseTrigger.OnGoodWork);
			}
			break;
		case EInteraction.ComeWithMeGesture:
			if (GClass856.IsTrue100(50f))
			{
				einteraction = (GClass856.IsTrue100(50f) ? EInteraction.FriendlyGesture : EInteraction.ComeWithMeGesture);
			}
			else
			{
				ephraseTrigger = (GClass856.IsTrue100(50f) ? EPhraseTrigger.DontKnow : EPhraseTrigger.Negative);
			}
			break;
		}
		if (einteraction != EInteraction.None)
		{
			return new GClass425(einteraction);
		}
		if (ephraseTrigger != EPhraseTrigger.PhraseNone)
		{
			return new GClass425(ephraseTrigger);
		}
		return new GClass425(EPhraseTrigger.OnMutter);
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0017F337 File Offset: 0x0017D537
	public EInteraction? GetureAnswer { get; }

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0017F33F File Offset: 0x0017D53F
	public EPhraseTrigger? PhraseTrigger { get; }

	// Token: 0x06000E4B RID: 3659 RVA: 0x0017F347 File Offset: 0x0017D547
	public GClass425(EInteraction g)
	{
		this.PhraseTrigger = null;
		this.GetureAnswer = new EInteraction?(g);
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0017F367 File Offset: 0x0017D567
	public GClass425(EPhraseTrigger g)
	{
		this.PhraseTrigger = new EPhraseTrigger?(g);
		this.GetureAnswer = null;
	}

	// Token: 0x04000C3A RID: 3130
	[CompilerGenerated]
	[NonSerialized]
	public EInteraction? Nullable_0;

	// Token: 0x04000C3B RID: 3131
	[CompilerGenerated]
	[NonSerialized]
	public EPhraseTrigger? Nullable_1;
}
