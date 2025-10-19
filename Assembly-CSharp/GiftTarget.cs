using System;
using EFT;
using UnityEngine;

// Token: 0x02000290 RID: 656
public class GiftTarget
{
	// Token: 0x060011AA RID: 4522 RVA: 0x00181679 File Offset: 0x0017F879
	public GiftTarget(int additionalGiftsLimit)
	{
		this.AdditionalGiftsLimit = additionalGiftsLimit;
	}

	// Token: 0x060011AB RID: 4523 RVA: 0x0018169A File Offset: 0x0017F89A
	public bool CanDoGift()
	{
		return !this.AlreadyGifted || this.method_0();
	}

	// Token: 0x060011AC RID: 4524 RVA: 0x001816AC File Offset: 0x0017F8AC
	public bool method_0()
	{
		return this.CanDoAdditionalGift && this.AdditionalGiftsGifted < this.AdditionalGiftsLimit;
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x001816C6 File Offset: 0x0017F8C6
	public bool ReadyToNextGift()
	{
		return Time.time > this.prevBeginGiftNodeTime + 60f || this.method_0();
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x001816E3 File Offset: 0x0017F8E3
	public bool TargetLost()
	{
		return Time.time > this.prevBeginGiftNodeTime + 20f;
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x001816F8 File Offset: 0x0017F8F8
	public void AllowToDropAdditionalGift()
	{
		this.CanDoAdditionalGift = true;
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x00181701 File Offset: 0x0017F901
	public void MarkGifted()
	{
		if (this.AlreadyGifted)
		{
			this.AdditionalGiftsGifted++;
			this.CanDoAdditionalGift = false;
		}
		this.AlreadyGifted = true;
	}

	// Token: 0x04000DFD RID: 3581
	[NonSerialized]
	public const float REPEAT_TRY_GIFT_PLAYER_TIME = 60f;

	// Token: 0x04000DFE RID: 3582
	[NonSerialized]
	public const float TIME_TO_LOSE_GIFT_TARGET = 20f;

	// Token: 0x04000DFF RID: 3583
	public IPlayer player;

	// Token: 0x04000E00 RID: 3584
	public float prevBeginGiftNodeTime = -60f;

	// Token: 0x04000E01 RID: 3585
	[NonSerialized]
	public bool AlreadyGifted;

	// Token: 0x04000E02 RID: 3586
	[NonSerialized]
	public int AdditionalGiftsGifted;

	// Token: 0x04000E03 RID: 3587
	[NonSerialized]
	public int AdditionalGiftsLimit = 1;

	// Token: 0x04000E04 RID: 3588
	[NonSerialized]
	public bool CanDoAdditionalGift;
}
