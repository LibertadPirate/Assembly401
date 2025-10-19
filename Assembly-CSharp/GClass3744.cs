using System;
using System.Collections.Generic;
using EFT.InputSystem;
using EFT.InventoryLogic;

// Token: 0x02001D77 RID: 7543
public abstract class GClass3744
{
	// Token: 0x0600E6E1 RID: 59105 RVA: 0x00211B0B File Offset: 0x0020FD0B
	public static bool TryGetSelectDirection(ECommand command, out bool isNext)
	{
		isNext = command.IsCommand(ECommand.ScrollNext);
		return command.IsCommand(ECommand.ScrollNext) || command.IsCommand(ECommand.ScrollPrevious);
	}

	// Token: 0x0400AECB RID: 44747
	public static readonly IReadOnlyDictionary<ECommand, EBoundItem> SlotBySelectCommandDictionary = new Dictionary<ECommand, EBoundItem>
	{
		{
			ECommand.ThrowGrenade,
			EBoundItem.ItemG
		},
		{
			ECommand.PressSlot4,
			EBoundItem.Item4
		},
		{
			ECommand.PressSlot5,
			EBoundItem.Item5
		},
		{
			ECommand.PressSlot6,
			EBoundItem.Item6
		},
		{
			ECommand.PressSlot7,
			EBoundItem.Item7
		},
		{
			ECommand.PressSlot8,
			EBoundItem.Item8
		},
		{
			ECommand.PressSlot9,
			EBoundItem.Item9
		},
		{
			ECommand.PressSlot0,
			EBoundItem.Item10
		}
	};

	// Token: 0x0400AECC RID: 44748
	public static readonly IReadOnlyDictionary<ECommand, EBoundItem> SlotByConfirmCommandDictionary = new Dictionary<ECommand, EBoundItem>
	{
		{
			ECommand.PressThrowGrenade,
			EBoundItem.ItemG
		},
		{
			ECommand.SelectFastSlot4,
			EBoundItem.Item4
		},
		{
			ECommand.SelectFastSlot5,
			EBoundItem.Item5
		},
		{
			ECommand.SelectFastSlot6,
			EBoundItem.Item6
		},
		{
			ECommand.SelectFastSlot7,
			EBoundItem.Item7
		},
		{
			ECommand.SelectFastSlot8,
			EBoundItem.Item8
		},
		{
			ECommand.SelectFastSlot9,
			EBoundItem.Item9
		},
		{
			ECommand.SelectFastSlot0,
			EBoundItem.Item10
		}
	};
}
