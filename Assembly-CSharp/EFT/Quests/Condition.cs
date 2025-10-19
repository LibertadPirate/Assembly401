using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Newtonsoft.Json;

namespace EFT.Quests
{
	// Token: 0x02002133 RID: 8499
	public abstract class Condition : IUpdatable<Condition>
	{
		// Token: 0x17002BF0 RID: 11248
		// (get) Token: 0x0601096C RID: 67948 RVA: 0x0022C94D File Offset: 0x0022AB4D
		// (set) Token: 0x0601096D RID: 67949 RVA: 0x0022C955 File Offset: 0x0022AB55
		[JsonProperty]
		public MongoID id { get; set; }

		// Token: 0x17002BF1 RID: 11249
		// (get) Token: 0x0601096E RID: 67950 RVA: 0x0022C95E File Offset: 0x0022AB5E
		// (set) Token: 0x0601096F RID: 67951 RVA: 0x0022C966 File Offset: 0x0022AB66
		[DefaultValue(1)]
		[JsonProperty("value", DefaultValueHandling = DefaultValueHandling.Ignore)]
		public float value { get; set; }

		// Token: 0x17002BF2 RID: 11250
		// (get) Token: 0x06010970 RID: 67952 RVA: 0x0022C96F File Offset: 0x0022AB6F
		// (set) Token: 0x06010971 RID: 67953 RVA: 0x0022C977 File Offset: 0x0022AB77
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		[DefaultValue(ECompareMethod.MoreOrEqual)]
		public ECompareMethod compareMethod { get; set; }

