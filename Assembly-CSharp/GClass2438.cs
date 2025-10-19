using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020013D5 RID: 5077
public class GClass2438
{
	// Token: 0x0600A34F RID: 41807 RVA: 0x001E4784 File Offset: 0x001E2984
	public static double CalculateProductionTime(double time, double reductionCoefficient = 1.0)
	{
		return time * reductionCoefficient;
	}

	// Token: 0x1700182E RID: 6190
	// (get) Token: 0x0600A350 RID: 41808 RVA: 0x001E4789 File Offset: 0x001E2989
	// (set) Token: 0x0600A351 RID: 41809 RVA: 0x001E4791 File Offset: 0x001E2991
	public bool ErrorChecked { get; set; }

	// Token: 0x1700182F RID: 6191
	// (get) Token: 0x0600A352 RID: 41810 RVA: 0x001E479A File Offset: 0x001E299A
	public string SchemeId { get; }

	// Token: 0x17001830 RID: 6192
	// (get) Token: 0x0600A353 RID: 41811 RVA: 0x001E47A2 File Offset: 0x001E29A2
	public double Progress
	{
		get
		{
			return this.Class1951_0.Progress;
		}
	}

	// Token: 0x17001831 RID: 6193
	// (get) Token: 0x0600A354 RID: 41812 RVA: 0x001E47AF File Offset: 0x001E29AF
	public float EstimatedTimeLeft
	{
		get
		{
			return (float)this.Class1951_0.TimeLeft;
		}
	}

	// Token: 0x17001832 RID: 6194
	// (get) Token: 0x0600A355 RID: 41813 RVA: 0x001E47BD File Offset: 0x001E29BD
	public int EstimatedTimeInt
	{
		get
		{
			return Mathf.CeilToInt(this.EstimatedTimeLeft);
		}
	}

	// Token: 0x17001833 RID: 6195
	// (get) Token: 0x0600A356 RID: 41814 RVA: 0x001E47CA File Offset: 0x001E29CA
	// (set) Token: 0x0600A357 RID: 41815 RVA: 0x001E47D2 File Offset: 0x001E29D2
	public bool IsCodeProducer { get; set; }

	// Token: 0x17001834 RID: 6196
	// (get) Token: 0x0600A358 RID: 41816 RVA: 0x001E47DB File Offset: 0x001E29DB
	// (set) Token: 0x0600A359 RID: 41817 RVA: 0x001E47E3 File Offset: 0x001E29E3
	public bool AvailableForFinish { get; set; }

	// Token: 0x0600A35A RID: 41818 RVA: 0x001E47EC File Offset: 0x001E29EC
	public GClass2438(string schemeId, float baseProductionTime, float speedCoefficient)
	{
		this.SchemeId = schemeId;
		this.Class1951_0 = new GClass2438.Class1951(true, (double)baseProductionTime, (double)speedCoefficient);
	}

	// Token: 0x0600A35B RID: 41819 RVA: 0x001E480B File Offset: 0x001E2A0B
	public void ResetProgress()
	{
		this.Class1951_0.Progress = 0.0;
		this.Class1951_0.UpdateProductionTimeAndProgressStatus();
	}

	// Token: 0x0600A35C RID: 41820 RVA: 0x004EBF48 File Offset: 0x004EA148
	public void UpdateFromProductionData(HideoutProductionsDataClass productionData)
	{
		this.Class1951_0.Progress = (double)(productionData.Progress / (float)productionData.ProductionTime);
		this.Class1951_0.BaseProductionTime = (double)productionData.ProductionTime;
		this.Class1951_0.UpdateProductionTimeAndProgressStatus();
		this.IsCodeProducer = !productionData.Code.IsNullOrEmpty();
		this.AvailableForFinish = productionData.AvailableForFinish;
	}

	// Token: 0x0600A35D RID: 41821 RVA: 0x001E482C File Offset: 0x001E2A2C
	public void UpdateSpeedCoefficient(float speedCoefficient)
	{
		this.Class1951_0.SpeedCoefficient = (double)speedCoefficient;
	}

	// Token: 0x0600A35E RID: 41822 RVA: 0x004EBFAC File Offset: 0x004EA1AC
	public void Produce()
	{
		if (!this.Class1951_0.IsInProgress)
		{
			return;
		}
		double num = this.Class1951_0.BaseProductionTime / this.Class1951_0.SpeedCoefficient;
		double num2 = EFTDateTimeClass.UtcNowUnix + num - this.Class1951_0.EndTime;
		this.Class1951_0.Progress = (num2 / num).Clamp01();
	}

