using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Impostors;
using UnityEngine;

// Token: 0x02001550 RID: 5456
public class Class2105 : IDisposable
{
	// Token: 0x0600AD40 RID: 44352 RVA: 0x001EB0E2 File Offset: 0x001E92E2
	public void Dispose()
	{
		this.method_0(null);
		this.ImpostorsArray = null;
	}

	// Token: 0x17001A59 RID: 6745
	// (get) Token: 0x0600AD41 RID: 44353 RVA: 0x001EB0F2 File Offset: 0x001E92F2
	// (set) Token: 0x0600AD42 RID: 44354 RVA: 0x001EB0FA File Offset: 0x001E92FA
	public AmplifyImpostorsArray ImpostorsArray { get; set; }

	// Token: 0x17001A5A RID: 6746
	// (get) Token: 0x0600AD43 RID: 44355 RVA: 0x001EB103 File Offset: 0x001E9303
	public Material Material
	{
		get
		{
			Class2105.Class2106 class2106_ = this.Class2106_0;
			if (class2106_ == null)
			{
				return null;
			}
			return class2106_.Material;
		}
	}

	// Token: 0x0600AD44 RID: 44356 RVA: 0x001EB116 File Offset: 0x001E9316
	public void GenerateMaterialQualityHigh(bool updated, int[] ids)
	{
		if (this.ImpostorsArray == null)
		{
			return;
		}
		if (this.Class2106_0 == null)
		{
			this.Class2106_0 = new Class2105.Class2107(this);
		}
		this.Class2106_0.GenerateMaterialQualityHigh(updated, ids);
	}

	// Token: 0x0600AD45 RID: 44357 RVA: 0x001EB148 File Offset: 0x001E9348
	public void GenerateMaterialQualityMedium(bool updated)
	{
		if (this.ImpostorsArray == null)
		{
			return;
		}
		if (this.Class2106_0 == null)
		{
			this.Class2106_0 = new Class2105.Class2109(this);
		}
		this.Class2106_0.GenerateMaterialQualityMedium(updated);
	}

	// Token: 0x0600AD46 RID: 44358 RVA: 0x001EB179 File Offset: 0x001E9379
	public void GenerateMaterialQualityLow(bool updated)
	{
		if (this.ImpostorsArray == null)
		{
			return;
		}
		if (this.Class2106_0 == null)
		{
			this.Class2106_0 = new Class2105.Class2109(this);
		}
		this.Class2106_0.GenerateMaterialQualityLow(updated);
	}

	// Token: 0x0600AD47 RID: 44359 RVA: 0x001EB1AA File Offset: 0x001E93AA
	public void method_0(Class2105.Class2106 state)
	{
		Class2105.Class2106 class2106_ = this.Class2106_0;
		if (class2106_ != null)
		{
			class2106_.Dispose();
		}
		this.Class2106_0 = state;
	}

	// Token: 0x04008B9E RID: 35742
	[NonSerialized]
	public Class2105.Class2106 Class2106_0;

	// Token: 0x04008B9F RID: 35743
	[NonSerialized]
	public AmplifyImpostorsArray AmplifyImpostorsArray_0;

	// Token: 0x04008BA0 RID: 35744
	[CompilerGenerated]
	[NonSerialized]
	public AmplifyImpostorsArray AmplifyImpostorsArray_1;

	// Token: 0x02002EEA RID: 12010
	public abstract class Class2106 : IDisposable
	{
		// Token: 0x060137A5 RID: 79781 RVA: 0x0024B794 File Offset: 0x00249994
		public Class2106(Class2105 loader)
		{
			this.Class2105_0 = loader;
		}

		// Token: 0x060137A6 RID: 79782 RVA: 0x0024B7A3 File Offset: 0x002499A3
		public virtual void Dispose()
		{
			if (this.Class2105_0 == null)
			{
				return;
			}
			this.Task_0 = null;
			this.Material = null;
			this.Class2105_0 = null;
		}

