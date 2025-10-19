using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

namespace EFT.Interactive
{
	// Token: 0x02001CB9 RID: 7353
	[Serializable]
	public class ExfiltrationRequirement : IExfiltrationRequirement
	{
		// Token: 0x0600E0BB RID: 57531 RVA: 0x00598050 File Offset: 0x00596250
		[CanBeNull]
		public static IExfiltrationRequirement CreateRequirement(ERequirementState requirementState)
		{
			switch (requirementState)
			{
			case ERequirementState.None:
				return null;
			case ERequirementState.Empty:
				return new GClass3704();
			case ERequirementState.TransferItem:
				return new TransferItemRequirement();
			case ERequirementState.WorldEvent:
				return new GClass3701();
			case ERequirementState.HasItem:
				return new GClass3706();
			case ERequirementState.EmptyOrSize:
				return new GClass3705();
			case ERequirementState.SkillLevel:
				return new GClass3699();
			case ERequirementState.Reference:
				return null;
			case ERequirementState.ScavCooperation:
				return new GClass3700();
			case ERequirementState.Train:
				return new GClass3698();
			case ERequirementState.Timer:
				return new GClass3697();
			case ERequirementState.SecretTransferItem:
				return new GClass3696();
			}
			throw new ArgumentOutOfRangeException("requirementState", requirementState, null);
		}

		// Token: 0x0600E0BC RID: 57532 RVA: 0x005980F0 File Offset: 0x005962F0
		public virtual string GetLocalizedTip(string profileId)
		{
			return string.Format(this.RequirementTip.Localized(null), (this.Id + " ShortName").Localized(null)) + string.Format(" ({0})", this.Count);
		}

		// Token: 0x0600E0BD RID: 57533 RVA: 0x0020D899 File Offset: 0x0020BA99
		public virtual bool Met(Player player, ExfiltrationPoint point)
		{
			return true;
		}

		// Token: 0x0600E0BE RID: 57534 RVA: 0x0020D89C File Offset: 0x0020BA9C
		public virtual void Enter(Player player, ExfiltrationPoint point)
		{
		}

		// Token: 0x0600E0BF RID: 57535 RVA: 0x0020D89E File Offset: 0x0020BA9E
		public virtual void Exit(Player player, ExfiltrationPoint point)
		{
		}

		// Token: 0x0600E0C0 RID: 57536 RVA: 0x0020D8A0 File Offset: 0x0020BAA0
		public virtual void Start(ExfiltrationPoint point)
		{
		}

		// Token: 0x0600E0C1 RID: 57537 RVA: 0x0020D8A2 File Offset: 0x0020BAA2
		public virtual void OnDestroy()
		{
		}

		// Token: 0x0400A9C7 RID: 43463
		public ERequirementState Requirement;

		// Token: 0x0400A9C8 RID: 43464
		public string Id;

		// Token: 0x0400A9C9 RID: 43465
		public int Count;

		// Token: 0x0400A9CA RID: 43466
		public EquipmentSlot RequiredSlot;

		// Token: 0x0400A9CB RID: 43467
		public string RequirementTip;
	}
}