	// Token: 0x0400849F RID: 33951
	[NonSerialized]
	public GClass2438.Class1951 Class1951_0;

	// Token: 0x040084A0 RID: 33952
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040084A1 RID: 33953
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x040084A2 RID: 33954
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040084A3 RID: 33955
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x02002DAD RID: 11693
	public class Class1951
	{
		// Token: 0x1700309B RID: 12443
		// (get) Token: 0x06013461 RID: 78945 RVA: 0x00249518 File Offset: 0x00247718
		// (set) Token: 0x06013462 RID: 78946 RVA: 0x00249520 File Offset: 0x00247720
		public double BaseProductionTime { get; set; }

		// Token: 0x1700309C RID: 12444
		// (get) Token: 0x06013463 RID: 78947 RVA: 0x00249529 File Offset: 0x00247729
		// (set) Token: 0x06013464 RID: 78948 RVA: 0x00249531 File Offset: 0x00247731
		public double Progress { get; set; }

		// Token: 0x1700309D RID: 12445
		// (get) Token: 0x06013465 RID: 78949 RVA: 0x0024953A File Offset: 0x0024773A
		// (set) Token: 0x06013466 RID: 78950 RVA: 0x00249542 File Offset: 0x00247742
		public double EndTime { get; set; }

		// Token: 0x1700309E RID: 12446
		// (get) Token: 0x06013467 RID: 78951 RVA: 0x0024954B File Offset: 0x0024774B
		public double TimeLeft
		{
			get
			{
				if (!this.Bool_0)
				{
					return this.Double_3;
				}
				return this.EndTime - EFTDateTimeClass.UtcNowUnix;
			}
		}

		// Token: 0x1700309F RID: 12447
		// (get) Token: 0x06013468 RID: 78952 RVA: 0x00249568 File Offset: 0x00247768
		// (set) Token: 0x06013469 RID: 78953 RVA: 0x00249570 File Offset: 0x00247770
		public bool IsInProgress
		{
			get
			{
				return this.Bool_0;
			}
			set
			{
				if (this.Bool_0 == value)
				{
					return;
				}
				this.Bool_0 = value;
				if (!value)
				{
					this.Double_3 = this.EndTime - EFTDateTimeClass.UtcNowUnix;
				}
			}
		}

		// Token: 0x170030A0 RID: 12448
		// (get) Token: 0x0601346A RID: 78954 RVA: 0x00249598 File Offset: 0x00247798
		// (set) Token: 0x0601346B RID: 78955 RVA: 0x002495A0 File Offset: 0x002477A0
		public double SpeedCoefficient
		{
			get
			{
				return this.Double_4;
			}
			set
			{
				if (this.Double_4.ApproxEquals(value))
				{
					return;
				}
				this.Double_4 = value;
				this.UpdateProductionTimeAndProgressStatus();
			}
		}

		// Token: 0x0601346C RID: 78956 RVA: 0x002495BE File Offset: 0x002477BE
		public Class1951(bool isInProgress, double baseProductionTime, double speedCoefficient)
		{
			this.IsInProgress = isInProgress;
			this.BaseProductionTime = baseProductionTime;
			this.SpeedCoefficient = speedCoefficient;
			this.method_0();
		}

		// Token: 0x0601346D RID: 78957 RVA: 0x002495E1 File Offset: 0x002477E1
		public void UpdateProductionTimeAndProgressStatus()
		{
			if (this.Double_4.ApproxEquals(0.0))
			{
				this.IsInProgress = false;
				return;
			}
			this.method_0();
			this.IsInProgress = true;
		}

		// Token: 0x0601346E RID: 78958 RVA: 0x006BCD28 File Offset: 0x006BAF28
		public void method_0()
		{
			double num = this.Double_4.ApproxEquals(0.0) ? 1.0 : this.Double_4;
			double num2 = this.BaseProductionTime / num;
			this.EndTime = EFTDateTimeClass.UtcNowUnix + (1.0 - this.Progress) * num2;
		}

		// Token: 0x0400FEA2 RID: 65186
		[CompilerGenerated]
		[NonSerialized]
		public double Double_0;

		// Token: 0x0400FEA3 RID: 65187
		[CompilerGenerated]
		[NonSerialized]
		public double Double_1;

		// Token: 0x0400FEA4 RID: 65188
		[CompilerGenerated]
		[NonSerialized]
		public double Double_2;

		// Token: 0x0400FEA5 RID: 65189
		[NonSerialized]
		public double Double_3;

		// Token: 0x0400FEA6 RID: 65190
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400FEA7 RID: 65191
		[NonSerialized]
		public double Double_4;
	}
}
