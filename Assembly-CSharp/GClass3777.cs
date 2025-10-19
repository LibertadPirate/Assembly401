using System;
using System.ComponentModel;
using Comfort.Common;
using EFT.InventoryLogic;

// Token: 0x02001E16 RID: 7702
public class GClass3777 : ItemInfoInteractionsAbstractClass<EItemInfoButton>
{
	// Token: 0x1700285A RID: 10330
	// (get) Token: 0x0600EC7E RID: 60542 RVA: 0x00216420 File Offset: 0x00214620
	public override bool HasInteractions
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600EC7F RID: 60543 RVA: 0x00216423 File Offset: 0x00214623
	public GClass3777() : base(null)
	{
	}

	// Token: 0x0600EC80 RID: 60544 RVA: 0x0021642C File Offset: 0x0021462C
	public override void ExecuteInteractionInternal(EItemInfoButton interaction)
	{
		throw new InvalidEnumArgumentException(interaction.ToString());
	}

	// Token: 0x0600EC81 RID: 60545 RVA: 0x00216440 File Offset: 0x00214640
	public override bool IsActive(EItemInfoButton button)
	{
		return false;
	}

	// Token: 0x0600EC82 RID: 60546 RVA: 0x00216443 File Offset: 0x00214643
	public override IResult IsInteractive(EItemInfoButton button)
	{
		return new FailedResult("ContextInteractions are empty", 0);
	}
}
