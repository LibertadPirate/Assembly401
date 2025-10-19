using System;
using EFT;

// Token: 0x02001509 RID: 5385
public class StatNotificationClass : NotificationAbstractClass
{
	// Token: 0x0600AB0C RID: 43788 RVA: 0x001E9E23 File Offset: 0x001E8023
	public StatNotificationClass(LocalizationKey localizationKey1, LocalizationKey localizationKey2, int value)
	{
		this.LocalizationKey_0 = localizationKey1;
		this.LocalizationKey_1 = localizationKey2;
		this.Int_0 = value;
	}

	// Token: 0x170019E8 RID: 6632
	// (get) Token: 0x0600AB0D RID: 43789 RVA: 0x004FE40C File Offset: 0x004FC60C
	public override string Description
	{
		get
		{
			string[] array = new string[6];
			array[0] = this.LocalizationKey_0.Localized();
			array[1] = " - ";
			array[2] = this.LocalizationKey_1.Localized();
			array[3] = " (";
			int num = 4;
			int int_ = this.Int_0;
			array[num] = int_.ToString();
			array[5] = ")";
			return string.Concat(array);
		}
	}

	// Token: 0x040089CC RID: 35276
	[NonSerialized]
	public LocalizationKey LocalizationKey_0;

	// Token: 0x040089CD RID: 35277
	[NonSerialized]
	public LocalizationKey LocalizationKey_1;

	// Token: 0x040089CE RID: 35278
	[NonSerialized]
	public int Int_0;
}
