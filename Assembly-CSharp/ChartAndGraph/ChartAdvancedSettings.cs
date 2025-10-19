using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EDB RID: 3803
	[Serializable]
	public class ChartAdvancedSettings
	{
		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06007576 RID: 30070 RVA: 0x001C6A17 File Offset: 0x001C4C17
		public static ChartAdvancedSettings Instance
		{
			get
			{
				if (ChartAdvancedSettings.MInstance == null)
				{
					ChartAdvancedSettings.MInstance = new ChartAdvancedSettings();
				}
				return ChartAdvancedSettings.MInstance;
			}
		}

		// Token: 0x06007577 RID: 30071 RVA: 0x00456B7C File Offset: 0x00454D7C
		public string method_0(string format, double val)
		{
			try
			{
				return string.Format(format, val);
			}
			catch
			{
			}
			return " ";
		}

		// Token: 0x06007578 RID: 30072 RVA: 0x001C6A2F File Offset: 0x001C4C2F
		public string method_1(int value)
		{
			value = Mathf.Clamp(value, 0, 7);
			return ChartAdvancedSettings.FractionDigits[value];
		}

		// Token: 0x06007579 RID: 30073 RVA: 0x001C6A44 File Offset: 0x001C4C44
		public string FormatFractionDigits(int digits, double val)
		{
			return this.method_0(this.method_1(digits), val);
		}

		// Token: 0x040064C2 RID: 25794
		[NonSerialized]
		public static ChartAdvancedSettings MInstance;

		// Token: 0x040064C3 RID: 25795
		[NonSerialized]
		public static string[] FractionDigits = new string[]
		{
			"{0:0}",
			"{0:0.#}",
			"{0:0.##}",
			"{0:0.###}",
			"{0:0.####}",
			"{0:0.#####}",
			"{0:0.######}",
			"{0:0.#######}"
		};

		// Token: 0x040064C4 RID: 25796
		[Range(0f, 7f)]
		public int ValueFractionDigits = 2;

		// Token: 0x040064C5 RID: 25797
		[Range(0f, 7f)]
		public int AxisFractionDigits = 2;
	}
}
