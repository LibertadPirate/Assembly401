using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.Interactive;
using EFT.InventoryLogic;

namespace EFT.GameTriggers
{
	// Token: 0x02001C0B RID: 7179
	public class LocalClientTriggersModule : TriggersModule
	{
		// Token: 0x0600D9B2 RID: 55730 RVA: 0x00208314 File Offset: 0x00206514
		public override IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
		{
			return this.dictionary_0.Values;
		}

		// Token: 0x0600D9B3 RID: 55731 RVA: 0x0057DB4C File Offset: 0x0057BD4C
		public bool method_0(string profileId, out Player player)
		{
			LocalClientTriggersModule.Class2604 @class = new LocalClientTriggersModule.Class2604();
			@class.profileId = profileId;
			player = null;
			ClientLocalGameWorld clientLocalGameWorld = Singleton<GameWorld>.Instance as ClientLocalGameWorld;
			if (clientLocalGameWorld == null)
			{
				return false;
			}
			player = clientLocalGameWorld.AllAlivePlayersList.FirstOrDefault(new Func<Player, bool>(@class.method_0));
			return player != null;
		}

		// Token: 0x0600D9B4 RID: 55732 RVA: 0x0057DB9C File Offset: 0x0057BD9C
		public override bool TryFindSkillManager(string profileId, out SkillManager result)
		{
			result = null;
			Player player;
			if (!this.method_0(profileId, out player))
			{
				return false;
			}
			result = player.Skills;
			return result != null;
		}

		// Token: 0x0600D9B5 RID: 55733 RVA: 0x0057DBC8 File Offset: 0x0057BDC8
		public void Awake()
		{
			this.dictionary_0 = LocationScene.GetAllObjects<WorldInteractiveObject>(false).ToDictionary(new Func<WorldInteractiveObject, string>(LocalClientTriggersModule.Class2603.class2603_0.method_0), new Func<WorldInteractiveObject, WorldInteractiveObject>(LocalClientTriggersModule.Class2603.class2603_0.method_1));
		}

		// Token: 0x0600D9B6 RID: 55734 RVA: 0x0057DC24 File Offset: 0x0057BE24
		public override bool ApplyDamage(string profileId, DamageData[] damageData)
		{
			Player player;
			if (!this.method_0(profileId, out player))
			{
				return false;
			}
			foreach (DamageData damageData2 in damageData)
			{
				EBodyPart bodyPartType;
				if (PlayerBones.BodyPartCollidersStaticMap.TryGetValue(damageData2.BodyPartColliderType, out bodyPartType))
				{
					DamageInfoStruct damageInfo = new DamageInfoStruct
					{
						BodyPartColliderType = damageData2.BodyPartColliderType,
						Damage = damageData2.Amount,
						DamageType = EDamageType.Environment
					};
					player.ApplyDamageInfo(damageInfo, bodyPartType, damageData2.BodyPartColliderType, damageData2.Amount);
				}
			}
			return player.HealthController.IsAlive;
		}

		// Token: 0x0600D9B7 RID: 55735 RVA: 0x00208321 File Offset: 0x00206521
		public override void Interact(WorldInteractiveObject worldInteractiveObject, EInteractionType interactionType, string profileId)
		{
			worldInteractiveObject.Interact(interactionType);
		}

		// Token: 0x0600D9B8 RID: 55736 RVA: 0x0057DCC0 File Offset: 0x0057BEC0
		public override void Interact(string interactableId, EInteractionType interactionType, string profileId)
		{
			WorldInteractiveObject wio;
			if (!this.TryFindInteractiveObject(interactableId, out wio))
			{
				return;
			}
			this.Interact(wio, interactionType, profileId);
		}

		// Token: 0x0600D9B9 RID: 55737 RVA: 0x0057DCE4 File Offset: 0x0057BEE4
		public override bool TryGetQuestController(string profileId, out AbstractQuestControllerClass questController)
		{
			questController = null;
			Player player;
			if (!this.method_0(profileId, out player))
			{
				return false;
			}
			if (player == null)
			{
				return false;
			}
			questController = player.AbstractQuestControllerClass;
			return questController != null;
		}

		// Token: 0x0600D9BA RID: 55738 RVA: 0x0057DD1C File Offset: 0x0057BF1C
		public override bool TryGetHealthsController(string profileId, out ActiveHealthController healthController)
		{
			healthController = null;
			Player player;
			if (!this.method_0(profileId, out player))
			{
				return false;
			}
			healthController = player.ActiveHealthController;
			return healthController != null;
		}

		// Token: 0x0600D9BB RID: 55739 RVA: 0x0020832A File Offset: 0x0020652A
		public override bool TryFindInteractiveObject(string id, out WorldInteractiveObject result)
		{
			return this.dictionary_0.TryGetValue(id, out result);
		}

		// Token: 0x0600D9BC RID: 55740 RVA: 0x0057DD48 File Offset: 0x0057BF48
		public override bool TryFindInventoryController(string profileId, out InventoryController inventoryController)
		{
			inventoryController = null;
			Player player;
			if (!this.method_0(profileId, out player))
			{
				return false;
			}
			inventoryController = player.InventoryController;
			return inventoryController != null;
		}

		// Token: 0x0400A68F RID: 42639
		private Dictionary<string, WorldInteractiveObject> dictionary_0;

		// Token: 0x020032DE RID: 13022
		[CompilerGenerated]
		[Serializable]
		public class Class2603
		{
			// Token: 0x06014634 RID: 83508 RVA: 0x00255865 File Offset: 0x00253A65
			public string method_0(WorldInteractiveObject wio)
			{
				return wio.Id;
			}

			// Token: 0x06014635 RID: 83509 RVA: 0x0025586D File Offset: 0x00253A6D
			public WorldInteractiveObject method_1(WorldInteractiveObject wio)
			{
				return wio;
			}

			// Token: 0x04011072 RID: 69746
			public static readonly LocalClientTriggersModule.Class2603 class2603_0 = new LocalClientTriggersModule.Class2603();

			// Token: 0x04011073 RID: 69747
			public static Func<WorldInteractiveObject, string> func_0;

			// Token: 0x04011074 RID: 69748
			public static Func<WorldInteractiveObject, WorldInteractiveObject> func_1;
		}

		// Token: 0x020032DF RID: 13023
		[CompilerGenerated]
		public class Class2604
		{
			// Token: 0x06014637 RID: 83511 RVA: 0x00255878 File Offset: 0x00253A78
			public bool method_0(Player player)
			{
				return player.ProfileId.Equals(this.profileId, StringComparison.InvariantCultureIgnoreCase);
			}

			// Token: 0x04011075 RID: 69749
			public string profileId;
		}
	}
}
