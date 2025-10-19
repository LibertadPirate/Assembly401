using System;
using System.Collections.Generic;
using EFT.NextObservedPlayer;

// Token: 0x0200175E RID: 5982
public abstract class GClass2902
{
	// Token: 0x0600BC0A RID: 48138 RVA: 0x0052E24C File Offset: 0x0052C44C
	public static void smethod_0()
	{
		if (GClass2902.Dictionary_0 == null)
		{
			GClass2902.Dictionary_0 = new Dictionary<CommandMessageType, GClass835<ICommandMessage>>(GClass866<CommandMessageType>.EqualityComparer);
			foreach (KeyValuePair<CommandMessageType, Func<ICommandMessage>> keyValuePair in GClass2900.CommandsCreationFuncs)
			{
				GClass2902.Dictionary_0[keyValuePair.Key] = new GClass835<ICommandMessage>(4, keyValuePair.Value, null, null);
			}
		}
		GClass2902.Bool_0 = true;
	}

	// Token: 0x0600BC0B RID: 48139 RVA: 0x001F4832 File Offset: 0x001F2A32
	public static T GetCommand<T>(CommandMessageType commandType) where T : ICommandMessage
	{
		if (!GClass2902.Bool_0)
		{
			GClass2902.smethod_0();
		}
		return (T)((object)GClass2902.smethod_1(commandType).Withdraw());
	}

	// Token: 0x0600BC0C RID: 48140 RVA: 0x001F4850 File Offset: 0x001F2A50
	public static ICommandMessage GetCommand(CommandMessageType commandType)
	{
		if (!GClass2902.Bool_0)
		{
			GClass2902.smethod_0();
		}
		return GClass2902.smethod_1(commandType).Withdraw();
	}

	// Token: 0x0600BC0D RID: 48141 RVA: 0x001F4869 File Offset: 0x001F2A69
	public static void ReturnCommand(ICommandMessage commandMessage)
	{
		if (!GClass2902.Bool_0)
		{
			return;
		}
		commandMessage.Dispose();
		GClass2902.smethod_1(commandMessage.Type).Return(commandMessage);
	}

	// Token: 0x0600BC0E RID: 48142 RVA: 0x0052E2D4 File Offset: 0x0052C4D4
	public static GClass835<ICommandMessage> smethod_1(CommandMessageType commandType)
	{
		if (!GClass2902.Bool_0)
		{
			GClass2902.smethod_0();
		}
		GClass835<ICommandMessage> result;
		if (!GClass2902.Dictionary_0.TryGetValue(commandType, out result))
		{
			throw new Exception(string.Format("Command pool typed '{0}' not found", commandType));
		}
		return result;
	}

	// Token: 0x0600BC0F RID: 48143 RVA: 0x0052E314 File Offset: 0x0052C514
	public static void ClearPool()
	{
		if (GClass2902.Dictionary_0 != null)
		{
			foreach (KeyValuePair<CommandMessageType, GClass835<ICommandMessage>> keyValuePair in GClass2902.Dictionary_0)
			{
				keyValuePair.Value.Dispose();
			}
		}
		GClass2902.Dictionary_0 = null;
		GClass2902.Bool_0 = false;
	}

	// Token: 0x04009645 RID: 38469
	[NonSerialized]
	public static Dictionary<CommandMessageType, GClass835<ICommandMessage>> Dictionary_0;

	// Token: 0x04009646 RID: 38470
	[NonSerialized]
	public static bool Bool_0;
}
