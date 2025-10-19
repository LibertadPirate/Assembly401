using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Newtonsoft.Json;

// Token: 0x02001991 RID: 6545
public class FoodDrinkItemClass : Item
{
	// Token: 0x0600C988 RID: 51592 RVA: 0x00554F18 File Offset: 0x00553118
	public FoodDrinkItemClass(string id, FoodDrinkTemplateClass template) : base(id, template)
	{
		this.Components.Add(this.FoodDrinkComponent = new FoodDrinkComponent(this, template));
		this.Components.Add(this.HealthEffectsComponent = new HealthEffectsComponent(this, template));
	}

	// Token: 0x0600C989 RID: 51593 RVA: 0x00554F64 File Offset: 0x00553164
	public override bool Compare(Item item)
	{
		if (!base.Compare(item))
		{
			return false;
		}
		FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
		return foodDrinkItemClass != null && this.FoodDrinkComponent.HpPercent == foodDrinkItemClass.FoodDrinkComponent.HpPercent;
	}

	// Token: 0x17002115 RID: 8469
	// (get) Token: 0x0600C98A RID: 51594 RVA: 0x001FD0B0 File Offset: 0x001FB2B0
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			IEnumerator<EItemInfoButton> enumerator = this.method_5().GetEnumerator();
			for (;;)
			{
				try
				{
					IL_55:
					if (!enumerator.MoveNext())
					{
						break;
					}
					goto IL_82;
					IL_4D:
					goto IL_55;
				}
				finally
				{
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				break;
				IL_82:
				EItemInfoButton eitemInfoButton = enumerator.Current;
				yield return eitemInfoButton;
				goto IL_4D;
			}
			enumerator = null;
			yield return EItemInfoButton.Use;
			yield return EItemInfoButton.UseAll;
			yield break;
			yield break;
		}
	}

	// Token: 0x0600C98B RID: 51595 RVA: 0x001FD0C0 File Offset: 0x001FB2C0
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_5()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009DB2 RID: 40370
	[JsonProperty("FoodDrink")]
	[GAttribute26]
	public readonly FoodDrinkComponent FoodDrinkComponent;

	// Token: 0x04009DB3 RID: 40371
	[JsonProperty("HealthController")]
	[GAttribute26]
	public readonly HealthEffectsComponent HealthEffectsComponent;
}
