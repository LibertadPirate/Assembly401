using System;
using System.Linq;
using System.Runtime.CompilerServices;

// Token: 0x0200157F RID: 5503
public abstract class GClass2613 : GInterface274
{
	// Token: 0x0600AE77 RID: 44663 RVA: 0x0050D32C File Offset: 0x0050B52C
	public GClass2613(uint[] keys = null)
	{
		this.Stopped = true;
		if (keys == null)
		{
			return;
		}
		keys = keys.Where(new Func<uint, bool>(GClass2613.Class2120.class2120_0.method_0)).ToArray<uint>();
		if (keys.Length == 0)
		{
			return;
		}
		this.Uint_0 = keys.Distinct<uint>().OrderBy(new Func<uint, uint>(GClass2613.Class2120.class2120_0.method_1)).ToArray<uint>();
	}

	// Token: 0x17001A9F RID: 6815
	// (get) Token: 0x0600AE78 RID: 44664 RVA: 0x001EC1E9 File Offset: 0x001EA3E9
	// (set) Token: 0x0600AE79 RID: 44665 RVA: 0x001EC1F1 File Offset: 0x001EA3F1
	public GClass2611.GClass2612[] Timings { get; set; }

	// Token: 0x17001AA0 RID: 6816
	// (get) Token: 0x0600AE7A RID: 44666 RVA: 0x001EC1FA File Offset: 0x001EA3FA
	// (set) Token: 0x0600AE7B RID: 44667 RVA: 0x001EC202 File Offset: 0x001EA402
	public bool Stopped { get; set; }

	// Token: 0x17001AA1 RID: 6817
	// (get) Token: 0x0600AE7C RID: 44668 RVA: 0x001EC20B File Offset: 0x001EA40B
	// (set) Token: 0x0600AE7D RID: 44669 RVA: 0x001EC213 File Offset: 0x001EA413
	public bool Paused { get; set; }

	// Token: 0x0600AE7E RID: 44670 RVA: 0x0050D3B4 File Offset: 0x0050B5B4
	public void Start()
	{
		if (!this.Stopped)
		{
			return;
		}
		if (this.Uint_0 != null && this.Uint_0.Length != 0)
		{
			this.Ulong_0 = new ulong[this.Uint_0.Length + 1];
		}
		this.Stopped = (this.Uint_0 == null || this.Uint_0.Length == 0);
	}

	// Token: 0x0600AE7F RID: 44671 RVA: 0x001EC21C File Offset: 0x001EA41C
	public void Stop()
	{
		if (this.Stopped)
		{
			return;
		}
		if (this.Uint_0 != null)
		{
			this.Timings = this.GetTimings();
		}
		this.Stopped = true;
	}

	// Token: 0x0600AE80 RID: 44672 RVA: 0x0050D40C File Offset: 0x0050B60C
	public virtual void LateUpdate()
	{
		if (this.Stopped || this.Paused)
		{
			return;
		}
		if (this.Ulong_0 == null)
		{
			return;
		}
		uint currentValue = this.GetCurrentValue();
		this.method_0(currentValue);
	}

	// Token: 0x0600AE81 RID: 44673 RVA: 0x0050D444 File Offset: 0x0050B644
	public void method_0(uint value)
	{
		int num = GClass2613.smethod_0(this.Uint_0, value);
		this.Ulong_0[num] += 1UL;
	}

	// Token: 0x0600AE82 RID: 44674
	public abstract uint GetCurrentValue();

	// Token: 0x17001AA2 RID: 6818
	// (get) Token: 0x0600AE83 RID: 44675
	public abstract string Name { get; }

	// Token: 0x0600AE84 RID: 44676 RVA: 0x0050D478 File Offset: 0x0050B678
	public static int smethod_0(uint[] keys, uint value)
	{
		int num = 0;
		int num2 = keys.Length - 1;
		for (;;)
		{
			int num3 = num2 - num + 1;
			if (num3 <= 2)
			{
				break;
			}
			int num4 = num + (int)((float)num3 / 2f);
			uint num5 = keys[num4];
			if (value >= num5)
			{
				num = num4;
			}
			else
			{
				num2 = num4;
			}
		}
		if (value < keys[num])
		{
			return num;
		}
		if (value >= keys[num2])
		{
			return num2 + 1;
		}
		return num2;
	}

	// Token: 0x0600AE85 RID: 44677 RVA: 0x0050D4C8 File Offset: 0x0050B6C8
	public virtual GClass2611.GClass2612[] GetTimings()
	{
		GClass2611.GClass2612[] array = new GClass2611.GClass2612[this.Ulong_0.Length];
		for (int i = 0; i < this.Ulong_0.Length; i++)
		{
			uint key = 0U;
			if (i > 0)
			{
				key = this.Uint_0[i - 1];
			}
			array[i] = new GClass2611.GClass2612
			{
				Key = key,
				Value = this.Ulong_0[i]
			};
		}
		return array;
	}

	// Token: 0x04008D68 RID: 36200
	[NonSerialized]
	public uint[] Uint_0;

	// Token: 0x04008D69 RID: 36201
	[NonSerialized]
	public ulong[] Ulong_0;

	// Token: 0x04008D6A RID: 36202
	[CompilerGenerated]
	[NonSerialized]
	public GClass2611.GClass2612[] Gclass2612_0;

	// Token: 0x04008D6B RID: 36203
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008D6C RID: 36204
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x02002EFC RID: 12028
	[CompilerGenerated]
	[Serializable]
	public class Class2120
	{
		// Token: 0x060137E1 RID: 79841 RVA: 0x0024BAC5 File Offset: 0x00249CC5
		public bool method_0(uint value)
		{
			return value > 0U;
		}

		// Token: 0x060137E2 RID: 79842 RVA: 0x0024BACB File Offset: 0x00249CCB
		public uint method_1(uint key)
		{
			return key;
		}

		// Token: 0x040103D3 RID: 66515
		public static readonly GClass2613.Class2120 class2120_0 = new GClass2613.Class2120();

		// Token: 0x040103D4 RID: 66516
		public static Func<uint, bool> func_0;

		// Token: 0x040103D5 RID: 66517
		public static Func<uint, uint> func_1;
	}
}
