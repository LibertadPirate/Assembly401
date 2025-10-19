using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;
using EFT.UI;
using UnityEngine;

// Token: 0x02001256 RID: 4694
public abstract class GClass2323
{
	// Token: 0x06009498 RID: 38040 RVA: 0x004BBB0C File Offset: 0x004B9D0C
	public static ERequestErrorHandlingResult HandleError(int errorCode, string errorMessage, bool abortOnFail)
	{
		EBackendErrorCode ebackendErrorCode;
		if (!Enum.TryParse<EBackendErrorCode>(errorCode.ToString(), out ebackendErrorCode))
		{
			Debug.LogError("Unexpected error code: " + errorCode.ToString());
			return ERequestErrorHandlingResult.Default;
		}
		if (ebackendErrorCode <= EBackendErrorCode.TooManyFriendRequests)
		{
			if (ebackendErrorCode <= EBackendErrorCode.ItemHasBeenSold)
			{
				if (ebackendErrorCode <= EBackendErrorCode.UnsupportedClientVersion)
				{
					if (ebackendErrorCode == EBackendErrorCode.NotAuthorized)
					{
						GClass2323.smethod_2("AuthorizationErrorHeader", "AuthorizationErrorMessage");
						return ERequestErrorHandlingResult.Critical;
					}
					switch (ebackendErrorCode)
					{
					case EBackendErrorCode.NeedCaptcha:
					case EBackendErrorCode.NoNeedCaptcha:
					case EBackendErrorCode.CaptchaFailed:
					case EBackendErrorCode.CaptchaBruteForced:
					case EBackendErrorCode.NoRoomInStash:
					case EBackendErrorCode.NicknameNotUnique:
					case EBackendErrorCode.NicknameNotValid:
						break;
					case EBackendErrorCode.CaptchaInvalidAnswer:
					case (EBackendErrorCode)217:
					case (EBackendErrorCode)220:
					case (EBackendErrorCode)221:
					case (EBackendErrorCode)222:
					case (EBackendErrorCode)224:
						goto IL_2BD;
					default:
						if (ebackendErrorCode != EBackendErrorCode.UnsupportedClientVersion)
						{
							goto IL_2BD;
						}
						GClass2323.smethod_2("NetworkError/version_outdated_header", "NetworkError/version_outdated_message");
						return ERequestErrorHandlingResult.Critical;
					}
				}
				else if (ebackendErrorCode - EBackendErrorCode.NicknameIsAbusive > 1 && ebackendErrorCode != EBackendErrorCode.NotEnoughSpaceToUnpack)
				{
					switch (ebackendErrorCode)
					{
					case EBackendErrorCode.HTTPServiceUnavailable:
					case EBackendErrorCode.HTTPGatewayTimeout:
						return ERequestErrorHandlingResult.Default;
					case EBackendErrorCode.TraderOutOfMoney:
					case EBackendErrorCode.PriceChanged:
					case EBackendErrorCode.TraderDisabled:
					case EBackendErrorCode.ItemHasBeenSold:
						break;
					case EBackendErrorCode.HTTPVariantAlsoNegotiates:
					case (EBackendErrorCode)507:
					case (EBackendErrorCode)508:
					case (EBackendErrorCode)510:
					case (EBackendErrorCode)511:
						goto IL_2BD;
					default:
						goto IL_2BD;
					}
				}
			}
			else if (ebackendErrorCode <= EBackendErrorCode.UnknownQuestError)
			{
				if (ebackendErrorCode != EBackendErrorCode.NotEnoughSpaceForMoney)
				{
					if (ebackendErrorCode - EBackendErrorCode.SessionParametersError <= 1)
					{
						GClass2323.smethod_2("AuthorizationErrorHeader", "NetworkError/SessionLostErrorMessage");
						return ERequestErrorHandlingResult.Critical;
					}
					if (ebackendErrorCode != EBackendErrorCode.UnknownQuestError)
					{
						goto IL_2BD;
					}
				}
			}
			else if (ebackendErrorCode - EBackendErrorCode.QuestBadParam > 5 && ebackendErrorCode != EBackendErrorCode.UnknownMailError && ebackendErrorCode != EBackendErrorCode.TooManyFriendRequests)
			{
				goto IL_2BD;
			}
		}
		else
		{
			if (ebackendErrorCode > EBackendErrorCode.ParseResponseError)
			{
				if (ebackendErrorCode <= EBackendErrorCode.PlayerIsInPveMode)
				{
					if (ebackendErrorCode - EBackendErrorCode.ExaminationFailed <= 1)
					{
						return ERequestErrorHandlingResult.Expected;
					}
					switch (ebackendErrorCode)
					{
					case EBackendErrorCode.GroupRequestNotFound:
					case EBackendErrorCode.GroupFull:
					case EBackendErrorCode.PlayerAlreadyInGroup:
					case EBackendErrorCode.PlayerNotInGroup:
					case EBackendErrorCode.PlayerNotLeader:
					case EBackendErrorCode.CantChangeReadyState:
					case EBackendErrorCode.PlayerForbiddenGroupInvites:
					case EBackendErrorCode.GroupSendInviteError:
					case EBackendErrorCode.PlayerIsOffline:
					case EBackendErrorCode.PlayerIsNotSearchingForGroup:
					case EBackendErrorCode.PlayerTooManyPartyRequests:
						break;
					case (EBackendErrorCode)502003:
					case (EBackendErrorCode)502008:
					case (EBackendErrorCode)502009:
					case EBackendErrorCode.LeaderAlreadyReady:
					case (EBackendErrorCode)502015:
					case (EBackendErrorCode)502016:
					case (EBackendErrorCode)502017:
					case (EBackendErrorCode)502019:
					case (EBackendErrorCode)502020:
						goto IL_2BD;
					default:
						if (ebackendErrorCode - EBackendErrorCode.PlayerIsInRegularMode > 1)
						{
							goto IL_2BD;
						}
						break;
					}
				}
				else if (ebackendErrorCode <= EBackendErrorCode.LimitForPresetsReached)
				{
					if (ebackendErrorCode - EBackendErrorCode.PlayerAlreadyLookingForGame > 1 && ebackendErrorCode != EBackendErrorCode.LimitForPresetsReached)
					{
						goto IL_2BD;
					}
				}
				else if (ebackendErrorCode != EBackendErrorCode.PlayerProfileNotFound)
				{
					if (ebackendErrorCode != EBackendErrorCode.NoArenaSync)
					{
						goto IL_2BD;
					}
					GClass2323.smethod_0(ebackendErrorCode);
					return ERequestErrorHandlingResult.Expected;
				}
				GClass2323.smethod_1(ebackendErrorCode);
				return ERequestErrorHandlingResult.Expected;
			}
			if (ebackendErrorCode <= EBackendErrorCode.UnknownInsuranceError)
			{
				if (ebackendErrorCode != EBackendErrorCode.UnknownScriptExecutionError && ebackendErrorCode != EBackendErrorCode.UnknownRepairingError && ebackendErrorCode != EBackendErrorCode.UnknownInsuranceError)
				{
					goto IL_2BD;
				}
			}
			else if (ebackendErrorCode != EBackendErrorCode.UnknownCurrencyExchangeError)
			{
				switch (ebackendErrorCode)
				{
				case EBackendErrorCode.OfferNotFound:
				case EBackendErrorCode.NotEnoughSpace:
				case EBackendErrorCode.OfferOutOfStock:
				case EBackendErrorCode.OfferSold:
				case EBackendErrorCode.RagfairUnavailable:
				case EBackendErrorCode.BannedErrorCode:
				case EBackendErrorCode.InsufficientNumberInStock:
				case EBackendErrorCode.TooManyItemsToSell:
					break;
				case (EBackendErrorCode)1504:
				case (EBackendErrorCode)1508:
				case (EBackendErrorCode)1509:
				case (EBackendErrorCode)1510:
				case (EBackendErrorCode)1512:
				case (EBackendErrorCode)1514:
				case (EBackendErrorCode)1515:
					goto IL_2BD;
				default:
					if (ebackendErrorCode != EBackendErrorCode.ParseResponseError)
					{
						goto IL_2BD;
					}
					return ERequestErrorHandlingResult.Expected;
				}
			}
		}
		return ERequestErrorHandlingResult.Expected;
		IL_2BD:
		if (!GClass1810.IsUnknownError(errorCode))
		{
			return ERequestErrorHandlingResult.Default;
		}
		GClass2323.smethod_3(errorMessage);
		return ERequestErrorHandlingResult.Critical;
	}