		// Token: 0x17002BF3 RID: 11251
		// (get) Token: 0x06010972 RID: 67954 RVA: 0x0022C980 File Offset: 0x0022AB80
		// (set) Token: 0x06010973 RID: 67955 RVA: 0x0022C988 File Offset: 0x0022AB88
		[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
		public int index { get; set; }

		// Token: 0x17002BF4 RID: 11252
		// (get) Token: 0x06010974 RID: 67956 RVA: 0x0022C991 File Offset: 0x0022AB91
		// (set) Token: 0x06010975 RID: 67957 RVA: 0x0022C999 File Offset: 0x0022AB99
		[JsonProperty("parentId")]
		public MongoID? ParentId { get; set; }

		// Token: 0x17002BF5 RID: 11253
		// (get) Token: 0x06010976 RID: 67958 RVA: 0x0022C9A2 File Offset: 0x0022ABA2
		// (set) Token: 0x06010977 RID: 67959 RVA: 0x0022C9AA File Offset: 0x0022ABAA
		[JsonProperty("dynamicLocale")]
		public bool DynamicLocale { get; set; }

		// Token: 0x17002BF6 RID: 11254
		// (get) Token: 0x06010978 RID: 67960 RVA: 0x0022C9B3 File Offset: 0x0022ABB3
		[JsonIgnore]
		public bool IsNecessary
		{
			get
			{
				return this.IsNecessary_1 || this.FirstLevel;
			}
		}

		// Token: 0x17002BF7 RID: 11255
		// (get) Token: 0x06010979 RID: 67961 RVA: 0x00633010 File Offset: 0x00631210
		public bool FirstLevel
		{
			get
			{
				return this.ParentId == null;
			}
		}

		// Token: 0x17002BF8 RID: 11256
		// (get) Token: 0x0601097A RID: 67962 RVA: 0x0022C9C5 File Offset: 0x0022ABC5
		public virtual bool Reversible
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002BF9 RID: 11257
		// (get) Token: 0x0601097B RID: 67963 RVA: 0x00633030 File Offset: 0x00631230
		[JsonIgnore]
		public virtual string FormattedDescription
		{
			get
			{
				return this.id.ToString().Localized(null);
			}
		}

		// Token: 0x17002BFA RID: 11258
		// (get) Token: 0x0601097C RID: 67964 RVA: 0x0022C9C8 File Offset: 0x0022ABC8
		[JsonIgnore]
		public bool IsHiddenValue
		{
			get
			{
				return this.value >= 1E+09f;
			}
		}

		// Token: 0x0601097D RID: 67965 RVA: 0x0022C9DA File Offset: 0x0022ABDA
		public virtual bool HasIdentity(int identity)
		{
			if (this.Identity == 0)
			{
				this.Identity = Condition.CalculateIdentity(this.IdentityFields());
			}
			return this.Identity == identity;
		}

		// Token: 0x0601097E RID: 67966 RVA: 0x0022C9FE File Offset: 0x0022ABFE
		public virtual List<object> IdentityFields()
		{
			return new List<object>
			{
				base.GetType()
			};
		}

		// Token: 0x0601097F RID: 67967 RVA: 0x00633058 File Offset: 0x00631258
		public static int CalculateIdentity(object[] fields)
		{
			List<int> list = fields.Select(delegate(object field)
			{
				if (field == null)
				{
					return 0;
				}
				return field.GetHashCode();
			}).ToList<int>();
			list.Sort();
			return list.Aggregate(17, (int current, int hashCode) => current * 23 + hashCode);
		}

		// Token: 0x06010980 RID: 67968 RVA: 0x006330BC File Offset: 0x006312BC
		public static int CalculateIdentity(List<object> fields)
		{
			List<int> list = fields.Select(delegate(object field)
			{
				if (field == null)
				{
					return 0;
				}
				return field.GetHashCode();
			}).ToList<int>();
			list.Sort();
			return list.Aggregate(17, (int current, int hashCode) => current * 23 + hashCode);
		}

		// Token: 0x06010981 RID: 67969 RVA: 0x00633120 File Offset: 0x00631320
		public override string ToString()
		{
			return string.Format("{0}:({1}) {2} {3}", new object[]
			{
				base.GetType(),
				this.id,
				this.compareMethod,
				this.value
			});
		}

		// Token: 0x06010982 RID: 67970 RVA: 0x0022CA11 File Offset: 0x0022AC11
		public bool Compare(Condition other)
		{
			return this.id == other.id;
		}

		// Token: 0x06010983 RID: 67971 RVA: 0x0022CA24 File Offset: 0x0022AC24
		public void UpdateFromAnotherItem(Condition other)
		{
			this.value = other.value;
			this.compareMethod = other.compareMethod;
			this.index = other.index;
			this.ParentId = other.ParentId;
		}

		// Token: 0x06010984 RID: 67972 RVA: 0x0022CA56 File Offset: 0x0022AC56
		public Condition()
		{
		}

		// Token: 0x0400CBF5 RID: 52213
		[JsonProperty("visibilityConditions")]
		public Condition[] VisibilityConditions = Array.Empty<Condition>();

		// Token: 0x0400CBF9 RID: 52217
		[JsonProperty("isNecessary")]
		public bool IsNecessary_1;

		// Token: 0x0400CBFA RID: 52218
		[NonSerialized]
		public int Identity;

		// Token: 0x0400CBFB RID: 52219
		public GClass1630<Condition> ChildConditions = new GClass1630<Condition>();

		// Token: 0x0400CBFC RID: 52220
		[JsonProperty("oneSessionOnly")]
		public bool resetOnSessionEnd;

		// Token: 0x0200388E RID: 14478
		[CompilerGenerated]
		[Serializable]
		public class Class3552
		{
			// Token: 0x0601585A RID: 88154 RVA: 0x0026229F File Offset: 0x0026049F
			public int <CalculateIdentity>b__41_0(object field)
			{
				if (field == null)
				{
					return 0;
				}
				return field.GetHashCode();
			}

			// Token: 0x0601585B RID: 88155 RVA: 0x002622AC File Offset: 0x002604AC
			public int <CalculateIdentity>b__41_1(int current, int hashCode)
			{
				return current * 23 + hashCode;
			}

			// Token: 0x0601585C RID: 88156 RVA: 0x002622B4 File Offset: 0x002604B4
			public int <CalculateIdentity>b__42_0(object field)
			{
				if (field == null)
				{
					return 0;
				}
				return field.GetHashCode();
			}

			// Token: 0x0601585D RID: 88157 RVA: 0x002622C1 File Offset: 0x002604C1
			public int <CalculateIdentity>b__42_1(int current, int hashCode)
			{
				return current * 23 + hashCode;
			}

			// Token: 0x0401247E RID: 74878
			public static readonly Condition.Class3552 class3552_0 = new Condition.Class3552();

			// Token: 0x0401247F RID: 74879
			public static Func<object, int> func_0;

			// Token: 0x04012480 RID: 74880
			public static Func<int, int, int> func_1;

			// Token: 0x04012481 RID: 74881
			public static Func<object, int> func_2;

			// Token: 0x04012482 RID: 74882
			public static Func<int, int, int> func_3;
		}
	}
}
