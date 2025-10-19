using System;
using Comfort.Common;
using EFT;
using EFT.UI;

// Token: 0x02001297 RID: 4759
public class GClass2346 : IDisposable
{
	// Token: 0x0600983F RID: 38975 RVA: 0x001DCF7D File Offset: 0x001DB17D
	public GClass2346()
	{
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<KarmaNotificationEvent>(new Action<KarmaNotificationEvent>(this.method_0));
	}

	// Token: 0x06009840 RID: 38976 RVA: 0x001DCFA1 File Offset: 0x001DB1A1
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
	}

	// Token: 0x06009841 RID: 38977 RVA: 0x004C4330 File Offset: 0x004C2530
	public void method_0(KarmaNotificationEvent karmaNotificationEvent)
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		if (instance == null)
		{
			return;
		}
		if (instance.MainPlayer == null)
		{
			return;
		}
		if (!instance.MainPlayer.Id.Equals(karmaNotificationEvent.PlayerId))
		{
			return;
		}
		bool isPositive = karmaNotificationEvent.IsPositive;
		GUISounds instance2 = Singleton<GUISounds>.Instance;
		if (instance2 == null)
		{
			return;
		}
		instance2.PlayKarmaSound(isPositive);
	}

	// Token: 0x04007CBB RID: 31931
	[NonSerialized]
	public Action Action_0;
}
