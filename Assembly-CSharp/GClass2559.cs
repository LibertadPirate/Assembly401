using System;
using EFT;
using EFT.Communications;
using EFT.Hideout;

// Token: 0x02001506 RID: 5382
public class GClass2559 : GClass2558
{
	// Token: 0x0600AB04 RID: 43780 RVA: 0x004FE218 File Offset: 0x004FC418
	public GClass2559(EHideoutNotificationType eventType, AreaTemplate areaTemplate, Action onClick) : base(eventType, onClick)
	{
		int type = (int)areaTemplate.Type;
		this.String_0 = ("hideout_area_" + type.ToString() + "_name").Localized(null);
	}

	// Token: 0x170019E3 RID: 6627
	// (get) Token: 0x0600AB05 RID: 43781 RVA: 0x004FE258 File Offset: 0x004FC458
	public override string Description
	{
		get
		{
			switch (this.EventType)
			{
			case EHideoutNotificationType.FuelIsLow:
				return "The generator is almost out of fuel!".Localized(null);
			case EHideoutNotificationType.NoFuel:
				return "<color=red>" + "The generator has ran out of fuel!".Localized(null) + "</color>";
			case EHideoutNotificationType.ReadyToConstruct:
				return string.Format("{0} is ready for construction.".Localized(null), this.String_0);
			case EHideoutNotificationType.ReadyToUpgrade:
				return string.Format("{0} is ready for upgrade.".Localized(null), this.String_0);
			case EHideoutNotificationType.ReadyToInstall:
				return string.Format("{0} is ready for installation.".Localized(null), this.String_0);
			case EHideoutNotificationType.ScavCaseReady:
				return "Scavs arrived with loot".Localized(null);
			case EHideoutNotificationType.DecryptionComplete:
				return this.EventType.Localized(EStringCase.None);
			}
			throw new Exception("HideoutAreaNotification: unexpected eventType.");
		}
	}

	// Token: 0x040089C5 RID: 35269
	[NonSerialized]
	public string String_0;
}
