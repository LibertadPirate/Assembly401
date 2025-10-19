using System;
using Comfort.Common;
using EFT.Bots;

// Token: 0x0200100A RID: 4106
public abstract class GClass1895
{
	// Token: 0x06007F51 RID: 32593 RVA: 0x001CCCE4 File Offset: 0x001CAEE4
	public static int ToMaxBotsCount(this EBotAmount botAmount)
	{
		switch (botAmount)
		{
		default:
			return 15;
		case EBotAmount.NoBots:
			return 0;
		case EBotAmount.Low:
			return 15;
		case EBotAmount.Medium:
			return 20;
		case EBotAmount.High:
			return 25;
		case EBotAmount.Horde:
			return 35;
		}
	}

	// Token: 0x06007F52 RID: 32594 RVA: 0x00473964 File Offset: 0x00471B64
	public static int ToBotAmountSlots(this EBotAmount botDifficulty, int slotsMin, int slotsMax)
	{
		float num;
		switch (botDifficulty)
		{
		case EBotAmount.NoBots:
		case EBotAmount.Low:
			num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_LOW : LocalBotSettingsProviderClass.Core.WAVE_COEF_LOW);
			return (int)(0.5f + (float)slotsMin * num);
		case EBotAmount.High:
			num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_HIGH : LocalBotSettingsProviderClass.Core.WAVE_COEF_HIGH);
			return (int)(0.5f + (float)slotsMax * num);
		case EBotAmount.Horde:
			num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_HORDE : LocalBotSettingsProviderClass.Core.WAVE_COEF_HORDE);
			return (int)(0.5f + (float)slotsMax * num);
		}
		num = ((Singleton<BackendConfigSettingsClass>.Instance != null) ? Singleton<BackendConfigSettingsClass>.Instance.WAVE_COEF_MID : LocalBotSettingsProviderClass.Core.WAVE_COEF_MID);
		return (int)(0.5f + num * (float)(slotsMax - slotsMin) / 2f);
	}

	// Token: 0x04006BA5 RID: 27557
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04006BA6 RID: 27558
	[NonSerialized]
	public const int Int_1 = 15;

	// Token: 0x04006BA7 RID: 27559
	[NonSerialized]
	public const int Int_2 = 20;

	// Token: 0x04006BA8 RID: 27560
	[NonSerialized]
	public const int Int_3 = 25;

	// Token: 0x04006BA9 RID: 27561
	[NonSerialized]
	public const int Int_4 = 35;
}
