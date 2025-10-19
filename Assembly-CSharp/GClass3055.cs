using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02001832 RID: 6194
public class GClass3055 : GClass3054
{
	// Token: 0x17001F0E RID: 7950
	// (get) Token: 0x0600C379 RID: 50041 RVA: 0x001F9350 File Offset: 0x001F7550
	public override string NameDisplay
	{
		get
		{
			return base.NameDisplay.Localized(null);
		}
	}

	// Token: 0x17001F0F RID: 7951
	// (get) Token: 0x0600C37A RID: 50042 RVA: 0x001F935E File Offset: 0x001F755E
	public override int TimeLeft
	{
		get
		{
			if (this.Float_0 > 0f && !float.IsInfinity(this.Float_0))
			{
				return Mathf.RoundToInt(this.Float_0 - this.Func_0());
			}
			return int.MaxValue;
		}
	}

	// Token: 0x17001F10 RID: 7952
	// (get) Token: 0x0600C37B RID: 50043 RVA: 0x00547860 File Offset: 0x00545A60
	public override string TimeLeftDisplay
	{
		get
		{
			int timeLeft = this.TimeLeft;
			string text = this.NameDisplay;
			if (timeLeft > 0 && timeLeft < 7200)
			{
				text += string.Format(" ({0})", timeLeft);
			}
			return text;
		}
	}

	// Token: 0x17001F11 RID: 7953
	// (get) Token: 0x0600C37C RID: 50044 RVA: 0x005478A0 File Offset: 0x00545AA0
	public override string TimeLeftApproximatelyDisplay
	{
		get
		{
			int timeLeft = this.TimeLeft;
			string text = this.NameDisplay;
			if (timeLeft <= 0)
			{
				return text;
			}
			foreach (KeyValuePair<int, string> keyValuePair in GClass3055.Dictionary_0)
			{
				int num;
				string text2;
				keyValuePair.Deconstruct(out num, out text2);
				int num2 = num;
				string id = text2;
				if (num2 > timeLeft)
				{
					text = text + "\n(" + id.Localized(null) + ")";
					break;
				}
			}
			return text;
		}
	}

	// Token: 0x0600C37D RID: 50045 RVA: 0x001F9397 File Offset: 0x001F7597
	public GClass3055(string effectName, Func<float> wholeTime, float duration) : base(effectName)
	{
		this.Func_0 = wholeTime;
		this.Float_0 = duration;
	}

	// Token: 0x0600C37E RID: 50046 RVA: 0x00547930 File Offset: 0x00545B30
	public GClass3055(IPlayerBuff buff)
	{
		GClass3055.Class2255 @class = new GClass3055.Class2255();
		@class.buff = buff;
		base..ctor(@class.buff.BuffName.Localized(null));
		this.Func_0 = new Func<float>(@class.method_0);
		this.Float_0 = @class.buff.Settings.Delay + @class.buff.Settings.Duration;
	}

	// Token: 0x0600C37F RID: 50047 RVA: 0x0054799C File Offset: 0x00545B9C
	public override string ToString()
	{
		string[] array = new string[8];
		array[0] = "[";
		array[1] = this.Text;
		array[2] = "], duration: ";
		int num = 3;
		float float_ = this.Float_0;
		array[num] = float_.ToString();
		array[4] = ", whole time: ";
		array[5] = this.Func_0().ToString();
		array[6] = ", diff: ";
		array[7] = (this.Float_0 - this.Func_0()).ToString();
		return string.Concat(array);
	}

	// Token: 0x04009AA2 RID: 39586
	[NonSerialized]
	public static Dictionary<int, string> Dictionary_0 = new Dictionary<int, string>
	{
		{
			60,
			"ui/health/effect/less_than_one_minute_left"
		},
		{
			600,
			"ui/health/effect/less_than_10_minutes_left"
		},
		{
			1800,
			"ui/health/effect/less_than_30_minutes_left"
		},
		{
			3600,
			"ui/health/effect/less_than_one_hour_left"
		},
		{
			86400,
			"ui/health/effect/less_than_one_day_left"
		}
	};

	// Token: 0x04009AA3 RID: 39587
	[NonSerialized]
	public Func<float> Func_0;

	// Token: 0x04009AA4 RID: 39588
	[NonSerialized]
	public float Float_0;

	// Token: 0x020030A1 RID: 12449
	[CompilerGenerated]
	public class Class2255
	{
		// Token: 0x06013D50 RID: 81232 RVA: 0x0024F491 File Offset: 0x0024D691
		public float method_0()
		{
			return this.buff.WholeTime;
		}

		// Token: 0x0401086D RID: 67693
		public IPlayerBuff buff;
	}
}
