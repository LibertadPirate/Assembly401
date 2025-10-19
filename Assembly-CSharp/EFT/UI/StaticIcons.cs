using System;
using System.Collections.Generic;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DE1 RID: 7649
	[Serializable]
	public class StaticIcons : ScriptableObject
	{
		// Token: 0x0600EA64 RID: 60004 RVA: 0x005B9784 File Offset: 0x005B7984
		[CanBeNull]
		public Sprite GetItemTypeIcon(EItemType type)
		{
			Sprite result;
			if (!this.ItemTypeSprites.TryGetValue(type, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x0600EA65 RID: 60005 RVA: 0x005B97A4 File Offset: 0x005B79A4
		[CanBeNull]
		public Sprite GetSmallCurrencySign(MongoID? templateId, bool nullable = false)
		{
			ECurrencyType key;
			Sprite result;
			if (GClass3130.TryGetCurrencyType(templateId, out key) && this.CurrencyTypeSmallSprites.TryGetValue(key, out result))
			{
				return result;
			}
			if (!nullable)
			{
				return this.BarterSign;
			}
			return null;
		}

		// Token: 0x0600EA66 RID: 60006 RVA: 0x005B97D8 File Offset: 0x005B79D8
		public Sprite GetBigCurrencySign(MongoID? templateId)
		{
			ECurrencyType key;
			Sprite result;
			if (GClass3130.TryGetCurrencyType(templateId, out key) && this.CurrencyTypeBigSprites.TryGetValue(key, out result))
			{
				return result;
			}
			return this.BarterSign;
		}

		// Token: 0x0600EA67 RID: 60007 RVA: 0x005B9808 File Offset: 0x005B7A08
		[CanBeNull]
		public Sprite GetQuestIcon(Condition condition)
		{
			ConditionCounterCreator conditionCounterCreator = condition as ConditionCounterCreator;
			if (conditionCounterCreator != null)
			{
				return this.QuestTypeSprites[conditionCounterCreator.type];
			}
			if (condition is ConditionHandoverItem || condition is ConditionFindItem)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.PickUp];
			}
			if (condition is ConditionTraderStanding)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Standing];
			}
			if (condition is ConditionVisitPlace)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Exploration];
			}
			if (condition is ConditionStatistic || condition is ConditionQuest || condition is ConditionAchievementUnlocked || condition is ConditionLevel || condition is ConditionPrestigeLevel)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Levelling];
			}
			if (condition is ConditionSkill)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Skill];
			}
			if (condition is ConditionTraderLoyalty)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Loyalty];
			}
			if (condition is ConditionExperience)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Experience];
			}
			if (condition is ConditionSellItemToTrader || condition is ConditionGlobalVariableValue)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Merchant];
			}
			if (condition is ConditionLeaveItemAtLocation)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.Levelling];
			}
			if (condition is ConditionWeaponAssembly)
			{
				return this.QuestTypeSprites[RawQuestClass.EQuestType.WeaponAssembly];
			}
			if (!(condition is ConditionHideoutArea))
			{
				Debug.LogFormat("no sprite for condition: {0}", new object[]
				{
					condition.GetType()
				});
				return null;
			}
			return this.QuestTypeSprites[RawQuestClass.EQuestType.Levelling];
		}

		// Token: 0x0600EA68 RID: 60008 RVA: 0x005B998C File Offset: 0x005B7B8C
		public Sprite GetAttributeIcon(Enum id)
		{
			Sprite sprite = null;
			if (id is EItemAttributeId)
			{
				EItemAttributeId key = (EItemAttributeId)id;
				this.ItemAttributeSprites.TryGetValue(key, out sprite);
			}
			else if (id is EHealthFactorType)
			{
				EHealthFactorType key2 = (EHealthFactorType)id;
				this.HealEffectSprites.TryGetValue(key2, out sprite);
			}
			else if (id is EDamageEffectType)
			{
				EDamageEffectType key3 = (EDamageEffectType)id;
				this.DamageEffectSprites.TryGetValue(key3, out sprite);
			}
			else if (id is EStimulatorBuffType)
			{
				EStimulatorBuffType key4 = (EStimulatorBuffType)id;
				this.StimulatorBuffSprites.TryGetValue(key4, out sprite);
			}
			else
			{
				Debug.LogError("Unexpected id type");
			}
			if (sprite == null)
			{
				Debug.LogError(string.Format("There is no sprite with id {0}", id));
			}
			return sprite;
		}

		// Token: 0x0600EA69 RID: 60009 RVA: 0x005B9A44 File Offset: 0x005B7C44
		public Sprite GetStatGroupIcon(EStatGroupId groupId)
		{
			Sprite sprite;
			if (this.StatGroupSprites.TryGetValue(groupId, out sprite) && sprite != null)
			{
				return sprite;
			}
			Debug.LogError("There is no sprite with id " + groupId.ToString());
			return null;
		}

		// Token: 0x0600EA6A RID: 60010 RVA: 0x005B9A8C File Offset: 0x005B7C8C
		public Sprite GetHideoutCustomizationIcon(string itemId)
		{
			if (this._hideoutCustomizationIcons == null)
			{
				this._hideoutCustomizationIcons = Resources.Load<HideoutCustomizationIcons>("UI/Hideout/HideoutCustomizationIcons");
			}
			Sprite sprite = this._hideoutCustomizationIcons.GetSprite(itemId);
			if (sprite != null)
			{
				return sprite;
			}
			Debug.LogError("There is no hideout customization item sprite with id " + itemId);
			return null;
		}

		// Token: 0x0400B1E3 RID: 45539
		public const string ASSET_NAME = "Static Icons";

		// Token: 0x0400B1E4 RID: 45540
		public StaticIcons.ItemTypeToSpriteDictionary ItemTypeSprites = new StaticIcons.ItemTypeToSpriteDictionary();

		// Token: 0x0400B1E5 RID: 45541
		public StaticIcons.QuestTypeToSpriteDictionary QuestTypeSprites = new StaticIcons.QuestTypeToSpriteDictionary();

		// Token: 0x0400B1E6 RID: 45542
		public StaticIcons.QuestIconTypeToSpriteDictionary QuestIconTypeSprites = new StaticIcons.QuestIconTypeToSpriteDictionary();

		// Token: 0x0400B1E7 RID: 45543
		public StaticIcons.BuffIdToSpriteDictionary BuffIdSprites = new StaticIcons.BuffIdToSpriteDictionary();

		// Token: 0x0400B1E8 RID: 45544
		public StaticIcons.SkillIdToSpriteDictionary SkillIdSprites = new StaticIcons.SkillIdToSpriteDictionary();

		// Token: 0x0400B1E9 RID: 45545
		public StaticIcons.StatGroupIdToSpriteDictionary StatGroupSprites = new StaticIcons.StatGroupIdToSpriteDictionary();

		// Token: 0x0400B1EA RID: 45546
		public StaticIcons.DamageResultToSpriteDictionary DamageResultSprites = new StaticIcons.DamageResultToSpriteDictionary();

		// Token: 0x0400B1EB RID: 45547
		public StaticIcons.NotificationIconTypeToSpriteDictionary NotificationSprites = new StaticIcons.NotificationIconTypeToSpriteDictionary();

		// Token: 0x0400B1EC RID: 45548
		public StaticIcons.GestureToSpriteDictionary GestureSprites = new StaticIcons.GestureToSpriteDictionary();

		// Token: 0x0400B1ED RID: 45549
		public StaticIcons.TraderDialogLineSpriteDictionary DialogLineSprites = new StaticIcons.TraderDialogLineSpriteDictionary();

		// Token: 0x0400B1EE RID: 45550
		public StaticIcons.WishlistIconSpriteDictionary WishlistSprites = new StaticIcons.WishlistIconSpriteDictionary();

		// Token: 0x0400B1EF RID: 45551
		public StaticIcons.WishlistIconSpriteDictionary WishlistSpritesOutline = new StaticIcons.WishlistIconSpriteDictionary();

		// Token: 0x0400B1F0 RID: 45552
		[Header("Attributes")]
		public StaticIcons.ItemAttributeIdToSpriteDictionary ItemAttributeSprites = new StaticIcons.ItemAttributeIdToSpriteDictionary();

		// Token: 0x0400B1F1 RID: 45553
		public StaticIcons.HealthFactorTypeToSpriteDictionary HealEffectSprites = new StaticIcons.HealthFactorTypeToSpriteDictionary();

		// Token: 0x0400B1F2 RID: 45554
		public StaticIcons.DamageEffectTypeToSpriteDictionary DamageEffectSprites = new StaticIcons.DamageEffectTypeToSpriteDictionary();

		// Token: 0x0400B1F3 RID: 45555
		public StaticIcons.StimulatorBuffTypeToSpriteDictionary StimulatorBuffSprites = new StaticIcons.StimulatorBuffTypeToSpriteDictionary();

		// Token: 0x0400B1F4 RID: 45556
		[Header("Currencies")]
		public StaticIcons.CurrencyTypeToSpriteDictionary CurrencyTypeSmallSprites = new StaticIcons.CurrencyTypeToSpriteDictionary();

		// Token: 0x0400B1F5 RID: 45557
		public StaticIcons.CurrencyTypeToSpriteDictionary CurrencyTypeBigSprites = new StaticIcons.CurrencyTypeToSpriteDictionary();

		// Token: 0x0400B1F6 RID: 45558
		public Sprite BarterSign;

		// Token: 0x0400B1F7 RID: 45559
		[Header("Misc")]
		public Sprite YesCheck;

		// Token: 0x0400B1F8 RID: 45560
		public Sprite NoCheck;

		// Token: 0x0400B1F9 RID: 45561
		public Sprite TogglableOn;

		// Token: 0x0400B1FA RID: 45562
		public Sprite TogglableOff;

		// Token: 0x0400B1FB RID: 45563
		[Header("Health Effects")]
		public StaticIcons.EffectSprites EffectIcons = new StaticIcons.EffectSprites();

		// Token: 0x0400B1FC RID: 45564
		private HideoutCustomizationIcons _hideoutCustomizationIcons;

		// Token: 0x0200343C RID: 13372
		[Serializable]
		public class ItemTypeToSpriteDictionary : SerializableEnumDictionary<EItemType, Sprite>
		{
		}

		// Token: 0x0200343D RID: 13373
		[Serializable]
		public class QuestTypeToSpriteDictionary : SerializableEnumDictionary<RawQuestClass.EQuestType, Sprite>
		{
		}

		// Token: 0x0200343E RID: 13374
		[Serializable]
		public class QuestIconTypeToSpriteDictionary : SerializableEnumDictionary<EQuestIconType, Sprite>
		{
		}

		// Token: 0x0200343F RID: 13375
		[Serializable]
		public class BuffIdToSpriteDictionary : SerializableEnumDictionary<EBuffId, Sprite>
		{
		}

		// Token: 0x02003440 RID: 13376
		[Serializable]
		public class SkillIdToSpriteDictionary : SerializableEnumDictionary<ESkillId, Sprite>
		{
		}

		// Token: 0x02003441 RID: 13377
		[Serializable]
		public class StatGroupIdToSpriteDictionary : SerializableEnumDictionary<EStatGroupId, Sprite>
		{
		}

		// Token: 0x02003442 RID: 13378
		[Serializable]
		public class DamageResultToSpriteDictionary : SerializableEnumDictionary<GClass2200.EDamageResult, Sprite>
		{
		}

		// Token: 0x02003443 RID: 13379
		[Serializable]
		public class NotificationIconTypeToSpriteDictionary : SerializableEnumDictionary<ENotificationIconType, Sprite>
		{
		}

		// Token: 0x02003444 RID: 13380
		[Serializable]
		public class GestureToSpriteDictionary : SerializableEnumDictionary<EInteraction, Sprite>
		{
		}

		// Token: 0x02003445 RID: 13381
		[Serializable]
		public class ItemAttributeIdToSpriteDictionary : SerializableEnumDictionary<EItemAttributeId, Sprite>
		{
		}

		// Token: 0x02003446 RID: 13382
		[Serializable]
		public class HealthFactorTypeToSpriteDictionary : SerializableEnumDictionary<EHealthFactorType, Sprite>
		{
		}

		// Token: 0x02003447 RID: 13383
		[Serializable]
		public class DamageEffectTypeToSpriteDictionary : SerializableEnumDictionary<EDamageEffectType, Sprite>
		{
		}

		// Token: 0x02003448 RID: 13384
		[Serializable]
		public class StimulatorBuffTypeToSpriteDictionary : SerializableEnumDictionary<EStimulatorBuffType, Sprite>
		{
		}

		// Token: 0x02003449 RID: 13385
		[Serializable]
		public class CurrencyTypeToSpriteDictionary : SerializableEnumDictionary<ECurrencyType, Sprite>
		{
		}

		// Token: 0x0200344A RID: 13386
		[Serializable]
		public class TraderDialogLineSpriteDictionary : SerializableEnumDictionary<GClass3666.EDialogLineIconType, Sprite>
		{
		}

		// Token: 0x0200344B RID: 13387
		[Serializable]
		public class WishlistIconSpriteDictionary : SerializableEnumDictionary<EWishlistGroup, Sprite>
		{
		}

		// Token: 0x0200344C RID: 13388
		[Serializable]
		public class EffectSprites : ISerializationCallbackReceiver
		{
			// Token: 0x06014B22 RID: 84770 RVA: 0x00258983 File Offset: 0x00256B83
			public void OnBeforeSerialize()
			{
			}

			// Token: 0x06014B23 RID: 84771 RVA: 0x006F94A4 File Offset: 0x006F76A4
			public void OnAfterDeserialize()
			{
				this.EffectIcons.Clear();
				this.EffectIcons.Add(typeof(GInterface355), this.ZombieInfection);
				this.EffectIcons.Add(typeof(GInterface358), this.Painkiller);
				this.EffectIcons.Add(typeof(GInterface361), this.Tremor);
				this.EffectIcons.Add(typeof(GInterface342), this.Fracture);
				this.EffectIcons.Add(typeof(GInterface344), this.Exhaustion);
				this.EffectIcons.Add(typeof(GInterface363), this.TunnelVision);
				this.EffectIcons.Add(typeof(GInterface343), this.Dehydration);
				this.EffectIcons.Add(typeof(GInterface352), this.Contusion);
				this.EffectIcons.Add(typeof(GInterface362), this.Wound);
				this.EffectIcons.Add(typeof(GInterface339), this.LightBleeding);
				this.EffectIcons.Add(typeof(GInterface340), this.HeavyBleeding);
				this.EffectIcons.Add(typeof(GInterface357), this.Pain);
				this.EffectIcons.Add(typeof(GInterface350), this.Berserk);
				this.EffectIcons.Add(typeof(GInterface360), this.Stun);
				this.EffectIcons.Add(typeof(GInterface366), this.ChronicStaminaFatigue);
				this.EffectIcons.Add(typeof(GInterface364), this.Encumbered);
				this.EffectIcons.Add(typeof(GInterface365), this.OverEncumbered);
				this.EffectIcons.Add(typeof(IPlayerBuff), this.StimulatorBuff);
				this.EffectIcons.Add(typeof(GInterface324), this.StimulatorDebuff);
				this.EffectIcons.Add(typeof(GInterface346), this.Intoxication);
				this.EffectIcons.Add(typeof(GInterface347), this.LethalIntoxication);
				this.EffectIcons.Add(typeof(GInterface367), this.ImmunityPreventedContamination);
				this.EffectIcons.Add(typeof(GInterface368), this.HalloweenBuff);
				this.EffectIcons.Add(typeof(GInterface369), this.MisfireEffect);
				this.EffectIcons.Add(typeof(GInterface370), this.MisfireEffect);
				this.EffectIcons.Add(typeof(GInterface371), this.PanicEffect);
				this.EffectIcons.Add(typeof(GInterface379), this.MildMusclePain);
				this.EffectIcons.Add(typeof(GInterface380), this.SevereMusclePain);
				this.EffectIcons.Add(typeof(GInterface372), this.Frostbite);
			}

			// Token: 0x0401160A RID: 71178
			public Sprite Painkiller;

			// Token: 0x0401160B RID: 71179
			public Sprite Tremor;

			// Token: 0x0401160C RID: 71180
			public Sprite Fracture;

			// Token: 0x0401160D RID: 71181
			public Sprite Exhaustion;

			// Token: 0x0401160E RID: 71182
			public Sprite TunnelVision;

			// Token: 0x0401160F RID: 71183
			public Sprite Dehydration;

			// Token: 0x04011610 RID: 71184
			public Sprite Contusion;

			// Token: 0x04011611 RID: 71185
			public Sprite Wound;

			// Token: 0x04011612 RID: 71186
			public Sprite LightBleeding;

			// Token: 0x04011613 RID: 71187
			public Sprite HeavyBleeding;

			// Token: 0x04011614 RID: 71188
			public Sprite Pain;

			// Token: 0x04011615 RID: 71189
			public Sprite Berserk;

			// Token: 0x04011616 RID: 71190
			public Sprite Stun;

			// Token: 0x04011617 RID: 71191
			public Sprite StimulatorBuff;

			// Token: 0x04011618 RID: 71192
			public Sprite StimulatorDebuff;

			// Token: 0x04011619 RID: 71193
			public Sprite ChronicStaminaFatigue;

			// Token: 0x0401161A RID: 71194
			public Sprite Encumbered;

			// Token: 0x0401161B RID: 71195
			public Sprite OverEncumbered;

			// Token: 0x0401161C RID: 71196
			public Sprite Intoxication;

			// Token: 0x0401161D RID: 71197
			public Sprite LethalIntoxication;

			// Token: 0x0401161E RID: 71198
			public Sprite ImmunityPreventedContamination;

			// Token: 0x0401161F RID: 71199
			public Sprite HalloweenBuff;

			// Token: 0x04011620 RID: 71200
			public Sprite MisfireEffect;

			// Token: 0x04011621 RID: 71201
			public Sprite PanicEffect;

			// Token: 0x04011622 RID: 71202
			public Sprite MildMusclePain;

			// Token: 0x04011623 RID: 71203
			public Sprite SevereMusclePain;

			// Token: 0x04011624 RID: 71204
			public Sprite ZombieInfection;

			// Token: 0x04011625 RID: 71205
			public Sprite Frostbite;

			// Token: 0x04011626 RID: 71206
			[NonSerialized]
			public readonly Dictionary<Type, Sprite> EffectIcons = new Dictionary<Type, Sprite>(30);
		}
	}
}