		// Token: 0x170030D2 RID: 12498
		// (get) Token: 0x060137A7 RID: 79783 RVA: 0x0024B7C3 File Offset: 0x002499C3
		public AmplifyImpostorsArray AmplifyImpostorsArray_0
		{
			get
			{
				return this.Class2105_0.ImpostorsArray;
			}
		}

		// Token: 0x170030D3 RID: 12499
		// (get) Token: 0x060137A8 RID: 79784 RVA: 0x0024B7D0 File Offset: 0x002499D0
		// (set) Token: 0x060137A9 RID: 79785 RVA: 0x0024B7D8 File Offset: 0x002499D8
		public Material Material
		{
			get
			{
				return this.Material_0;
			}
			set
			{
				Class2105.Class2106.smethod_0(ref this.Material_0, ref this.Texture2DArray_0, ref this.Texture2DArray_1, ref this.Gclass1661_0);
				this.Material_0 = value;
			}
		}

		// Token: 0x170030D4 RID: 12500
		// (get) Token: 0x060137AA RID: 79786 RVA: 0x0024B7FE File Offset: 0x002499FE
		// (set) Token: 0x060137AB RID: 79787 RVA: 0x0024B806 File Offset: 0x00249A06
		public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> Task_0 { get; set; }

		// Token: 0x170030D5 RID: 12501
		// (get) Token: 0x060137AC RID: 79788 RVA: 0x0024B80F File Offset: 0x00249A0F
		public bool Boolean_0
		{
			get
			{
				return this.Class2105_0 != null && this.Class2105_0.Class2106_0 == this;
			}
		}

		// Token: 0x060137AD RID: 79789 RVA: 0x006CBEB0 File Offset: 0x006CA0B0
		public virtual void GenerateMaterialQualityHigh(bool updated, int[] ids)
		{
			Class2105.Class2107 @class = new Class2105.Class2107(this.Class2105_0);
			this.Class2105_0.method_0(@class);
			@class.GenerateMaterialQualityHigh(updated, ids);
		}

		// Token: 0x060137AE RID: 79790 RVA: 0x006CBEE0 File Offset: 0x006CA0E0
		public virtual void GenerateMaterialQualityMedium(bool updated)
		{
			Class2105.Class2109 @class = new Class2105.Class2109(this.Class2105_0);
			this.Class2105_0.method_0(@class);
			@class.GenerateMaterialQualityMedium(updated);
		}

		// Token: 0x060137AF RID: 79791 RVA: 0x006CBF0C File Offset: 0x006CA10C
		public virtual void GenerateMaterialQualityLow(bool updated)
		{
			Class2105.Class2109 @class = new Class2105.Class2109(this.Class2105_0);
			this.Class2105_0.method_0(@class);
			@class.GenerateMaterialQualityLow(updated);
		}

		// Token: 0x060137B0 RID: 79792 RVA: 0x0024B829 File Offset: 0x00249A29
		public void method_0(Func<Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>> materialFactory)
		{
			if (this.Task_0 == null)
			{
				this.method_1(materialFactory).HandleExceptions();
			}
		}

		// Token: 0x060137B1 RID: 79793 RVA: 0x006CBF38 File Offset: 0x006CA138
		public Task method_1(Func<Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>> materialFactory)
		{
			Class2105.Class2106.Struct795 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.class2106_0 = this;
			@struct.materialFactory = materialFactory;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<Class2105.Class2106.Struct795>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x060137B2 RID: 79794 RVA: 0x006CBF84 File Offset: 0x006CA184
		public static void smethod_0(ref Material material, ref Texture2DArray array0, ref Texture2DArray array1, ref DependencyGraphClass<IEasyBundle>.GClass1661 token)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
				material = null;
			}
			if (array0 != null)
			{
				UnityEngine.Object.Destroy(array0);
				array0 = null;
			}
			if (array1 != null)
			{
				UnityEngine.Object.Destroy(array1);
				array1 = null;
			}
			DependencyGraphClass<IEasyBundle>.GClass1661 gclass = token;
			if (gclass != null)
			{
				gclass.Release();
			}
			token = null;
		}

