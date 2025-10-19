using System;
using System.Collections.Generic;
using EFT;

// Token: 0x020011FE RID: 4606
public class GClass2286 : RunddansControllerClass
{
	// Token: 0x06009080 RID: 36992 RVA: 0x004AEB7C File Offset: 0x004ACD7C
	public GClass2286(BackendConfigSettingsClass.GClass1748 settings, LocationSettingsClass.Location location) : base(settings, location)
	{
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<RunddansStateEvent>(new Action<RunddansStateEvent>(this.method_16));
		this.Action_1 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<RunddansMessagesEvent>(new Action<RunddansMessagesEvent>(this.method_15));
	}

	// Token: 0x06009081 RID: 36993 RVA: 0x001D8B44 File Offset: 0x001D6D44
	public static bool smethod_1(int playerId, out Player player)
	{
		player = GamePlayerOwner.MyPlayer;
		return playerId == -1 || (player != null && player.PlayerId == playerId);
	}

	// Token: 0x06009082 RID: 36994 RVA: 0x004AEBCC File Offset: 0x004ACDCC
	public void method_15(RunddansMessagesEvent data)
	{
		Player player;
		if (!GClass2286.smethod_1(data.PlayerId, out player))
		{
			return;
		}
		RunddansMessagesEvent.EType type = data.Type;
		if (type == RunddansMessagesEvent.EType.NoRequiredItem)
		{
			base.method_13();
			return;
		}
		if (type != RunddansMessagesEvent.EType.NonInteractive)
		{
			return;
		}
		base.method_14();
	}

	// Token: 0x06009083 RID: 36995 RVA: 0x004AEC08 File Offset: 0x004ACE08
	public void method_16(RunddansStateEvent data)
	{
		Player player;
		if (!GClass2286.smethod_1(data.PlayerId, out player))
		{
			return;
		}
		foreach (KeyValuePair<int, EventObject.EState> keyValuePair in data.Objects)
		{
			int num;
			EventObject.EState estate;
			keyValuePair.Deconstruct(out num, out estate);
			int objectId = num;
			EventObject.EState state = estate;
			base.method_4(objectId, state);
		}
		player.ForceInteractionsChanged();
	}

	// Token: 0x06009084 RID: 36996 RVA: 0x001D8B69 File Offset: 0x001D6D69
	public override void Dispose()
	{
		base.Dispose();
		this.Action_0();
		this.Action_1();
	}

	// Token: 0x04007934 RID: 31028
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04007935 RID: 31029
	[NonSerialized]
	public Action Action_1;
}
