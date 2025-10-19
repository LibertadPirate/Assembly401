using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFC RID: 7164
	[Serializable]
	public class SkillTriggerRequirement : ITriggerRequirement, IDisposable
	{
		// Token: 0x0600D94E RID: 55630 RVA: 0x00207EFD File Offset: 0x002060FD
		public void Start()
		{
		}

		// Token: 0x0600D94F RID: 55631 RVA: 0x0057D16C File Offset: 0x0057B36C
		public bool Check(InventoryController inventoryController, SkillManager skillManager)
		{
			SkillClass skillClass;
			return skillManager.TryGetSkill(this._skillId, out skillClass) && skillClass.Level >= this._minLevel;
		}

		// Token: 0x0600D950 RID: 55632 RVA: 0x00207EFF File Offset: 0x002060FF
		public bool TryRedeem(InventoryController inventoryController, SkillManager skillManager)
		{
			return this.Check(inventoryController, skillManager);
		}

		// Token: 0x0600D951 RID: 55633 RVA: 0x00207F09 File Offset: 0x00206109
		public void Dispose()
		{
		}

		// Token: 0x0400A66E RID: 42606
		[SerializeField]
		public ESkillId _skillId;

		// Token: 0x0400A66F RID: 42607
		[SerializeField]
		public int _minLevel;
	}
}
