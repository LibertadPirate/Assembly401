using System;
using System.ComponentModel;
using System.Linq;
using Comfort.Common;
using EFT.UI;

// Token: 0x02001E15 RID: 7701
public abstract class GClass3775 : ItemInfoInteractionsAbstractClass<GClass3775.EEmptyEnum>
{
	// Token: 0x17002859 RID: 10329
	// (get) Token: 0x0600EC79 RID: 60537 RVA: 0x002163EC File Offset: 0x002145EC
	public override bool HasInteractions
	{
		get
		{
			return base.DynamicInteractions.Any<DynamicInteractionClass>();
		}
	}

	// Token: 0x0600EC7A RID: 60538 RVA: 0x002163F9 File Offset: 0x002145F9
	public GClass3775(ItemUiContext uiContext) : base(uiContext)
	{
	}

	// Token: 0x0600EC7B RID: 60539 RVA: 0x00216402 File Offset: 0x00214602
	public sealed override void ExecuteInteractionInternal(GClass3775.EEmptyEnum interaction)
	{
		throw new InvalidEnumArgumentException(interaction.ToString());
	}

	// Token: 0x0600EC7C RID: 60540 RVA: 0x00216416 File Offset: 0x00214616
	public override bool IsActive(GClass3775.EEmptyEnum button)
	{
		return true;
	}

	// Token: 0x0600EC7D RID: 60541 RVA: 0x00216419 File Offset: 0x00214619
	public override IResult IsInteractive(GClass3775.EEmptyEnum button)
	{
		return SuccessfulResult.New;
	}

	// Token: 0x020034A7 RID: 13479
	public enum EEmptyEnum
	{

	}
}
