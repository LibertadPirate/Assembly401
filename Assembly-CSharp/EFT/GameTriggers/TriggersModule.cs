using System;
using System.Collections.Generic;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001C09 RID: 7177
	public abstract class TriggersModule : MonoBehaviour
	{
		// Token: 0x0600D9A4 RID: 55716
		public abstract bool TryGetQuestController(string profileId, out AbstractQuestControllerClass questController);

		// Token: 0x0600D9A5 RID: 55717
		public abstract bool TryGetHealthsController(string profileId, out ActiveHealthController healthController);

		// Token: 0x0600D9A6 RID: 55718
		public abstract bool TryFindInteractiveObject(string id, out WorldInteractiveObject result);

		// Token: 0x0600D9A7 RID: 55719
		public abstract bool TryFindInventoryController(string profileId, out InventoryController inventoryController);

		// Token: 0x0600D9A8 RID: 55720
		public abstract IEnumerable<WorldInteractiveObject> WorldInteractiveObjects();

		// Token: 0x0600D9A9 RID: 55721
		public abstract bool TryFindSkillManager(string profileId, out SkillManager result);

		// Token: 0x0600D9AA RID: 55722 RVA: 0x0057DA94 File Offset: 0x0057BC94
		public bool TryRedeem(ITriggerRequirement triggerRequirement, string originProfileId)
		{
			InventoryController inventoryController;
			SkillManager skillManager;
			return this.TryFindInventoryController(originProfileId, out inventoryController) && this.TryFindSkillManager(originProfileId, out skillManager) && triggerRequirement.TryRedeem(inventoryController, skillManager);
		}

		// Token: 0x0600D9AB RID: 55723 RVA: 0x0057DAC4 File Offset: 0x0057BCC4
		public bool Check(ITriggerRequirement triggerRequirement, string originProfileId)
		{
			InventoryController inventoryController;
			SkillManager skillManager;
			return this.TryFindInventoryController(originProfileId, out inventoryController) && this.TryFindSkillManager(originProfileId, out skillManager) && triggerRequirement.Check(inventoryController, skillManager);
		}

		// Token: 0x0600D9AC RID: 55724
		public abstract bool ApplyDamage(string profileId, DamageData[] damageData);

		// Token: 0x0600D9AD RID: 55725
		public abstract void Interact(WorldInteractiveObject wio, EInteractionType interactionType, string profileId);

		// Token: 0x0600D9AE RID: 55726
		public abstract void Interact(string interactableId, EInteractionType interactionType, string profileId);

		// Token: 0x0600D9AF RID: 55727 RVA: 0x0057DAF4 File Offset: 0x0057BCF4
		public void OnDestroy()
		{
			foreach (Action action in this.list_0)
			{
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x0600D9B0 RID: 55728 RVA: 0x002082F9 File Offset: 0x002064F9
		public TriggersModule()
		{
		}

		// Token: 0x0400A68C RID: 42636
		private List<Action> list_0 = new List<Action>();
	}
}
