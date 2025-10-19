using System;

// Token: 0x020012F9 RID: 4857
public abstract class GClass2377
{
	// Token: 0x06009C52 RID: 40018 RVA: 0x001DFAFE File Offset: 0x001DDCFE
	public static void RegisterKeysToReset()
	{
		PlayerPrefHelperClass.RegisterKeyToReset("voip_first_message_shown");
		PlayerPrefHelperClass.RegisterKeyToReset("pve_first_time");
	}

	// Token: 0x04007ED1 RID: 32465
	public const string HIDEOUT_FIRST_PERSON_INFO = "HideoutFirstPersonInfo";

	// Token: 0x04007ED2 RID: 32466
	public const string QUEST_LIST_SHOW_LOCKED_KEY = "quests_list_ShowLocked";

	// Token: 0x04007ED3 RID: 32467
	public const string CHAT_SOUND_STATE = "ChatSoundState";

	// Token: 0x04007ED4 RID: 32468
	public const string BARTER_AUTO_FILL_KEY = "AutoFillRequirements";

	// Token: 0x04007ED5 RID: 32469
	public const string OFFER_SAVED_POSITION_KEY = "AddOfferWindowPosition";

	// Token: 0x04007ED6 RID: 32470
	public const string VOIP_FIRST_MESSAGE_SHOWN = "voip_first_message_shown";

	// Token: 0x04007ED7 RID: 32471
	public const string PVE_FIRST_TIME = "pve_first_time";

	// Token: 0x04007ED8 RID: 32472
	public const string TUE_LOGIN_FIRST_TIME = "tue_login_first_time";
}
