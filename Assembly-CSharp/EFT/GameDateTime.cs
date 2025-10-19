using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000FFC RID: 4092
	public class GameDateTime
	{
		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x06007EEC RID: 32492 RVA: 0x001CCA65 File Offset: 0x001CAC65
		// (set) Token: 0x06007EED RID: 32493 RVA: 0x001CCA6D File Offset: 0x001CAC6D
		public bool Boolean_0 { get; set; }

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06007EEE RID: 32494 RVA: 0x001CCA76 File Offset: 0x001CAC76
		// (set) Token: 0x06007EEF RID: 32495 RVA: 0x001CCA7E File Offset: 0x001CAC7E
		public DateTime DateTime_0 { get; set; }

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06007EF0 RID: 32496 RVA: 0x001CCA87 File Offset: 0x001CAC87
		// (set) Token: 0x06007EF1 RID: 32497 RVA: 0x001CCA8F File Offset: 0x001CAC8F
		public DateTime DateTime_1 { get; set; }

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06007EF2 RID: 32498 RVA: 0x001CCA98 File Offset: 0x001CAC98
		// (set) Token: 0x06007EF3 RID: 32499 RVA: 0x001CCAA0 File Offset: 0x001CACA0
		public float TimeFactor { get; set; }

		// Token: 0x06007EF4 RID: 32500 RVA: 0x00472B0C File Offset: 0x00470D0C
		public static GameDateTime smethod_0(DateTime realDateTime, ref string gameDate, ref string gameTime, ref float timeFactor, bool debug = false)
		{
			GameDateTime.Validate(ref gameDate, ref gameTime, ref timeFactor, true);
			DateTime gameDateTime = GameDateTime.smethod_1(gameDate, gameTime);
			return new GameDateTime(realDateTime, gameDateTime, timeFactor, debug);
		}

		// Token: 0x06007EF5 RID: 32501 RVA: 0x00472B38 File Offset: 0x00470D38
		public static DateTime smethod_1(string date, string time)
		{
			DateTime result = DateTime.Parse(DateTime.Parse(date).ToString("d") + " " + DateTime.Parse(time).ToString("HH:mm:ss"));
			long ticks = result.Ticks;
			result = new DateTime(ticks, DateTimeKind.Utc);
			return result;
		}

		// Token: 0x06007EF6 RID: 32502 RVA: 0x00472B90 File Offset: 0x00470D90
		public GameDateTime(DateTime realDateTime, DateTime gameDateTime, float timeFactor, bool debug = false)
		{
			this.RealtimeSinceStartup = Time.realtimeSinceStartup;
			this.DateTime_0 = realDateTime;
			this.DateTime_1 = gameDateTime;
			this.TimeFactor = timeFactor;
			this.Boolean_0 = debug;
			Debug.Log(string.Concat(new string[]
			{
				"RealDateTime:",
				this.DateTime_0.ToString(),
				"  GameDateTime:",
				this.DateTime_1.ToString(),
				"  factor:",
				this.TimeFactor.ToString(),
				" debug:",
				debug.ToString()
			}));
		}

		// Token: 0x06007EF7 RID: 32503 RVA: 0x00472C44 File Offset: 0x00470E44
		public DateTime method_0()
		{
			float num = Time.realtimeSinceStartup - this.RealtimeSinceStartup;
			return this.DateTime_0 + TimeSpan.FromSeconds((double)num);
		}

		// Token: 0x06007EF8 RID: 32504 RVA: 0x00472C70 File Offset: 0x00470E70
		public static GameDateTime CreateDebug()
		{
			string text = "";
			string text2 = "";
			float num = 0f;
			return GameDateTime.smethod_0(EFTDateTimeClass.UtcNow, ref text, ref text2, ref num, true);
		}

		// Token: 0x06007EF9 RID: 32505 RVA: 0x00472CA0 File Offset: 0x00470EA0
		public DateTime Calculate()
		{
			TimeSpan timeSpan = this.method_0() - this.DateTime_0;
			return this.DateTime_1 + TimeSpan.FromTicks((long)((float)timeSpan.Ticks * this.TimeFactor * this.TimeFactorMod));
		}

		// Token: 0x06007EFA RID: 32506 RVA: 0x00472CE8 File Offset: 0x00470EE8
		public DateTime CalculateTaxonomyDate(DateTime todSkyDateTime)
		{
			DateTime dateTime = this.Calculate();
			return new DateTime(todSkyDateTime.Year, todSkyDateTime.Month, todSkyDateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, DateTimeKind.Utc);
		}

		// Token: 0x06007EFB RID: 32507 RVA: 0x001CCAA9 File Offset: 0x001CACA9
		public void Reset(DateTime gameDateTime)
		{
			this.Reset(EFTDateTimeClass.UtcNow, gameDateTime, this.TimeFactor);
		}

		// Token: 0x06007EFC RID: 32508 RVA: 0x00472D2C File Offset: 0x00470F2C
		public void Reset(DateTime realDateTime, string gameDate, string gameTime, float timeFactor)
		{
			DateTime gameDateTime = GameDateTime.smethod_1(gameDate, gameTime);
			this.Reset(EFTDateTimeClass.UtcNow, gameDateTime, timeFactor);
		}

		// Token: 0x06007EFD RID: 32509 RVA: 0x001CCABD File Offset: 0x001CACBD
		public void ResetForce(DateTime gameDateTime)
		{
			this.Reset(EFTDateTimeClass.UtcNow, gameDateTime, this.TimeFactor, true);
		}

		// Token: 0x06007EFE RID: 32510 RVA: 0x001CCAD2 File Offset: 0x001CACD2
		public void Reset(DateTime realDateTime, DateTime gameDateTime, float timeFactor)
		{
			this.Reset(realDateTime, gameDateTime, timeFactor, false);
		}

		// Token: 0x06007EFF RID: 32511 RVA: 0x001CCADE File Offset: 0x001CACDE
		public void Reset(DateTime realDateTime, DateTime gameDateTime, float timeFactor, bool force)
		{
			if (this.Locked && !force)
			{
				return;
			}
			this.RealtimeSinceStartup = Time.realtimeSinceStartup;
			this.DateTime_0 = realDateTime;
			this.DateTime_1 = gameDateTime;
			this.TimeFactor = timeFactor;
		}

		// Token: 0x06007F00 RID: 32512 RVA: 0x00472D50 File Offset: 0x00470F50
		public static GameDateTime Deserialize(EFTReaderClass reader)
		{
			DateTime realDateTime = reader.ReadBool() ? EFTDateTimeClass.UtcNow : DateTime.FromBinary(reader.ReadLong());
			DateTime gameDateTime = DateTime.FromBinary(reader.ReadLong());
			float timeFactor = reader.ReadFloat();
			return new GameDateTime(realDateTime, gameDateTime, timeFactor, false);
		}

		// Token: 0x06007F01 RID: 32513 RVA: 0x00472D94 File Offset: 0x00470F94
		public void Serialize(EFTWriterClass writer, bool gameOnly)
		{
			writer.WriteBool(gameOnly);
			if (gameOnly)
			{
				writer.WriteLong(this.Calculate().ToBinary());
			}
			else
			{
				writer.WriteLong(this.DateTime_0.ToBinary());
				writer.WriteLong(this.DateTime_1.ToBinary());
			}
			writer.WriteFloat(this.TimeFactor);
		}

		// Token: 0x06007F02 RID: 32514 RVA: 0x00472DF8 File Offset: 0x00470FF8
		public static void Validate(ref string date, ref string time, ref float timeFactor, bool init)
		{
			try
			{
				if (init || !string.IsNullOrEmpty(date))
				{
					date = DateTime.Parse(date).ToString("d");
				}
			}
			catch (Exception)
			{
				date = EFTDateTimeClass.UtcNow.Date.ToString("d");
			}
			try
			{
				if (init || !string.IsNullOrEmpty(time))
				{
					time = DateTime.Parse(time).ToString("HH:mm:ss");
				}
			}
			catch (Exception)
			{
				time = EFTDateTimeClass.UtcNow.ToString("HH:mm:ss");
			}
			if (timeFactor <= 0f || timeFactor > 86400f)
			{
				Debug.LogError("Invalid Time Factor:" + timeFactor.ToString());
				timeFactor = 1f;
			}
		}

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06007F03 RID: 32515 RVA: 0x001CCB0D File Offset: 0x001CAD0D
		public bool Locked
		{
			get
			{
				return this.Locked_1;
			}
		}

		// Token: 0x06007F04 RID: 32516 RVA: 0x001CCB15 File Offset: 0x001CAD15
		public void Lock()
		{
			this.Locked_1 = true;
		}

		// Token: 0x06007F05 RID: 32517 RVA: 0x001CCB1E File Offset: 0x001CAD1E
		public void Unlock()
		{
			this.Locked_1 = false;
		}

		// Token: 0x04006B6A RID: 27498
		public float TimeFactorMod = 1f;

		// Token: 0x04006B6B RID: 27499
		[NonSerialized]
		public float RealtimeSinceStartup;

		// Token: 0x04006B6C RID: 27500
		[NonSerialized]
		public const string DateFormat = "d";

		// Token: 0x04006B6D RID: 27501
		[NonSerialized]
		public const string TimeFormat = "HH:mm:ss";

		// Token: 0x04006B6E RID: 27502
		[NonSerialized]
		public bool Locked_1;
	}
}
