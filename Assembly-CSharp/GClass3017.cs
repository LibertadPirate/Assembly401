using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001825 RID: 6181
public abstract class GClass3017
{
	// Token: 0x0600C354 RID: 50004 RVA: 0x00547394 File Offset: 0x00545594
	public static bool RemoveItem(Item item)
	{
		TraderControllerClass traderControllerClass = (TraderControllerClass)item.Parent.GetOwner();
		IRaiseEvents value;
		Error error;
		if (item.StackObjectsCount > 1)
		{
			GStruct154<GClass3422> gstruct = InteractionsHandlerClass.SplitToNowhere(item, 1, traderControllerClass, traderControllerClass, false);
			value = gstruct.Value;
			error = gstruct.Error;
		}
		else
		{
			GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.Discard(item, traderControllerClass, false);
			value = gstruct2.Value;
			error = gstruct2.Error;
		}
		if (error != null)
		{
			Debug.LogError(string.Format("Couldn't remove item: {0}", error));
			return false;
		}
		value.RaiseEvents(traderControllerClass, CommandStatus.Begin);
		value.RaiseEvents(traderControllerClass, CommandStatus.Succeed);
		return true;
	}

	// Token: 0x0600C355 RID: 50005 RVA: 0x001F91D1 File Offset: 0x001F73D1
	public static bool DoesEventStopMedEffect(GEventArgs1 eventArgs, Item itemInHands)
	{
		if (eventArgs.Status != CommandStatus.Begin)
		{
			return false;
		}
		if (!(eventArgs is GEventArgs2) && !(eventArgs is GEventArgs3))
		{
			if (eventArgs is GInterface419 && eventArgs.Item != itemInHands)
			{
				return true;
			}
		}
		else if (eventArgs.Item == itemInHands)
		{
			return true;
		}
		return false;
	}
}
