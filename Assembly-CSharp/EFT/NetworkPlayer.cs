using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT
{
	// Token: 0x020010ED RID: 4333
	public abstract class NetworkPlayer : Player
	{
		// Token: 0x06008705 RID: 34565 RVA: 0x0048D988 File Offset: 0x0048BB88
		public static T smethod_2<T>(GameWorld gameWorld, ResourceKey assetName, int playerId, Vector3 position, string prefix, IFrameIndexer frameIndexer, EUpdateQueue updateQueue, Player.EUpdateMode armsUpdateMode, Player.EUpdateMode bodyUpdateMode, CharacterControllerSpawner.Mode characterControllerMode, Func<float> getSensitivity, Func<float> getAimingSensitivity, bool isThirdPerson, bool useSimplifiedSkeleton = false) where T : NetworkPlayer
		{
			T t = Player.Create<T>(gameWorld, assetName, playerId, position, updateQueue, armsUpdateMode, bodyUpdateMode, characterControllerMode, getSensitivity, getAimingSensitivity, prefix, isThirdPerson, useSimplifiedSkeleton);
			t.FrameIndexer = frameIndexer;
			return t;
		}

		// Token: 0x17001490 RID: 5264
		// (get) Token: 0x06008706 RID: 34566 RVA: 0x001D1FDD File Offset: 0x001D01DD
		// (set) Token: 0x06008707 RID: 34567 RVA: 0x001D1FE5 File Offset: 0x001D01E5
		public override bool IsVisible { get; set; }

		// Token: 0x17001491 RID: 5265
		// (get) Token: 0x06008708 RID: 34568 RVA: 0x001D1FEE File Offset: 0x001D01EE
		// (set) Token: 0x06008709 RID: 34569 RVA: 0x001D1FF6 File Offset: 0x001D01F6
		public override Player.AbstractHandsController HandsController
		{
			get
			{
				return this._handsController;
			}
			set
			{
				if (value == this._handsController)
				{
					return;
				}
				base.HandsController = value;
			}
		}

		// Token: 0x17001492 RID: 5266
		// (get) Token: 0x0600870A RID: 34570
		public new abstract Player.PlayerInventoryController InventoryController { get; }

		// Token: 0x0600870B RID: 34571 RVA: 0x001D2009 File Offset: 0x001D0209
		public override void OnDeserializeFromServer(byte channelId, IDataReader reader)
		{
			throw new Exception("Invalid operation");
		}

		// Token: 0x17001493 RID: 5267
		// (get) Token: 0x0600870C RID: 34572 RVA: 0x001D2015 File Offset: 0x001D0215
		// (set) Token: 0x0600870D RID: 34573 RVA: 0x001D201D File Offset: 0x001D021D
		public IFrameIndexer FrameIndexer { get; set; }

		// Token: 0x0600870E RID: 34574 RVA: 0x001D2026 File Offset: 0x001D0226
		public override void Dispose()
		{
			base.Dispose();
			this.FrameIndexer = null;
		}

		// Token: 0x0600870F RID: 34575 RVA: 0x0048D9C0 File Offset: 0x0048BBC0
		public void ProcessPoisonResourceChange(string id, float value)
		{
			NetworkPlayer.Class1380 @class = new NetworkPlayer.Class1380();
			@class.id = id;
			using (GClass4062.BeginSampleWithToken("NetworkPlayer.ProcessPoisonResourceChange", "ProcessPoisonResourceChange"))
			{
				Item item = base.Inventory.Equipment.Slots.Select(new Func<Slot, Item>(NetworkPlayer.Class1379.class1379_0.method_0)).FirstOrDefault(new Func<Item, bool>(@class.method_0)) ?? base.Inventory.GetPlayerItems(EPlayerItems.All).FirstOrDefault(new Func<Item, bool>(@class.method_1));
				if (item == null)
				{
					GStruct156<Item> gstruct2 = base.GameWorld.FindItemById(@class.id);
					if (gstruct2.Failed)
					{
						string str = "Error: ProcessRpcPoisonResourceChange: ";
						Error error = gstruct2.Error;
						Debug.LogError(str + ((error != null) ? error.ToString() : null));
						return;
					}
					item = gstruct2.Value;
				}
				SideEffectComponent sideEffectComponent;
				if (item.TryGetItemComponent<SideEffectComponent>(out sideEffectComponent))
				{
					sideEffectComponent.Value = value;
					item.RaiseRefreshEvent(false, false);
				}
			}
		}

		// Token: 0x06008710 RID: 34576 RVA: 0x0048DAD8 File Offset: 0x0048BCD8
		public void ProcessArmorPointsChange(string id, float value)
		{
			this._preAllocatedArmorComponents.Clear();
			base.Inventory.GetPutOnArmorsNonAlloc(this._preAllocatedArmorComponents);
			foreach (ArmorComponent armorComponent in this._preAllocatedArmorComponents)
			{
				if (armorComponent.Item.Id == id)
				{
					armorComponent.Repairable.Durability = value;
					armorComponent.Buff.TryDisableComponent(armorComponent.Repairable.Durability);
					armorComponent.Item.RaiseRefreshEvent(false, false);
					return;
				}
			}
			GStruct156<Item> gstruct = base.GameWorld.FindItemById(id);
			if (gstruct.Failed)
			{
				string str = "Error: ProcessRpcArmorPointsChange: ";
				Error error = gstruct.Error;
				Debug.LogError(str + ((error != null) ? error.ToString() : null));
				return;
			}
			ArmorComponent itemComponent = gstruct.Value.GetItemComponent<ArmorComponent>();
			if (itemComponent != null)
			{
				itemComponent.Repairable.Durability = value;
				itemComponent.Buff.TryDisableComponent(itemComponent.Repairable.Durability);
				itemComponent.Item.RaiseRefreshEvent(false, false);
			}
		}

		// Token: 0x06008711 RID: 34577 RVA: 0x0048DC00 File Offset: 0x0048BE00
		public void ProcessChangeSkillExperience(GStruct261? packet, bool silent)
		{
			if (base.Skills == null)
			{
				return;
			}
			while (packet != null)
			{
				GStruct261 valueOrDefault = packet.GetValueOrDefault();
				try
				{
					ESkillId skillId = (ESkillId)valueOrDefault.SkillId;
					SkillClass skill = base.Skills.GetSkill(skillId);
					if (skill == null)
					{
						throw new Exception("cant find skill: " + skillId.ToString());
					}
					skill.UpdateFromServer(valueOrDefault, silent);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				packet = valueOrDefault.GetNested<GStruct261>();
			}
		}

		// Token: 0x06008712 RID: 34578 RVA: 0x0048DC88 File Offset: 0x0048BE88
		public void ProcessChangeMasteringExperience(GStruct262? packet, bool silent)
		{
			while (packet != null)
			{
				GStruct262 valueOrDefault = packet.GetValueOrDefault();
				try
				{
					SkillManager skills = base.Skills;
					if (skills != null)
					{
						skills.ChangeMasteringLevel(valueOrDefault.GroupName, valueOrDefault.Value, silent);
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
				packet = valueOrDefault.GetNested<GStruct262>();
			}
		}

		// Token: 0x06008713 RID: 34579 RVA: 0x001D2035 File Offset: 0x001D0235
		public NetworkPlayer()
		{
		}

		// Token: 0x04007097 RID: 28823
		public static readonly EPhraseTrigger[] LocalPhrases = new EPhraseTrigger[]
		{
			EPhraseTrigger.OnAgony,
			EPhraseTrigger.OnBeingHurt,
			EPhraseTrigger.OnBreath,
			EPhraseTrigger.OnDeath
		};

		// Token: 0x04007098 RID: 28824
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04007099 RID: 28825
		[CompilerGenerated]
		private IFrameIndexer iFrameIndexer;

		// Token: 0x020029F4 RID: 10740
		[Serializable]
		public struct ClientShot
		{
			// Token: 0x06012838 RID: 75832 RVA: 0x006899F8 File Offset: 0x00687BF8
			public override string ToString()
			{
				return string.Format("Approved: {0}, BodyPart: {1}, Damage: {2}, LeftBodyPartHealth: {3}, TargetName: {4}", new object[]
				{
					this.Approved,
					(EBodyPart)this.BodyPart,
					this.Damage,
					this.LeftBodyPartHealth,
					this.TargetName
				});
			}

			// Token: 0x0400EF2D RID: 61229
			public bool Approved;

			// Token: 0x0400EF2E RID: 61230
			public int BodyPart;

			// Token: 0x0400EF2F RID: 61231
			public float Damage;

			// Token: 0x0400EF30 RID: 61232
			public float LeftBodyPartHealth;

			// Token: 0x0400EF31 RID: 61233
			public string TargetName;
		}

		// Token: 0x020029F5 RID: 10741
		[CompilerGenerated]
		[Serializable]
		public class Class1379
		{
			// Token: 0x0601283B RID: 75835 RVA: 0x00241765 File Offset: 0x0023F965
			public Item method_0(Slot slot)
			{
				return slot.ContainedItem;
			}

			// Token: 0x0400EF32 RID: 61234
			public static readonly NetworkPlayer.Class1379 class1379_0 = new NetworkPlayer.Class1379();

			// Token: 0x0400EF33 RID: 61235
			public static Func<Slot, Item> func_0;
		}

		// Token: 0x020029F6 RID: 10742
		[CompilerGenerated]
		public class Class1380
		{
			// Token: 0x0601283D RID: 75837 RVA: 0x00241775 File Offset: 0x0023F975
			public bool method_0(Item item)
			{
				return ((item != null) ? item.Id : null) == this.id;
			}

			// Token: 0x0601283E RID: 75838 RVA: 0x0024178E File Offset: 0x0023F98E
			public bool method_1(Item item)
			{
				return item.Id == this.id;
			}

			// Token: 0x0400EF34 RID: 61236
			public string id;
		}
	}
}
