using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace EFT
{
	// Token: 0x02000FA9 RID: 4009
	public class BonusController
	{
		// Token: 0x140001A9 RID: 425
		// (add) Token: 0x06007CEF RID: 31983 RVA: 0x0046C858 File Offset: 0x0046AA58
		// (remove) Token: 0x06007CF0 RID: 31984 RVA: 0x0046C890 File Offset: 0x0046AA90
		public event Action<bool, EBonusType> OnBonusChanged;

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06007CF1 RID: 31985 RVA: 0x001CB6CC File Offset: 0x001C98CC
		public float Single_0
		{
			get
			{
				SkillManager skillManager = this.SkillManager;
				if (skillManager == null)
				{
					return 0f;
				}
				return skillManager.ZoneBonusBoost.Value;
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06007CF2 RID: 31986 RVA: 0x001CB6E8 File Offset: 0x001C98E8
		// (set) Token: 0x06007CF3 RID: 31987 RVA: 0x001CB6F0 File Offset: 0x001C98F0
		[JsonIgnore]
		public string StashTemplateId { get; set; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06007CF4 RID: 31988 RVA: 0x001CB6F9 File Offset: 0x001C98F9
		[JsonIgnore]
		public IEnumerable<EBonusType> ActiveBonuses
		{
			get
			{
				BonusController.Class1135 @class = new BonusController.Class1135(-2);
				@class.bonusController_0 = this;
				return @class;
			}
		}

		// Token: 0x06007CF5 RID: 31989 RVA: 0x0046C8C8 File Offset: 0x0046AAC8
		public BonusController(IEnumerable<SkillBonusAbstractClass> bonuses, SkillManager skillManager)
		{
			foreach (SkillBonusAbstractClass bonus in bonuses)
			{
				this.AddBonus(bonus, false);
			}
			this.method_0(skillManager);
		}

		// Token: 0x06007CF6 RID: 31990 RVA: 0x0046C92C File Offset: 0x0046AB2C
		public void method_0(SkillManager skillManager)
		{
			if (this.SkillManager != null)
			{
				this.SkillManager.OnSkillLevelChanged -= this.method_1;
			}
			this.SkillManager = skillManager;
			this.SkillManager.OnSkillLevelChanged += this.method_1;
			this.method_2();
		}

		// Token: 0x06007CF7 RID: 31991 RVA: 0x001CB709 File Offset: 0x001C9909
		public void method_1(AbstractSkillClass baseSkill)
		{
			if (baseSkill.Id != ESkillId.HideoutManagement)
			{
				return;
			}
			this.method_2();
		}

		// Token: 0x06007CF8 RID: 31992 RVA: 0x0046C97C File Offset: 0x0046AB7C
		public void method_2()
		{
			foreach (KeyValuePair<Enum, BonusController.Class1131> keyValuePair in this.ActiveBonuses_1)
			{
				Enum @enum;
				BonusController.Class1131 @class;
				keyValuePair.Deconstruct(out @enum, out @class);
				@class.SetBoost((double)this.Single_0);
			}
		}

		// Token: 0x06007CF9 RID: 31993 RVA: 0x0046C9E4 File Offset: 0x0046ABE4
		public void method_3(SkillBonusAbstractClass bonus)
		{
			GClass1817 gclass = bonus as GClass1817;
			if (gclass != null)
			{
				gclass.BoostValue = (double)this.Single_0;
			}
		}

		// Token: 0x06007CFA RID: 31994 RVA: 0x0046CA08 File Offset: 0x0046AC08
		public void AddBonus(SkillBonusAbstractClass bonus, bool silent = false)
		{
			if (bonus == null)
			{
				return;
			}
			this.method_3(bonus);
			GClass1816 gclass = bonus as GClass1816;
			if (gclass != null)
			{
				this.StashTemplateId = gclass.TemplateId;
			}
			BonusController.Class1131 @class;
			if (!this.ActiveBonuses_1.TryGetValue(bonus.TargetType, out @class))
			{
				this.ActiveBonuses_1.Add(bonus.TargetType, new BonusController.Class1131(bonus));
			}
			else
			{
				@class.Add(bonus);
			}
			if (!silent)
			{
				Action<bool, EBonusType> onBonusChanged = this.OnBonusChanged;
				if (onBonusChanged == null)
				{
					return;
				}
				onBonusChanged(true, bonus.BonusType);
			}
		}

		// Token: 0x06007CFB RID: 31995 RVA: 0x0046CA8C File Offset: 0x0046AC8C
		public void RemoveBonus(SkillBonusAbstractClass bonus, bool silent = false)
		{
			if (bonus == null)
			{
				return;
			}
			BonusController.Class1131 @class;
			if (!this.ActiveBonuses_1.TryGetValue(bonus.TargetType, out @class))
			{
				return;
			}
			@class.Remove(bonus);
			if (@class.Result == null)
			{
				this.ActiveBonuses_1.Remove(bonus.TargetType);
			}
			if (!silent)
			{
				Action<bool, EBonusType> onBonusChanged = this.OnBonusChanged;
				if (onBonusChanged == null)
				{
					return;
				}
				onBonusChanged(false, bonus.BonusType);
			}
		}

		// Token: 0x06007CFC RID: 31996 RVA: 0x0046CAF0 File Offset: 0x0046ACF0
		public bool HasBonus(EBonusType type)
		{
			BonusController.Class1131 @class;
			return this.ActiveBonuses_1.TryGetValue(type, out @class) && @class.HasBonus();
		}

		// Token: 0x06007CFD RID: 31997 RVA: 0x001CB71C File Offset: 0x001C991C
		public double Calculate(SkillClass skill, double input)
		{
			input = this.method_4(skill.Class, input);
			return this.method_4(skill.Id, input);
		}

		// Token: 0x06007CFE RID: 31998 RVA: 0x001CB746 File Offset: 0x001C9946
		public double Calculate(EBonusType type, double input)
		{
			return this.method_4(type, input);
		}

		// Token: 0x06007CFF RID: 31999 RVA: 0x0046CB1C File Offset: 0x0046AD1C
		public double method_4(Enum type, double input)
		{
			BonusController.Class1131 @class;
			if (!this.ActiveBonuses_1.TryGetValue(type, out @class))
			{
				return input;
			}
			return @class.CalculateValue(input);
		}

		// Token: 0x06007D00 RID: 32000 RVA: 0x0046CB44 File Offset: 0x0046AD44
		public void Reset()
		{
			List<EBonusType> list = new List<EBonusType>();
			foreach (KeyValuePair<Enum, BonusController.Class1131> keyValuePair in this.ActiveBonuses_1)
			{
				Enum @enum;
				BonusController.Class1131 @class;
				keyValuePair.Deconstruct(out @enum, out @class);
				BonusController.Class1131 class2 = @class;
				if (class2.Result != null)
				{
					EBonusType bonusType = class2.Result.BonusType;
					if (!list.Contains(bonusType))
					{
						list.Add(bonusType);
					}
				}
			}
			this.ActiveBonuses_1.Clear();
			foreach (EBonusType arg in list)
			{
				Action<bool, EBonusType> onBonusChanged = this.OnBonusChanged;
				if (onBonusChanged != null)
				{
					onBonusChanged(false, arg);
				}
			}
		}

		// Token: 0x06007D01 RID: 32001 RVA: 0x001CB755 File Offset: 0x001C9955
		public IEnumerable<SkillBonusAbstractClass> GetAttachedBonuses(EAreaType areaType)
		{
			BonusController.Class1134 @class = new BonusController.Class1134(-2);
			@class.bonusController_0 = this;
			@class.eareaType_1 = areaType;
			return @class;
		}

		// Token: 0x06007D02 RID: 32002 RVA: 0x001CB76C File Offset: 0x001C996C
		public ProfileBonusesClass[] ToDescriptor()
		{
			return this.ActiveBonuses_1.Values.SelectMany(new Func<BonusController.Class1131, IEnumerable<ProfileBonusesClass>>(BonusController.Class1133.class1133_0.method_0)).ToArray<ProfileBonusesClass>();
		}

		// Token: 0x04006A7C RID: 27260
		[NonSerialized]
		public Dictionary<Enum, BonusController.Class1131> ActiveBonuses_1 = new Dictionary<Enum, BonusController.Class1131>();

		// Token: 0x04006A7D RID: 27261
		[NonSerialized]
		public SkillManager SkillManager;

		// Token: 0x02002919 RID: 10521
		public class Class1131
		{
			// Token: 0x17002F3D RID: 12093
			// (get) Token: 0x060121D7 RID: 74199 RVA: 0x0023CFA6 File Offset: 0x0023B1A6
			// (set) Token: 0x060121D8 RID: 74200 RVA: 0x0023CFAE File Offset: 0x0023B1AE
			public SkillBonusAbstractClass Result { get; set; }

			// Token: 0x060121D9 RID: 74201 RVA: 0x0023CFB7 File Offset: 0x0023B1B7
			public Class1131(SkillBonusAbstractClass bonus)
			{
				this.Add(bonus);
			}

			// Token: 0x060121DA RID: 74202 RVA: 0x0023CFD1 File Offset: 0x0023B1D1
			public double CalculateValue(double input)
			{
				if (this.Result == null)
				{
					return input;
				}
				return this.Result.CalculateValue(input);
			}

			// Token: 0x060121DB RID: 74203 RVA: 0x0067CDF0 File Offset: 0x0067AFF0
			public void Add(SkillBonusAbstractClass bonus)
			{
				SkillBonusAbstractClass skillBonusAbstractClass;
				if (bonus != null && !this.method_0(bonus.Id, out skillBonusAbstractClass))
				{
					this.List_0.Add(bonus);
					this.method_1();
					this.method_2();
					return;
				}
			}

			// Token: 0x060121DC RID: 74204 RVA: 0x0023CFE9 File Offset: 0x0023B1E9
			public void Remove(SkillBonusAbstractClass bonus)
			{
				if (bonus != null && this.method_0(bonus.Id, out bonus))
				{
					if (this.List_0.Remove(bonus))
					{
						this.method_2();
					}
					return;
				}
			}

			// Token: 0x060121DD RID: 74205 RVA: 0x0067CE2C File Offset: 0x0067B02C
			public bool method_0(MongoID id, out SkillBonusAbstractClass bonus)
			{
				foreach (SkillBonusAbstractClass skillBonusAbstractClass in this.List_0)
				{
					if (!(skillBonusAbstractClass.Id != id))
					{
						bonus = skillBonusAbstractClass;
						return true;
					}
				}
				bonus = null;
				return false;
			}

			// Token: 0x060121DE RID: 74206 RVA: 0x0023D013 File Offset: 0x0023B213
			public bool HasBonus()
			{
				return this.List_0.Count > 0;
			}

			// Token: 0x060121DF RID: 74207 RVA: 0x0067CE94 File Offset: 0x0067B094
			public void SetBoost(double boostValue)
			{
				GClass1817 gclass = this.Result as GClass1817;
				if (gclass == null)
				{
					return;
				}
				gclass.BoostValue = boostValue;
				foreach (GClass1817 gclass2 in this.List_0.OfType<GClass1817>())
				{
					gclass2.BoostValue = boostValue;
				}
			}

			// Token: 0x060121E0 RID: 74208 RVA: 0x0067CEFC File Offset: 0x0067B0FC
			public void method_1()
			{
				GClass1817 gclass = this.Result as GClass1817;
				if (gclass == null)
				{
					return;
				}
				this.SetBoost(gclass.BoostValue);
			}

			// Token: 0x060121E1 RID: 74209 RVA: 0x0067CF28 File Offset: 0x0067B128
			public void method_2()
			{
				this.Result = null;
				foreach (SkillBonusAbstractClass skillBonusAbstractClass in this.List_0)
				{
					if (this.Result == null)
					{
						this.Result = skillBonusAbstractClass.Clone();
					}
					else
					{
						this.Result.Add(skillBonusAbstractClass);
					}
				}
			}

			// Token: 0x060121E2 RID: 74210 RVA: 0x0023D023 File Offset: 0x0023B223
			public IEnumerable<ProfileBonusesClass> ToDescriptors()
			{
				BonusController.Class1131.Class1132 @class = new BonusController.Class1131.Class1132(-2);
				@class.class1131_0 = this;
				return @class;
			}

			// Token: 0x0400EBFB RID: 60411
			[NonSerialized]
			public List<SkillBonusAbstractClass> List_0 = new List<SkillBonusAbstractClass>();

			// Token: 0x0400EBFC RID: 60412
			[CompilerGenerated]
			[NonSerialized]
			public SkillBonusAbstractClass SkillBonusAbstractClass;
		}

		// Token: 0x0200291A RID: 10522
		[CompilerGenerated]
		[Serializable]
		public class Class1133
		{
			// Token: 0x060121E5 RID: 74213 RVA: 0x0023D047 File Offset: 0x0023B247
			public IEnumerable<ProfileBonusesClass> method_0(BonusController.Class1131 bonus)
			{
				return bonus.ToDescriptors();
			}

			// Token: 0x0400EBFD RID: 60413
			public static readonly BonusController.Class1133 class1133_0 = new BonusController.Class1133();

			// Token: 0x0400EBFE RID: 60414
			public static Func<BonusController.Class1131, IEnumerable<ProfileBonusesClass>> func_0;
		}
	}
}
