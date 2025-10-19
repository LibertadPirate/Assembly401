using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.Hideout
{
	// Token: 0x0200143A RID: 5178
	[Serializable]
	public class RelatedRequirements : RelatedData, IEnumerable<Requirement>, IEnumerable
	{
		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x0600A644 RID: 42564 RVA: 0x001E65EA File Offset: 0x001E47EA
		public override bool IsActive
		{
			get
			{
				return this.Data != null && this.Data.Count > 0;
			}
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x0600A645 RID: 42565 RVA: 0x001E6604 File Offset: 0x001E4804
		public override EPanelType Type
		{
			get
			{
				return EPanelType.Requirements;
			}
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x0600A646 RID: 42566 RVA: 0x001E6607 File Offset: 0x001E4807
		public override object Value
		{
			get
			{
				return this.Data;
			}
		}

		// Token: 0x0600A647 RID: 42567 RVA: 0x001E660F File Offset: 0x001E480F
		public IEnumerator<Requirement> GetEnumerator()
		{
			return this.Data.GetEnumerator();
		}

		// Token: 0x0600A648 RID: 42568 RVA: 0x001E6621 File Offset: 0x001E4821
		public IEnumerator GetEnumerator_1()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600A649 RID: 42569 RVA: 0x004F4A70 File Offset: 0x004F2C70
		public IEnumerable<Type> GetFilteredTypeList()
		{
			return typeof(RelatedRequirements).Assembly.GetTypes().Where(new Func<Type, bool>(RelatedRequirements.Class2003.class2003_0.method_0)).Where(new Func<Type, bool>(RelatedRequirements.Class2003.class2003_0.method_1)).Where(new Func<Type, bool>(RelatedRequirements.Class2003.class2003_0.method_2));
		}

		// Token: 0x040086A3 RID: 34467
		public List<Requirement> Data = new List<Requirement>();

		// Token: 0x02002E0C RID: 11788
		[CompilerGenerated]
		[Serializable]
		public class Class2003
		{
			// Token: 0x06013568 RID: 79208 RVA: 0x0024A0B9 File Offset: 0x002482B9
			public bool method_0(Type x)
			{
				return !x.IsAbstract;
			}

			// Token: 0x06013569 RID: 79209 RVA: 0x0024A0C4 File Offset: 0x002482C4
			public bool method_1(Type x)
			{
				return !x.IsGenericTypeDefinition;
			}

			// Token: 0x0601356A RID: 79210 RVA: 0x0024A0CF File Offset: 0x002482CF
			public bool method_2(Type x)
			{
				return typeof(Requirement).IsAssignableFrom(x);
			}

			// Token: 0x0401001C RID: 65564
			public static readonly RelatedRequirements.Class2003 class2003_0 = new RelatedRequirements.Class2003();

			// Token: 0x0401001D RID: 65565
			public static Func<Type, bool> func_0;

			// Token: 0x0401001E RID: 65566
			public static Func<Type, bool> func_1;

			// Token: 0x0401001F RID: 65567
			public static Func<Type, bool> func_2;
		}
	}
}