		// Token: 0x040103AC RID: 66476
		[NonSerialized]
		public Class2105 Class2105_0;

		// Token: 0x040103AD RID: 66477
		[NonSerialized]
		public Material Material_0;

		// Token: 0x040103AE RID: 66478
		[NonSerialized]
		public Texture2DArray Texture2DArray_0;

		// Token: 0x040103AF RID: 66479
		[NonSerialized]
		public Texture2DArray Texture2DArray_1;

		// Token: 0x040103B0 RID: 66480
		[NonSerialized]
		public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_0;

		// Token: 0x040103B1 RID: 66481
		[CompilerGenerated]
		[NonSerialized]
		public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> Task_0_1;
	}

	// Token: 0x02002EEB RID: 12011
	public class Class2107 : Class2105.Class2106
	{
		// Token: 0x060137B3 RID: 79795 RVA: 0x0024B83F File Offset: 0x00249A3F
		public Class2107(Class2105 loader) : base(loader)
		{
		}

		// Token: 0x060137B4 RID: 79796 RVA: 0x006CBFE0 File Offset: 0x006CA1E0
		public override void GenerateMaterialQualityHigh(bool updated, int[] ids)
		{
			Class2105.Class2107.Class2110 @class = new Class2105.Class2107.Class2110();
			@class.class2107_0 = this;
			@class.ids = ids;
			if (updated)
			{
				base.Task_0 = null;
				base.Material = null;
			}
			base.method_0(new Func<Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>>(@class.method_0));
		}

		// Token: 0x02003A8B RID: 14987
		[CompilerGenerated]
		public class Class2110
		{
			// Token: 0x060160F9 RID: 90361 RVA: 0x002692E4 File Offset: 0x002674E4
			public Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>> method_0()
			{
				return this.class2107_0.AmplifyImpostorsArray_0.method_1(this.ids);
			}

			// Token: 0x04012B70 RID: 76656
			public Class2105.Class2107 class2107_0;

			// Token: 0x04012B71 RID: 76657
			public int[] ids;
		}
	}

	// Token: 0x02002EEC RID: 12012
	public class Class2108 : Class2105.Class2106
	{
		// Token: 0x060137B5 RID: 79797 RVA: 0x0024B848 File Offset: 0x00249A48
		public Class2108(Class2105 loader) : base(loader)
		{
		}

		// Token: 0x060137B6 RID: 79798 RVA: 0x0024B851 File Offset: 0x00249A51
		public override void GenerateMaterialQualityLow(bool updated)
		{
			if (updated)
			{
				base.Task_0 = null;
				base.Material = null;
			}
			base.method_0(new Func<Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>>(base.AmplifyImpostorsArray_0.method_3));
		}
	}

	// Token: 0x02002EED RID: 12013
	public class Class2109 : Class2105.Class2106
	{
		// Token: 0x060137B7 RID: 79799 RVA: 0x0024B87B File Offset: 0x00249A7B
		public Class2109(Class2105 loader) : base(loader)
		{
		}

		// Token: 0x060137B8 RID: 79800 RVA: 0x0024B884 File Offset: 0x00249A84
		public override void GenerateMaterialQualityMedium(bool updated)
		{
			if (updated)
			{
				base.Task_0 = null;
				base.Material = null;
			}
			base.method_0(new Func<Task<ValueTuple<Material, Texture2DArray, Texture2DArray, DependencyGraphClass<IEasyBundle>.GClass1661>>>(base.AmplifyImpostorsArray_0.method_2));
		}

		// Token: 0x060137B9 RID: 79801 RVA: 0x0024B8AE File Offset: 0x00249AAE
		public override void GenerateMaterialQualityLow(bool updated)
		{
			this.GenerateMaterialQualityMedium(updated);
		}
	}
}
