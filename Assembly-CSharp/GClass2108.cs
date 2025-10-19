using System;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x02001150 RID: 4432
public class GClass2108 : LeftStanceController
{
	// Token: 0x06008C1D RID: 35869 RVA: 0x0049EFB0 File Offset: 0x0049D1B0
	public GClass2108(Action<bool> setLeftStanceFromPacket, Func<bool> canSetAnimatorLeftStanceToCacheValue) : base(new Action<bool>(GClass2108.Class1401.class1401_0.method_0), new Action(GClass2108.Class1401.class1401_0.method_1), canSetAnimatorLeftStanceToCacheValue)
	{
		this.Action_0 = setLeftStanceFromPacket;
	}

	// Token: 0x1700155B RID: 5467
	// (get) Token: 0x06008C1E RID: 35870 RVA: 0x001D5BD7 File Offset: 0x001D3DD7
	// (set) Token: 0x06008C1F RID: 35871 RVA: 0x001D5BDF File Offset: 0x001D3DDF
	public override bool LeftStance
	{
		get
		{
			return this.Bool_0;
		}
		set
		{
			this.Bool_0 = value;
		}
	}

	// Token: 0x1700155C RID: 5468
	// (get) Token: 0x06008C20 RID: 35872 RVA: 0x001D5BE8 File Offset: 0x001D3DE8
	// (set) Token: 0x06008C21 RID: 35873 RVA: 0x001D5BF0 File Offset: 0x001D3DF0
	public override bool LastAnimValue
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			this.Bool_1 = value;
		}
	}

	// Token: 0x1700155D RID: 5469
	// (get) Token: 0x06008C22 RID: 35874 RVA: 0x001D5BF9 File Offset: 0x001D3DF9
	public bool WantedLeftStanceFromPacket
	{
		get
		{
			return this.Bool_3;
		}
	}

	// Token: 0x06008C23 RID: 35875 RVA: 0x001D5C01 File Offset: 0x001D3E01
	public void ToggleBlockLeftStance(bool blockLeftStance)
	{
		this.Bool_2 = blockLeftStance;
	}

	// Token: 0x06008C24 RID: 35876 RVA: 0x001D5C0A File Offset: 0x001D3E0A
	public void SetLeftStanceInAnimatorFromPacket(bool inLeftStance)
	{
		this.Bool_3 = inLeftStance;
		if (this.Bool_2 && inLeftStance)
		{
			inLeftStance = false;
		}
		this.LeftStance = inLeftStance;
		this.LastAnimValue = inLeftStance;
		this.Action_0(inLeftStance);
	}

	// Token: 0x040073D4 RID: 29652
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040073D5 RID: 29653
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040073D6 RID: 29654
	[NonSerialized]
	public Action<bool> Action_0;

	// Token: 0x040073D7 RID: 29655
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040073D8 RID: 29656
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x02002A23 RID: 10787
	[CompilerGenerated]
	[Serializable]
	public class Class1401
	{
		// Token: 0x060128BD RID: 75965 RVA: 0x00241BAC File Offset: 0x0023FDAC
		public void method_0(bool x)
		{
		}

		// Token: 0x060128BE RID: 75966 RVA: 0x00241BAE File Offset: 0x0023FDAE
		public void method_1()
		{
		}

		// Token: 0x0400EFB8 RID: 61368
		public static readonly GClass2108.Class1401 class1401_0 = new GClass2108.Class1401();

		// Token: 0x0400EFB9 RID: 61369
		public static Action<bool> action_0;

		// Token: 0x0400EFBA RID: 61370
		public static Action action_1;
	}
}
