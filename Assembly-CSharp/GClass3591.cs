using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x02001BE2 RID: 7138
public abstract class GClass3591
{
	// Token: 0x0600D873 RID: 55411 RVA: 0x0020758F File Offset: 0x0020578F
	public static DebugBotProfileChooser GetRnd()
	{
		return GClass3591.List_0.RandomElement<DebugBotProfileChooser>();
	}

	// Token: 0x0600D874 RID: 55412 RVA: 0x0057B38C File Offset: 0x0057958C
	static GClass3591()
	{
		GClass3591.List_0.Add(DebugBotProfileChooser.Auto);
		GClass3591.List_0.Add(DebugBotProfileChooser.Pistol);
		GClass3591.List_0.Add(DebugBotProfileChooser.Rifle);
		GClass3591.List_0.Add(DebugBotProfileChooser.Grenade);
		GClass3591.List_0.Add(DebugBotProfileChooser.FlashGr);
		GClass3591.List_0.Add(DebugBotProfileChooser.UnderbarrelLauncher);
		GClass3591.List_0.Add(DebugBotProfileChooser.bossPartisanUnderbarrelLauncher);
	}

	// Token: 0x0600D875 RID: 55413 RVA: 0x0057B400 File Offset: 0x00579600
	public static Task<Profile> smethod_0(string fileName)
	{
		GClass3591.Struct949 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Profile>.Create();
		@struct.fileName = fileName;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3591.Struct949>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D876 RID: 55414 RVA: 0x0020759B File Offset: 0x0020579B
	public static Task<Profile> GenerateProfile(BotCreationDataClass data)
	{
		return GClass3591.smethod_0(data.GetDebugLocalName());
	}

	// Token: 0x0600D877 RID: 55415 RVA: 0x0057B444 File Offset: 0x00579644
	public static Task<Profile> GenerateProfile(EPlayerSide side, DebugBotProfileChooser type)
	{
		switch (side)
		{
		case EPlayerSide.Usec:
			return GClass3591.smethod_0(string.Format("Usec{0}Profile", type));
		case EPlayerSide.Bear:
			Debug.LogError("NO BEAR PROFILES");
			return null;
		case EPlayerSide.Savage:
			return GClass3591.smethod_0(string.Format("Savage{0}Profile", type));
		}
		throw new Exception("Profile not found");
	}

	// Token: 0x0600D878 RID: 55416 RVA: 0x0057B4B0 File Offset: 0x005796B0
	public static Task<Profile> smethod_1(EPlayerSide side, WildSpawnType wildSpawnType)
	{
		if (side == EPlayerSide.Usec)
		{
			GClass3591.Int_0 %= 2;
		}
		string fileName;
		switch (side)
		{
		case EPlayerSide.Usec:
			fileName = "Usec" + GClass3591.Int_0++.ToString() + "Profile";
			goto IL_80;
		case EPlayerSide.Bear:
			fileName = "BearProfile";
			goto IL_80;
		case EPlayerSide.Savage:
			if (wildSpawnType == WildSpawnType.marksman)
			{
				fileName = "Savagemarksman" + 1.ToString() + "Profile";
				goto IL_80;
			}
			return GClass3591.GenerateProfile(EPlayerSide.Savage, GClass3591.List_0.RandomElement<DebugBotProfileChooser>());
		}
		throw new Exception("Profile not found");
		IL_80:
		return GClass3591.smethod_0(fileName);
	}

	// Token: 0x0400A5F5 RID: 42485
	public const string MAIN_PROFILE = "MainProfile";

	// Token: 0x0400A5F6 RID: 42486
	public const string MAIN_PROFILE_IN_FOLDER = "LocalProfiles/MainProfile";

	// Token: 0x0400A5F7 RID: 42487
	[NonSerialized]
	public static List<DebugBotProfileChooser> List_0 = new List<DebugBotProfileChooser>();

	// Token: 0x0400A5F8 RID: 42488
	[NonSerialized]
	public static int Int_0 = 1;

	// Token: 0x0400A5F9 RID: 42489
	[NonSerialized]
	public static int Int_1 = 0;
}
