using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Counters;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EB9 RID: 7865
	public class OverallStatsPanel : UIElement
	{
		// Token: 0x0600F25D RID: 62045 RVA: 0x005DAF38 File Offset: 0x005D9138
		public void Show(ISession session)
		{
			this.sessionCountersClass = session.AllProfiles.First(new Func<Profile, bool>(OverallStatsPanel.Class3039.class3039_0.method_0)).EftStats.OverallCounters;
			this.sessionCountersClass_1 = session.AllProfiles.First(new Func<Profile, bool>(OverallStatsPanel.Class3039.class3039_0.method_1)).EftStats.OverallCounters;
			this.sessionCountersClass_2 = session.OverallAccountStats;
			this.int_0 = session.AllProfiles[0].Info.RegistrationDate;
			this.long_0 = session.AllProfiles[0].EftStats.TotalInGameTime;
			base.ShowGameObject();
		}

		// Token: 0x0600F25E RID: 62046 RVA: 0x0021ADFD File Offset: 0x00218FFD
		public void Show(SessionCountersClass pmcStats, SessionCountersClass scavStats, SessionCountersClass overallStats, int regDate, long totalTime, bool selfStats)
		{
			this.sessionCountersClass = pmcStats;
			this.sessionCountersClass_1 = scavStats;
			this.sessionCountersClass_2 = overallStats;
			this.int_0 = regDate;
			this.long_0 = totalTime;
			this.bool_0 = selfStats;
			base.ShowGameObject();
		}

		// Token: 0x0600F25F RID: 62047 RVA: 0x0021AE32 File Offset: 0x00219032
		public void ToggleChangedHandler(OverallStatsPanel.EStatType statType, bool value)
		{
			if (!value)
			{
				return;
			}
			this.method_0((statType == OverallStatsPanel.EStatType.Pmc) ? this.sessionCountersClass : ((statType == OverallStatsPanel.EStatType.Scav) ? this.sessionCountersClass_1 : this.sessionCountersClass_2));
		}

		// Token: 0x0600F260 RID: 62048 RVA: 0x005DAFFC File Offset: 0x005D91FC
		public void method_0(SessionCountersClass counters)
		{
			long allLong = counters.GetAllLong(new object[]
			{
				CounterTag.Sessions
			});
			long allLong2 = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Transit
			});
			long num = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Survived
			}) + allLong2;
			long allLong3 = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Killed
			});
			long allLong4 = counters.GetAllLong(new object[]
			{
				CounterTag.Deaths
			});
			long allLong5 = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Left
			});
			long num2 = this.long_0;
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)num2);
			long allLong6 = counters.GetAllLong(new object[]
			{
				CounterTag.Kills
			});
			this._raidsLabel.text = allLong.ToString();
			this._runsLabel.text = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.Runner
			}).ToString();
			this._survivedLabel.text = num.ToString();
			this._kiaLabel.text = allLong3.ToString();
			this._miaLabel.text = counters.GetAllLong(new object[]
			{
				CounterTag.ExitStatus,
				ExitStatus.MissingInAction
			}).ToString();
			this._awolLabel.text = allLong5.ToString();
			this._survivalRate.text = ((allLong > 0L) ? (((int)((float)num / (float)allLong * 100f)).ToString() + " %") : "-");
			this._leaveRateLabel.text = ((allLong > 0L) ? (((int)((float)allLong5 / (float)allLong * 100f)).ToString() + " %") : "-");
			this._onlineTimeLabel.SetFormatValues(new object[]
			{
				(int)timeSpan.TotalHours,
				timeSpan.Minutes
			});
			this._averageLifetimeLabel.text = ((allLong > 0L) ? OverallStatsPanel.smethod_0((long)((float)num2 / (float)allLong)) : "-");
			this.method_1();
			this._rowSLabel.text = counters.GetAllLong(new object[]
			{
				CounterTag.LongestWinStreak
			}).ToString();
			this._killsLabel.text = allLong6.ToString();
			this._kdRatioLabel.text = ((allLong4 > 0L) ? string.Format("{0}", (float)Math.Round((double)allLong6 / (double)allLong4, 2)) : "-");
		}

		// Token: 0x0600F261 RID: 62049 RVA: 0x005DB2E8 File Offset: 0x005D94E8
		public static string smethod_0(long seconds)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)seconds);
			return string.Format("{0:00}:{1:00}", timeSpan.Minutes, timeSpan.Seconds);
		}

		// Token: 0x0600F262 RID: 62050 RVA: 0x005DB320 File Offset: 0x005D9520
		public void method_1()
		{
			this._overallLifetimeLabel.LocalizationKey = string.Empty;
			this._overallLifetimeLabel.SetFormatValues(null);
			TimeSpan t = EFTDateTimeClass.UtcNow - EFTDateTimeClass.LocalDateTimeFromUnixTime((double)this.int_0);
			if (!this.bool_0)
			{
				this._overallLifetimeLabel.LocalizationKey = "-";
				return;
			}
			if ((int)t.TotalMinutes <= 0)
			{
				this._overallLifetimeLabel.LocalizationKey = "just now";
				return;
			}
			if (t <= TimeSpan.FromHours(48.0))
			{
				this._overallLifetimeLabel.LocalizationKey = "{0}h{1:00}m";
				this._overallLifetimeLabel.SetFormatValues(new object[]
				{
					(int)t.TotalHours,
					t.Minutes
				});
				return;
			}
			if (t <= TimeSpan.FromDays(365.0))
			{
				this._overallLifetimeLabel.LocalizationKey = "{0}d";
				this._overallLifetimeLabel.SetFormatValues(new object[]
				{
					(int)t.TotalDays
				});
				return;
			}
			int num = (int)(t.TotalDays / 365.0);
			int num2 = (int)(t.TotalDays - (double)(365 * num));
			this._overallLifetimeLabel.LocalizationKey = "{0}y{1}d";
			this._overallLifetimeLabel.SetFormatValues(new object[]
			{
				num,
				num2
			});
		}

		// Token: 0x0400B91F RID: 47391
		[SerializeField]
		private CustomTextMeshProUGUI _raidsLabel;

		// Token: 0x0400B920 RID: 47392
		[SerializeField]
		private CustomTextMeshProUGUI _runsLabel;

		// Token: 0x0400B921 RID: 47393
		[SerializeField]
		private CustomTextMeshProUGUI _survivedLabel;

		// Token: 0x0400B922 RID: 47394
		[SerializeField]
		private CustomTextMeshProUGUI _survivalRate;

		// Token: 0x0400B923 RID: 47395
		[SerializeField]
		private CustomTextMeshProUGUI _kiaLabel;

		// Token: 0x0400B924 RID: 47396
		[SerializeField]
		private CustomTextMeshProUGUI _averageLifetimeLabel;

		// Token: 0x0400B925 RID: 47397
		[SerializeField]
		private CustomTextMeshProUGUI _miaLabel;

		// Token: 0x0400B926 RID: 47398
		[SerializeField]
		private CustomTextMeshProUGUI _rowSLabel;

		// Token: 0x0400B927 RID: 47399
		[SerializeField]
		private CustomTextMeshProUGUI _awolLabel;

		// Token: 0x0400B928 RID: 47400
		[SerializeField]
		private CustomTextMeshProUGUI _leaveRateLabel;

		// Token: 0x0400B929 RID: 47401
		[SerializeField]
		private CustomTextMeshProUGUI _killsLabel;

		// Token: 0x0400B92A RID: 47402
		[SerializeField]
		private CustomTextMeshProUGUI _kdRatioLabel;

		// Token: 0x0400B92B RID: 47403
		[SerializeField]
		private LocalizedText _onlineTimeLabel;

		// Token: 0x0400B92C RID: 47404
		[SerializeField]
		private LocalizedText _overallLifetimeLabel;

		// Token: 0x0400B92D RID: 47405
		private SessionCountersClass sessionCountersClass;

		// Token: 0x0400B92E RID: 47406
		private SessionCountersClass sessionCountersClass_1;

		// Token: 0x0400B92F RID: 47407
		private SessionCountersClass sessionCountersClass_2;

		// Token: 0x0400B930 RID: 47408
		private int int_0;

		// Token: 0x0400B931 RID: 47409
		private long long_0;

		// Token: 0x0400B932 RID: 47410
		private bool bool_0;

		// Token: 0x020035AD RID: 13741
		public enum EStatType
		{
			// Token: 0x04011AC4 RID: 72388
			Overall,
			// Token: 0x04011AC5 RID: 72389
			Pmc,
			// Token: 0x04011AC6 RID: 72390
			Scav,
			// Token: 0x04011AC7 RID: 72391
			Arena
		}

		// Token: 0x020035AE RID: 13742
		[CompilerGenerated]
		[Serializable]
		public class Class3039
		{
			// Token: 0x06014F58 RID: 85848 RVA: 0x0025B9BA File Offset: 0x00259BBA
			public bool method_0(Profile p)
			{
				return p.Info.Side.CheckSide(EPlayerSideMask.Pmc);
			}

			// Token: 0x06014F59 RID: 85849 RVA: 0x0025B9CD File Offset: 0x00259BCD
			public bool method_1(Profile p)
			{
				return p.Info.Side.CheckSide(EPlayerSideMask.Savage);
			}

			// Token: 0x04011AC8 RID: 72392
			public static readonly OverallStatsPanel.Class3039 class3039_0 = new OverallStatsPanel.Class3039();

			// Token: 0x04011AC9 RID: 72393
			public static Func<Profile, bool> func_0;

			// Token: 0x04011ACA RID: 72394
			public static Func<Profile, bool> func_1;
		}
	}
}
