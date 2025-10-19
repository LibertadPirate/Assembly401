using System;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x020018BE RID: 6334
	public class CompositeArmorComponent : ArmorComponent
	{
		// Token: 0x0600C60C RID: 50700 RVA: 0x001FAD19 File Offset: 0x001F8F19
		public CompositeArmorComponent(Item item, GInterface383 template, RepairableComponent repairable, TogglableComponent togglable, BuffComponent buff) : base(item, template, repairable, buff)
		{
			this.Togglable = togglable;
		}

		// Token: 0x0600C60D RID: 50701 RVA: 0x0054E204 File Offset: 0x0054C404
		public override bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
		{
			return base.ShotMatches(colliderType, armorPlateCollider) & (this.Togglable == null || this.Togglable.On);
		}

		// Token: 0x04009BF2 RID: 39922
		[CanBeNull]
		public readonly TogglableComponent Togglable;
	}
}
