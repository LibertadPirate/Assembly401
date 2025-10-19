using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Ballistics;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018B6 RID: 6326
	public class ArmorComponent : GClass3379
	{
		// Token: 0x17001F8A RID: 8074
		// (get) Token: 0x0600C5C1 RID: 50625 RVA: 0x001FA99B File Offset: 0x001F8B9B
		public MaterialType Material
		{
			get
			{
				return this.Template.Material;
			}
		}

		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x0600C5C2 RID: 50626 RVA: 0x001FA9A8 File Offset: 0x001F8BA8
		public int ArmorClass
		{
			get
			{
				return this.Template.ArmorClass;
			}
		}

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x0600C5C3 RID: 50627 RVA: 0x001FA9B5 File Offset: 0x001F8BB5
		public float SpeedPenalty
		{
			get
			{
				return this.Template.SpeedPenaltyPercent;
			}
		}

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x0600C5C4 RID: 50628 RVA: 0x001FA9C2 File Offset: 0x001F8BC2
		public float MousePenalty
		{
			get
			{
				return this.Template.MousePenalty;
			}
		}

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x0600C5C5 RID: 50629 RVA: 0x001FA9CF File Offset: 0x001F8BCF
		public float WeaponErgonomicPenalty
		{
			get
			{
				return this.Template.WeaponErgonomicPenalty;
			}
		}

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x0600C5C6 RID: 50630 RVA: 0x001FA9DC File Offset: 0x001F8BDC
		public EDeafStrength Deaf
		{
			get
			{
				return this.Template.Deaf;
			}
		}

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x0600C5C7 RID: 50631 RVA: 0x001FA9E9 File Offset: 0x001F8BE9
		public float BluntThroughput
		{
			get
			{
				return this.Template.BluntThroughput;
			}
		}

		// Token: 0x17001F91 RID: 8081
		// (get) Token: 0x0600C5C8 RID: 50632 RVA: 0x001FA9F6 File Offset: 0x001F8BF6
		public EArmorType ArmorType
		{
			get
			{
				return this.Template.ArmorType;
			}
		}

		// Token: 0x17001F92 RID: 8082
		// (get) Token: 0x0600C5C9 RID: 50633 RVA: 0x001FAA03 File Offset: 0x001F8C03
		public bool IsDestroyed
		{
			get
			{
				return this.Repairable.Durability < 0.01f;
			}
		}

		// Token: 0x17001F93 RID: 8083
		// (get) Token: 0x0600C5CA RID: 50634 RVA: 0x0054D134 File Offset: 0x0054B334
		public IEnumerable<EBodyPartColliderType> ArmorColliders
		{
			get
			{
				GClass3391 gclass = this.Item.CurrentAddress as GClass3391;
				if (gclass == null)
				{
					return this.Template.ArmorColliders;
				}
				GClass3125 gclass2 = gclass.Slot as GClass3125;
				if (gclass2 == null)
				{
					return this.Template.ArmorColliders;
				}
				return this.method_0(gclass2);
			}
		}

		// Token: 0x17001F94 RID: 8084
		// (get) Token: 0x0600C5CB RID: 50635 RVA: 0x0054D184 File Offset: 0x0054B384
		public EArmorPlateCollider ArmorPlateCollidersMask
		{
			get
			{
				GClass3391 gclass = this.Item.CurrentAddress as GClass3391;
				if (gclass == null)
				{
					return this.Template.ArmorPlateColliders;
				}
				GClass3125 gclass2 = gclass.Slot as GClass3125;
				if (gclass2 == null)
				{
					return this.Template.ArmorPlateColliders;
				}
				return this.method_1(gclass2);
			}
		}

		// Token: 0x0600C5CC RID: 50636 RVA: 0x001FAA17 File Offset: 0x001F8C17
		public IEnumerable<EBodyPartColliderType> method_0(GClass3125 armorSlot)
		{
			ArmorComponent.Class2281 @class = new ArmorComponent.Class2281(-2);
			@class.armorComponent_0 = this;
			@class.gclass3125_1 = armorSlot;
			return @class;
		}

		// Token: 0x0600C5CD RID: 50637 RVA: 0x001FAA2E File Offset: 0x001F8C2E
		public EArmorPlateCollider method_1(GClass3125 armorSlot)
		{
			return this.Template.ArmorPlateColliders & armorSlot.ArmorPlateColliderMask;
		}

		// Token: 0x0600C5CE RID: 50638 RVA: 0x001FAA42 File Offset: 0x001F8C42
		public IEnumerable<EArmorPlateCollider> GetArmorPlateColliders()
		{
			ArmorComponent.Class2280 @class = new ArmorComponent.Class2280(-2);
			@class.armorComponent_0 = this;
			return @class;
		}

		// Token: 0x0600C5CF RID: 50639 RVA: 0x0054D1D4 File Offset: 0x0054B3D4
		public ArmorComponent(Item item, GInterface383 template, RepairableComponent repairable, BuffComponent buffComponent)
		{
			ArmorComponent.Class2279 @class = new ArmorComponent.Class2279();
			@class.item = item;
			base..ctor(@class.item);
			@class.armorComponent_0 = this;
			this.Template = template;
			this.Repairable = repairable;
			this.Buff = buffComponent;
			@class.item.SafelyAddAttributeToList(new ItemAttributeClass(EItemAttributeId.ArmorZone)
			{
				Name = EItemAttributeId.ArmorZone.GetName(),
				Base = new Func<float>(@class.method_0),
				StringValue = new Func<string>(@class.method_1),
				DisplayType = new Func<EItemAttributeDisplayType>(@class.method_2)
			});
			@class.item.Attributes.Add(new ItemAttributeClass(EItemAttributeId.ArmorClass)
			{
				Name = EItemAttributeId.ArmorClass.GetName(),
				StringValue = new Func<string>(@class.method_3),
				DisplayType = new Func<EItemAttributeDisplayType>(@class.method_4)
			});
			List<ItemAttributeClass> attributes = @class.item.Attributes;
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ArmorMaterial);
			itemAttributeClass.Name = EItemAttributeId.ArmorMaterial.GetName();
			itemAttributeClass.StringValue = new Func<string>(@class.method_5);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(ArmorComponent.Class2278.class2278_0.method_1);
			attributes.Add(itemAttributeClass);
			if (this.ArmorType == EArmorType.Light || this.ArmorType == EArmorType.Heavy)
			{
				List<ItemAttributeClass> attributes2 = @class.item.Attributes;
				ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.ArmorType);
				itemAttributeClass2.Name = EItemAttributeId.ArmorType.GetName();
				itemAttributeClass2.StringValue = new Func<string>(@class.method_6);
				itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(ArmorComponent.Class2278.class2278_0.method_2);
				attributes2.Add(itemAttributeClass2);
			}
		}

		// Token: 0x0600C5D0 RID: 50640 RVA: 0x0054D38C File Offset: 0x0054B58C
		public IEnumerable<string> UniqueLocalizedZones()
		{
			return this.GetArmorPlateColliders().Select(new Func<EArmorPlateCollider, string>(ArmorComponent.Class2278.class2278_0.method_3)).Concat(this.ArmorColliders.Select(new Func<EBodyPartColliderType, string>(ArmorComponent.Class2278.class2278_0.method_4))).Select(new Func<string, string>(ArmorComponent.Class2278.class2278_0.method_5)).Distinct<string>();
		}

		// Token: 0x0600C5D1 RID: 50641 RVA: 0x001FAA52 File Offset: 0x001F8C52
		public virtual bool ShotMatches(EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider)
		{
			if (armorPlateCollider == (EArmorPlateCollider)0)
			{
				return this.ArmorColliders.Contains(colliderType);
			}
			return this.ArmorPlateCollidersMask.HasFlag(armorPlateCollider);
		}

		// Token: 0x0600C5D2 RID: 50642 RVA: 0x0054D41C File Offset: 0x0054B61C
		public bool Deflects(Vector3 shotDirection, Vector3 hitNormal, EftBulletClass shot)
		{
			Vector3 ricochetVals = this.Template.RicochetVals;
			if (ricochetVals.x > 0f)
			{
				float num = Vector3.Angle(-shotDirection, hitNormal);
				if (num > ricochetVals.z)
				{
					float t = Mathf.InverseLerp(90f, ricochetVals.z, num);
					float num2 = Mathf.Lerp(ricochetVals.x, ricochetVals.y, t);
					if (shot.Randoms.GetRandomFloat(shot.RandomSeed) < num2)
					{
						shot.DeflectedBy = this.Item.Id;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600C5D3 RID: 50643 RVA: 0x0054D4AC File Offset: 0x0054B6AC
		public void SetPenetrationStatus(EftBulletClass shot)
		{
			if (this.Repairable.Durability <= 0f)
			{
				return;
			}
			float penetrationPower = shot.PenetrationPower;
			if (GClass659.RealResistance(this.Repairable.Durability, (float)this.Repairable.TemplateDurability, this.ArmorClass, penetrationPower).GetPenetrationChance(penetrationPower) - shot.Randoms.GetRandomFloat(shot.RandomSeed) * 100f < 0f)
			{
				shot.BlockedBy = this.Item.Id;
				Debug.Log(">>> Shot blocked by armor piece");
			}
		}

		// Token: 0x0600C5D4 RID: 50644 RVA: 0x0054D540 File Offset: 0x0054B740
		public float ApplyDamage(ref DamageInfoStruct damageInfo, EBodyPartColliderType colliderType, EArmorPlateCollider armorPlateCollider, bool damageInfoIsLocal, List<ArmorComponent> armorComponents, SkillManager.SkillBuffClass lightVestsDamageReduction, SkillManager.SkillBuffClass heavyVestsDamageReduction)
		{
			EDamageType damageType = damageInfo.DamageType;
			if (!damageType.IsWeaponInduced() && damageType != EDamageType.GrenadeFragment)
			{
				return 0f;
			}
			Player player = (damageInfo.Player != null) ? Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(damageInfo.Player.iPlayer.ProfileId) : null;
			if (player != null)
			{
				this.TryShatter(player, damageInfoIsLocal);
			}
			if (this.Repairable.Durability <= 0f)
			{
				return 0f;
			}
			if (damageInfo.DeflectedBy != null)
			{
				damageInfo.Damage /= 2f;
				damageInfo.ArmorDamage /= 2f;
				damageInfo.PenetrationPower /= 2f;
			}
			float num = this.Template.BluntThroughput;
			if (this.Template.ArmorType == EArmorType.Heavy)
			{
				num *= 1f - heavyVestsDamageReduction;
			}
			GClass3391 gclass = this.Item.CurrentAddress as GClass3391;
			if (gclass != null)
			{
				GClass3125 gclass2 = gclass.Slot as GClass3125;
				if (gclass2 != null && gclass2.BluntDamageReduceFromSoftArmor)
				{
					num *= Singleton<BackendConfigSettingsClass>.Instance.BluntDamageReduceFromSoftArmorMod;
				}
			}
			float penetrationPower = damageInfo.PenetrationPower;
			ArmorResistanceStruct armorResistanceStruct = GClass659.RealResistance(this.Repairable.Durability, (float)this.Repairable.TemplateDurability, this.ArmorClass, penetrationPower);
			float num2;
			if (!(damageInfo.BlockedBy == this.Item.Id) && !(damageInfo.DeflectedBy == this.Item.Id))
			{
				if (armorPlateCollider != (EArmorPlateCollider)0)
				{
					damageInfo.Damage = 0f;
				}
				damageInfo.Damage *= armorResistanceStruct.CF;
				damageInfo.PenetrationPower *= armorResistanceStruct.CF;
				num2 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(penetrationPower / armorResistanceStruct.ArmorClassResistance, 0.5f, 0.9f) * Singleton<BackendConfigSettingsClass>.Instance.ArmorMaterials[this.Template.ArmorMaterial].Destructibility;
				if (this.Template.ArmorType == EArmorType.Light && damageInfo.DamageType == EDamageType.Melee)
				{
					damageInfo.Damage *= 1f - lightVestsDamageReduction;
				}
			}
			else
			{
				num2 = damageInfo.PenetrationPower * damageInfo.ArmorDamage * Mathf.Clamp(penetrationPower / armorResistanceStruct.ArmorClassResistance, 0.6f, 1.1f) * Singleton<BackendConfigSettingsClass>.Instance.ArmorMaterials[this.Template.ArmorMaterial].Destructibility;
				damageInfo.Damage *= num * Mathf.Clamp(1f - 0.03f * (armorResistanceStruct.RealResistance - penetrationPower), 0.2f, 1f);
				damageInfo.StaminaBurnRate *= ((num > 0f) ? (3f / Mathf.Sqrt(num)) : 1f);
			}
			if (this.Buff.IsActive && this.Buff.BuffType == ERepairBuffType.DamageReduction)
			{
				damageInfo.Damage *= (float)this.Buff.DamageReduction;
			}
			num2 = Mathf.Max(1f, num2);
			this.ApplyDurabilityDamage(num2, armorComponents);
			return num2;
		}

		// Token: 0x0600C5D5 RID: 50645 RVA: 0x0054D8CC File Offset: 0x0054BACC
		public void TryShatter(Player damageSource, bool damageInfoIsLocal = true)
		{
			if (this.Material != MaterialType.GlassVisor)
			{
				return;
			}
			FaceShieldComponent itemComponent = this.Item.GetItemComponent<FaceShieldComponent>();
			if (itemComponent == null)
			{
				return;
			}
			itemComponent.StoreValidationTimestamp();
			if (damageSource == null)
			{
				return;
			}
			damageSource.FaceshieldMarkOperation(itemComponent, damageInfoIsLocal);
		}

		// Token: 0x14000359 RID: 857
		// (add) Token: 0x0600C5D6 RID: 50646 RVA: 0x0054D90C File Offset: 0x0054BB0C
		// (remove) Token: 0x0600C5D7 RID: 50647 RVA: 0x0054D940 File Offset: 0x0054BB40
		public static event Action<string, float, List<ArmorComponent>> OnDurabilityChanged
		{
			[CompilerGenerated]
			add
			{
				Action<string, float, List<ArmorComponent>> action = ArmorComponent.action_0;
				Action<string, float, List<ArmorComponent>> action2;
				do
				{
					action2 = action;
					Action<string, float, List<ArmorComponent>> value2 = (Action<string, float, List<ArmorComponent>>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<string, float, List<ArmorComponent>>>(ref ArmorComponent.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<string, float, List<ArmorComponent>> action = ArmorComponent.action_0;
				Action<string, float, List<ArmorComponent>> action2;
				do
				{
					action2 = action;
					Action<string, float, List<ArmorComponent>> value2 = (Action<string, float, List<ArmorComponent>>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<string, float, List<ArmorComponent>>>(ref ArmorComponent.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600C5D8 RID: 50648 RVA: 0x0054D974 File Offset: 0x0054BB74
		public void ApplyDurabilityDamage(float armorDamage, List<ArmorComponent> armorComponents)
		{
			this.Repairable.Durability -= armorDamage;
			this.Buff.TryDisableComponent(this.Repairable.Durability);
			if (this.Repairable.Durability < 0f)
			{
				this.Repairable.Durability = 0f;
			}
			this.Item.RaiseRefreshEvent(false, false);
			Action<string, float, List<ArmorComponent>> action = ArmorComponent.action_0;
			if (action == null)
			{
				return;
			}
			action(this.Item.Id, this.Repairable.Durability, armorComponents);
		}

		// Token: 0x0600C5D9 RID: 50649 RVA: 0x001FAA7A File Offset: 0x001F8C7A
		public float ApplyExplosionDurabilityDamage(float armorDamage, DamageInfoStruct damageInfo, List<ArmorComponent> armorComponents)
		{
			armorDamage *= Singleton<BackendConfigSettingsClass>.Instance.ArmorMaterials[this.Template.ArmorMaterial].ExplosionDestructibility;
			this.method_2(damageInfo, armorDamage);
			this.ApplyDurabilityDamage(armorDamage, armorComponents);
			return armorDamage;
		}

		// Token: 0x0600C5DA RID: 50650 RVA: 0x0054DA00 File Offset: 0x0054BC00
		public void method_2(DamageInfoStruct damageInfo, float modifiedArmorDamage)
		{
			if (modifiedArmorDamage / (float)this.Repairable.TemplateDurability < 0.4f)
			{
				return;
			}
			IPlayerOwner player = damageInfo.Player;
			bool flag;
			if (player == null)
			{
				flag = (null != null);
			}
			else
			{
				IPlayer iPlayer = player.iPlayer;
				flag = (((iPlayer != null) ? iPlayer.ProfileId : null) != null);
			}
			if (!flag)
			{
				return;
			}
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(damageInfo.Player.iPlayer.ProfileId);
			if (alivePlayerByProfileID == null)
			{
				return;
			}
			this.TryShatter(alivePlayerByProfileID, true);
		}

		// Token: 0x0600C5DB RID: 50651 RVA: 0x0054DA74 File Offset: 0x0054BC74
		public override string ToString()
		{
			string format = "[Armor] class {0}, ({1}/{2}), zones: {3}";
			object[] array = new object[4];
			array[0] = this.ArmorClass;
			array[1] = this.Repairable.Durability;
			array[2] = this.Repairable.MaxDurability;
			int num = 3;
			object obj;
			if (!this.ArmorColliders.Any<EBodyPartColliderType>())
			{
				obj = "None";
			}
			else
			{
				obj = string.Join(", ", this.ArmorColliders.Select(new Func<EBodyPartColliderType, string>(ArmorComponent.Class2278.class2278_0.method_6)).ToArray<string>());
			}
			array[num] = obj;
			return string.Format(format, array);
		}

		// Token: 0x04009BDE RID: 39902
		public readonly GInterface383 Template;

		// Token: 0x04009BDF RID: 39903
		public readonly RepairableComponent Repairable;

		// Token: 0x04009BE0 RID: 39904
		public readonly BuffComponent Buff;

		// Token: 0x04009BE1 RID: 39905
		[CompilerGenerated]
		private static Action<string, float, List<ArmorComponent>> action_0;

		// Token: 0x020030D3 RID: 12499
		[CompilerGenerated]
		[Serializable]
		public class Class2278
		{
			// Token: 0x06013DBA RID: 81338 RVA: 0x006DD808 File Offset: 0x006DBA08
			public string method_0(CompositeArmorComponent x)
			{
				return x.Item.ShortName.Localized(null) + ": " + x.ArmorClass.ToString();
			}

			// Token: 0x06013DBB RID: 81339 RVA: 0x0024FA78 File Offset: 0x0024DC78
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013DBC RID: 81340 RVA: 0x0024FA7B File Offset: 0x0024DC7B
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013DBD RID: 81341 RVA: 0x0024FA7E File Offset: 0x0024DC7E
			public string method_3(EArmorPlateCollider apc)
			{
				return apc.ToString();
			}

			// Token: 0x06013DBE RID: 81342 RVA: 0x0024FA8D File Offset: 0x0024DC8D
			public string method_4(EBodyPartColliderType ac)
			{
				return ac.ToString();
			}

			// Token: 0x06013DBF RID: 81343 RVA: 0x0024FA9C File Offset: 0x0024DC9C
			public string method_5(string zone)
			{
				return ("Armor Zone " + zone).Localized(null);
			}

			// Token: 0x06013DC0 RID: 81344 RVA: 0x0024FAAF File Offset: 0x0024DCAF
			public string method_6(EBodyPartColliderType x)
			{
				return x.ToString();
			}

			// Token: 0x0401091B RID: 67867
			public static readonly ArmorComponent.Class2278 class2278_0 = new ArmorComponent.Class2278();

			// Token: 0x0401091C RID: 67868
			public static Func<CompositeArmorComponent, string> func_0;

			// Token: 0x0401091D RID: 67869
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x0401091E RID: 67870
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x0401091F RID: 67871
			public static Func<EArmorPlateCollider, string> func_3;

			// Token: 0x04010920 RID: 67872
			public static Func<EBodyPartColliderType, string> func_4;

			// Token: 0x04010921 RID: 67873
			public static Func<string, string> func_5;

			// Token: 0x04010922 RID: 67874
			public static Func<EBodyPartColliderType, string> func_6;
		}

		// Token: 0x020030D4 RID: 12500
		[CompilerGenerated]
		public class Class2279
		{
			// Token: 0x06013DC2 RID: 81346 RVA: 0x0024FAC6 File Offset: 0x0024DCC6
			public float method_0()
			{
				return (float)this.armorComponent_0.UniqueLocalizedZones().Count<string>();
			}

			// Token: 0x06013DC3 RID: 81347 RVA: 0x006DD840 File Offset: 0x006DBA40
			public string method_1()
			{
				IEnumerable<string> values = this.armorComponent_0.UniqueLocalizedZones();
				return string.Join("\n", values);
			}

			// Token: 0x06013DC4 RID: 81348 RVA: 0x0024FAD9 File Offset: 0x0024DCD9
			public EItemAttributeDisplayType method_2()
			{
				if (this.armorComponent_0.UniqueLocalizedZones().Count<string>() <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013DC5 RID: 81349 RVA: 0x006DD864 File Offset: 0x006DBA64
			public string method_3()
			{
				CompositeArmorComponent[] array = this.item.GetItemComponentsInChildren(true).ToArray<CompositeArmorComponent>();
				if (array.Length > 1)
				{
					return array.Select(new Func<CompositeArmorComponent, string>(ArmorComponent.Class2278.class2278_0.method_0)).CastToStringValue("\n", true);
				}
				return this.armorComponent_0.ArmorClass.ToString();
			}

			// Token: 0x06013DC6 RID: 81350 RVA: 0x0024FAF1 File Offset: 0x0024DCF1
			public EItemAttributeDisplayType method_4()
			{
				if (this.item.GetItemComponentsInChildren(true).ToArray<CompositeArmorComponent>().Length <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013DC7 RID: 81351 RVA: 0x006DD8D0 File Offset: 0x006DBAD0
			public string method_5()
			{
				return ("Mat" + this.armorComponent_0.Template.ArmorMaterial.ToString()).Localized(null);
			}

			// Token: 0x06013DC8 RID: 81352 RVA: 0x006DD90C File Offset: 0x006DBB0C
			public string method_6()
			{
				return this.armorComponent_0.ArmorType.ToString().Localized(null);
			}

			// Token: 0x04010923 RID: 67875
			public ArmorComponent armorComponent_0;

			// Token: 0x04010924 RID: 67876
			public Item item;
		}
	}
}