	// Token: 0x06009499 RID: 38041 RVA: 0x001DB542 File Offset: 0x001D9742
	public static void smethod_0(EBackendErrorCode errorCode)
	{
		GClass2323.HandleMessage(errorCode.LocalizedEnum(null));
	}

	// Token: 0x0600949A RID: 38042 RVA: 0x001DB550 File Offset: 0x001D9750
	public static void smethod_1(EBackendErrorCode errorCode)
	{
		NotificationManagerClass.DisplayWarningNotification(errorCode.LocalizedEnum(null), ENotificationDurationType.Default);
	}

	// Token: 0x0600949B RID: 38043 RVA: 0x001DB55F File Offset: 0x001D975F
	public static void ForceLogout()
	{
		GClass2323.smethod_2("Authorization/SystemMessageHeader", "Authorization/ForceLogoutMessage");
	}

	// Token: 0x0600949C RID: 38044 RVA: 0x004BBDF8 File Offset: 0x004B9FF8
	public static void smethod_2(string headerId, string messageId)
	{
		GClass2323.Class1574 @class = new GClass2323.Class1574();
		if (GClass2340.InRaid)
		{
			return;
		}
		if (!MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			Debug.LogError("PreloaderUI is not instantiated");
			GClass2323.smethod_4();
			return;
		}
		@class.context = MonoBehaviourSingleton<PreloaderUI>.Instance.ShowCriticalErrorScreen(headerId.Localized(null), messageId.Localized(null), ErrorScreen.EButtonType.QuitButton, 30f);
		@class.context.OnClose += @class.method_0;
	}

