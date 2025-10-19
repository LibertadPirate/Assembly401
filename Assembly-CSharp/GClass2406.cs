using System;
using System.Collections.Generic;
using EFT.InputSystem;

// Token: 0x02001377 RID: 4983
public abstract class GClass2406
{
	// Token: 0x06009F61 RID: 40801 RVA: 0x001E1FB8 File Offset: 0x001E01B8
	public static EPressType GetSpecificPressType(this EGameKey gameKey)
	{
		return GClass2406.Dictionary_0[gameKey];
	}

	// Token: 0x06009F62 RID: 40802 RVA: 0x001E1FC5 File Offset: 0x001E01C5
	public static bool IsPressTypeSpecific(this EGameKey gameKey)
	{
		return GClass2406.Dictionary_0.ContainsKey(gameKey);
	}

	// Token: 0x06009F63 RID: 40803 RVA: 0x001E1FD2 File Offset: 0x001E01D2
	public static bool IsPressTypeSelectionAllowed(this EGameKey gameKey)
	{
		return !GClass2406.HashSet_0.Contains(gameKey);
	}

	// Token: 0x06009F64 RID: 40804 RVA: 0x001E1FE2 File Offset: 0x001E01E2
	public static bool TryGetAssociatedCommand(this ECommand command, out ECommand associatedCommand)
	{
		return GClass2406.Dictionary_1.TryGetValue(command, out associatedCommand);
	}

	// Token: 0x06009F65 RID: 40805 RVA: 0x001E1FF0 File Offset: 0x001E01F0
	public static bool IsCommand(this ECommand command, ECommand checkCommand)
	{
		return command == checkCommand;
	}

	// Token: 0x06009F66 RID: 40806 RVA: 0x004DEA88 File Offset: 0x004DCC88
	public static bool IsCommand(this ECommand command, params ECommand[] checkCommands)
	{
		foreach (ECommand checkCommand in checkCommands)
		{
			if (command.IsCommand(checkCommand))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04008269 RID: 33385
	[NonSerialized]
	public static HashSet<EGameKey> HashSet_0 = new HashSet<EGameKey>
	{
		EGameKey.Shoot,
		EGameKey.Nidnod,
		EGameKey.PushToTalk,
		EGameKey.Interact,
		EGameKey.BlindShootAbove,
		EGameKey.BlindShootRight,
		EGameKey.MakeScreenshot,
		EGameKey.ThrowItem,
		EGameKey.HighThrow,
		EGameKey.LowThrow,
		EGameKey.ToggleVoip,
		EGameKey.LeftStance,
		EGameKey.Tactical,
		EGameKey.ThrowGrenade
	};

	// Token: 0x0400826A RID: 33386
	[NonSerialized]
	public static Dictionary<EGameKey, EPressType> Dictionary_0 = new Dictionary<EGameKey, EPressType>
	{
		{
			EGameKey.Vaulting,
			EPressType.Continuous
		},
		{
			EGameKey.Tactical,
			EPressType.Press
		},
		{
			EGameKey.ThrowGrenade,
			EPressType.Press
		}
	};

	// Token: 0x0400826B RID: 33387
	[NonSerialized]
	public static Dictionary<ECommand, ECommand> Dictionary_1 = new Dictionary<ECommand, ECommand>(GClass866<ECommand>.EqualityComparer)
	{
		{
			ECommand.DoubleF1,
			ECommand.F1
		},
		{
			ECommand.DoubleF2,
			ECommand.F2
		},
		{
			ECommand.DoubleF3,
			ECommand.F3
		},
		{
			ECommand.DoubleF4,
			ECommand.F4
		},
		{
			ECommand.DoubleF5,
			ECommand.F5
		},
		{
			ECommand.DoubleF6,
			ECommand.F6
		},
		{
			ECommand.DoubleF7,
			ECommand.F7
		},
		{
			ECommand.DoubleF8,
			ECommand.F8
		},
		{
			ECommand.DoubleF9,
			ECommand.F9
		},
		{
			ECommand.DoubleF10,
			ECommand.F10
		},
		{
			ECommand.DoubleF11,
			ECommand.F11
		},
		{
			ECommand.DoubleF12,
			ECommand.F12
		}
	};
}
