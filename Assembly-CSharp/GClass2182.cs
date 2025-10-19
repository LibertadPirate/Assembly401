using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.HealthSystem;

// Token: 0x02001176 RID: 4470
public class GClass2182 : GInterface381
{
	// Token: 0x1700157E RID: 5502
	// (get) Token: 0x06008D83 RID: 36227 RVA: 0x001D6E21 File Offset: 0x001D5021
	public ValueStruct Hydration { get; }

	// Token: 0x1700157F RID: 5503
	// (get) Token: 0x06008D84 RID: 36228 RVA: 0x001D6E29 File Offset: 0x001D5029
	public ValueStruct Energy { get; }

	// Token: 0x17001580 RID: 5504
	// (get) Token: 0x06008D85 RID: 36229 RVA: 0x001D6E31 File Offset: 0x001D5031
	public ValueStruct Temperature { get; }

	// Token: 0x17001581 RID: 5505
	// (get) Token: 0x06008D86 RID: 36230 RVA: 0x001D6E39 File Offset: 0x001D5039
	public ValueStruct Poison { get; }

	// Token: 0x06008D87 RID: 36231 RVA: 0x004A2B2C File Offset: 0x004A0D2C
	public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
	{
		ValueStruct result = default(ValueStruct);
		result.Current = this.ProfileHealthClass.BodyParts.Values.Sum(new Func<Profile.ProfileHealthClass.ProfileBodyPartHealthClass, float>(GClass2182.Class1409.class1409_0.method_0));
		result.Maximum = this.ProfileHealthClass.BodyParts.Values.Sum(new Func<Profile.ProfileHealthClass.ProfileBodyPartHealthClass, float>(GClass2182.Class1409.class1409_0.method_1));
		return result;
	}

	// Token: 0x06008D88 RID: 36232 RVA: 0x004A2BB8 File Offset: 0x004A0DB8
	public GClass2182(Profile.ProfileHealthClass healthInfo)
	{
		this.ProfileHealthClass = healthInfo;
		this.Hydration = new ValueStruct
		{
			Current = healthInfo.Hydration.Current,
			Maximum = healthInfo.Hydration.Maximum
		};
		this.Energy = new ValueStruct
		{
			Current = healthInfo.Energy.Current,
			Maximum = healthInfo.Energy.Maximum
		};
		this.Temperature = new ValueStruct
		{
			Current = healthInfo.Temperature.Current,
			Maximum = healthInfo.Temperature.Maximum
		};
		this.Poison = new ValueStruct
		{
			Current = healthInfo.Poison.Current,
			Maximum = healthInfo.Poison.Maximum
		};
	}

	// Token: 0x040074B2 RID: 29874
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_0;

	// Token: 0x040074B3 RID: 29875
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_1;

	// Token: 0x040074B4 RID: 29876
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_2;

	// Token: 0x040074B5 RID: 29877
	[CompilerGenerated]
	[NonSerialized]
	public ValueStruct ValueStruct_3;

	// Token: 0x040074B6 RID: 29878
	[NonSerialized]
	public Profile.ProfileHealthClass ProfileHealthClass;

	// Token: 0x040074B7 RID: 29879
	[NonSerialized]
	public ValueStruct ValueStruct_4;

	// Token: 0x02002A31 RID: 10801
	[CompilerGenerated]
	[Serializable]
	public class Class1409
	{
		// Token: 0x060128EE RID: 76014 RVA: 0x00241E2A File Offset: 0x0024002A
		public float method_0(Profile.ProfileHealthClass.ProfileBodyPartHealthClass part)
		{
			return part.Health.Current;
		}

		// Token: 0x060128EF RID: 76015 RVA: 0x00241E37 File Offset: 0x00240037
		public float method_1(Profile.ProfileHealthClass.ProfileBodyPartHealthClass part)
		{
			return part.Health.Maximum;
		}

		// Token: 0x0400EFED RID: 61421
		public static readonly GClass2182.Class1409 class1409_0 = new GClass2182.Class1409();

		// Token: 0x0400EFEE RID: 61422
		public static Func<Profile.ProfileHealthClass.ProfileBodyPartHealthClass, float> func_0;

		// Token: 0x0400EFEF RID: 61423
		public static Func<Profile.ProfileHealthClass.ProfileBodyPartHealthClass, float> func_1;
	}
}