	// Token: 0x0600949D RID: 38045 RVA: 0x004BBE68 File Offset: 0x004BA068
	public static void HandleMessage(string messageId)
	{
		if (GClass2340.InRaid)
		{
			return;
		}
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Authorization/SystemMessageHeader".Localized(null), messageId, new Action(GClass2323.Class1573.class1573_0.method_0));
		}
	}

	// Token: 0x0600949E RID: 38046 RVA: 0x004BBEBC File Offset: 0x004BA0BC
	public static void smethod_3(string errorMessage)
	{
		if (GClass2340.InRaid)
		{
			return;
		}
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.UnknownErrorScreen.Show("UnknownErrorHeader".Localized(null), "UnknownErrorMessage".Localized(null), errorMessage, new Action(GClass2323.smethod_4));
			return;
		}
		GClass2323.smethod_4();
	}

	// Token: 0x0600949F RID: 38047 RVA: 0x004BBF10 File Offset: 0x004BA110
	public static void HandleWrongMajorVersion()
	{
		GClass2323.Class1575 @class = new GClass2323.Class1575();
		@class.context = MonoBehaviourSingleton<PreloaderUI>.Instance.ShowCriticalErrorScreen("NetworkError/version_outdated_header".Localized(null), "NetworkError/version_outdated_message".Localized(null), ErrorScreen.EButtonType.QuitButton, 30f);
		@class.context.OnClose += @class.method_0;
	}

	// Token: 0x060094A0 RID: 38048 RVA: 0x001DB570 File Offset: 0x001D9770
	public static void smethod_4()
	{
		Application.Quit();
	}

	// Token: 0x04007B9C RID: 31644
	public const string VERSION_OUTDATED_HEADER = "NetworkError/version_outdated_header";

	// Token: 0x04007B9D RID: 31645
	public const string VERSION_OUTDATED_MESSAGE = "NetworkError/version_outdated_message";

	// Token: 0x04007B9E RID: 31646
	public const string TRADER_DISABLED_MESSAGE = "TraderError/TraderDisabled";

	// Token: 0x04007B9F RID: 31647
	[NonSerialized]
	public const string String_0 = "AuthorizationErrorHeader";

	// Token: 0x04007BA0 RID: 31648
	[NonSerialized]
	public const string String_1 = "AuthorizationErrorMessage";

	// Token: 0x04007BA1 RID: 31649
	[NonSerialized]
	public const string String_2 = "NetworkError/SessionLostErrorMessage";

	// Token: 0x04007BA2 RID: 31650
	[NonSerialized]
	public const string String_3 = "Authorization/SystemMessageHeader";

	// Token: 0x04007BA3 RID: 31651
	[NonSerialized]
	public const string String_4 = "Authorization/ForceLogoutMessage";

	// Token: 0x02002B70 RID: 11120
	[CompilerGenerated]
	[Serializable]
	public class Class1573
	{
		// Token: 0x06012DA1 RID: 77217 RVA: 0x00244EB9 File Offset: 0x002430B9
		public void method_0()
		{
		}

		// Token: 0x0400F625 RID: 63013
		public static readonly GClass2323.Class1573 class1573_0 = new GClass2323.Class1573();

		// Token: 0x0400F626 RID: 63014
		public static Action action_0;
	}

	// Token: 0x02002B71 RID: 11121
	[CompilerGenerated]
	public class Class1574
	{
		// Token: 0x06012DA3 RID: 77219 RVA: 0x00244EC3 File Offset: 0x002430C3
		public void method_0()
		{
			GClass2323.smethod_4();
			this.context.OnClose -= this.method_0;
		}

		// Token: 0x0400F627 RID: 63015
		public GClass3835 context;
	}

	// Token: 0x02002B72 RID: 11122
	[CompilerGenerated]
	public class Class1575
	{
		// Token: 0x06012DA5 RID: 77221 RVA: 0x00244EE9 File Offset: 0x002430E9
		public void method_0()
		{
			GClass2323.smethod_4();
			this.context.OnClose -= this.method_0;
		}

		// Token: 0x0400F628 RID: 63016
		public GClass3835 context;
	}
}
